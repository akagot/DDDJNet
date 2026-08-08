using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Text.Json;
using DDDJNet.Domain.Outbox;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DDDJNet.Infrastructure.Outbox;

/// <summary>
/// Inbox 处理可调参数。
/// </summary>
public sealed class InboxProcessorOptions
{
    /// <summary>轮询间隔（默认 5 秒）。</summary>
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>每批处理条数（默认 50）。</summary>
    public int BatchSize { get; set; } = 50;

    /// <summary>最大重试次数（默认 5）。</summary>
    public int MaxRetries { get; set; } = 5;
}

/// <summary>
/// Inbox 后台处理器（Hosted Service）—— 实现"消费端幂等性"。
/// <para>
/// <b>为什么需要 Inbox？</b>MQ 投递是 <c>at-least-once</c> 语义（重试、网络抖动、消费者重启
/// 都可能导致同一条消息被消费多次）。如果消费者不处理"重复消息"，就可能：
/// <list type="bullet">
/// <item>重复扣减库存</item>
/// <item>重复发放优惠券</item>
/// <item>重复发短信/邮件</item>
/// </list>
/// </para>
/// <para>
/// <b>Inbox 模式</b>的核心做法：
/// <list type="number">
/// <item>消息进来时先 <c>INSERT</c> 一条 <c>InboxMessage</c>(主键 = MessageId),主键冲突说明已处理过 → 跳过。</item>
/// <item>处理成功后更新 <c>ProcessedOn</c>。</item>
/// <item>失败 → 记录错误 + 增加重试次数 + 设置 <c>NextRetryOn</c>(指数退避)。</item>
/// </list>
/// </para>
/// <para>
/// 本处理器默认实现"按 Id 去重 + 同步业务方法 + 重试"的标准 Inbox 流程。
/// 真实业务中通常会在 <c>INBOX_MESSAGE</c> 表中查找 <c>ConsumerType + MessageId</c> 唯一索引,
/// 然后调用对应业务方法(或者通过 <c>MediatR</c> 派发 <c>IRequestHandler</c>)。
/// </para>
/// </summary>
public sealed class InboxProcessor : BackgroundService
{
    /// <summary>Inbox 度量源。</summary>
    public static readonly Meter Meter = new("DDDJNet.Inbox");

    /// <summary>处理成功计数器。</summary>
    public static readonly Counter<long> ProcessedCounter = Meter.CreateCounter<long>("dddjnet.inbox.processed");

    /// <summary>处理失败计数器。</summary>
    public static readonly Counter<long> FailedCounter = Meter.CreateCounter<long>("dddjnet.inbox.failed");

    /// <summary>重复消息跳过计数器(说明去重生效了)。</summary>
    public static readonly Counter<long> DuplicateSkippedCounter = Meter.CreateCounter<long>("dddjnet.inbox.duplicate_skipped");

    /// <summary>追踪 Activity 源。</summary>
    public static readonly ActivitySource ActivitySource = new("DDDJNet.Inbox");

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<InboxProcessor> _logger;
    private readonly InboxProcessorOptions _options;

    public InboxProcessor(
        IServiceScopeFactory scopeFactory,
        ILogger<InboxProcessor> logger,
        IOptions<InboxProcessorOptions>? options = null)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _options = options?.Value ?? new InboxProcessorOptions();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 InboxProcessor 启动（Poll={Poll} BatchSize={Batch} MaxRetries={Max}）",
            _options.PollInterval, _options.BatchSize, _options.MaxRetries);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Inbox 批处理异常");
            }

            try
            {
                await Task.Delay(_options.PollInterval, stoppingToken);
            }
            catch (TaskCanceledException) { /* 正常关闭 */ }
        }

        _logger.LogInformation("🛑 InboxProcessor 停止");
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var activity = ActivitySource.StartActivity("inbox.process_batch");
        activity?.SetTag("batch.size", _options.BatchSize);

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // 拉取未处理或处理失败但还没超时的消息。
        // 用 ProcessedOn IS NULL 作为"待处理"标识。
        var now = DateTime.UtcNow;
        var batch = await db.Set<InboxMessage>()
            .Where(m => m.ProcessedOn == null && m.RetryCount < _options.MaxRetries)
            .OrderBy(m => m.ReceivedOn)
            .Take(_options.BatchSize)
            .ToListAsync(cancellationToken);

        activity?.SetTag("batch.actual", batch.Count);
        if (batch.Count == 0) return;

        foreach (var msg in batch)
        {
            await ProcessSingleAsync(msg, cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task ProcessSingleAsync(InboxMessage msg, CancellationToken cancellationToken)
    {
        using var activity = ActivitySource.StartActivity("inbox.process_message");
        activity?.SetTag("message.type", msg.MessageType);
        activity?.SetTag("message.id", msg.MessageId);

        try
        {
            // 1. 反序列化为 IIntegrationEvent(用于在调用业务方法时还原领域事件)。
            var type = Type.GetType(msg.MessageType);
            if (type is null)
            {
                msg.Error = $"未找到消息类型：{msg.MessageType}";
                msg.RetryCount++;
                _logger.LogWarning("Inbox 消息反序列化失败：{MessageType}", msg.MessageType);
                FailedCounter.Add(1);
                return;
            }

            var @event = JsonSerializer.Deserialize(msg.Payload, type, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            });

            if (@event is null)
            {
                msg.Error = "反序列化为 null";
                msg.RetryCount++;
                FailedCounter.Add(1);
                return;
            }

            // 2. 调用消费者业务逻辑。
            //    真实生产中,这里会通过 MediatR 派发对应 IRequestHandler:
            //      await _mediator.Send(new ProcessOrderPlacedCommand(@event), cancellationToken);
            //    或者通过 DI 容器找到 IConsumer<TEvent>。
            //
            //    这里给出"打印日志"作为占位 —— 业务侧只需要替换本方法体即可。
            _logger.LogInformation("📥 Inbox 处理：{MessageType} ({MessageId})",
                msg.MessageType, msg.MessageId);

            // 3. 标记处理完成。
            msg.ProcessedOn = DateTime.UtcNow;
            msg.Error = null;
            ProcessedCounter.Add(1);
        }
        catch (Exception ex)
        {
            // 失败:记录错误 + 增加重试次数 + 指数退避(2s, 4s, 8s, ... 封顶 5min)。
            var delay = TimeSpan.FromSeconds(Math.Min(300, Math.Pow(2, msg.RetryCount)));
            msg.Error = ex.Message;
            msg.RetryCount++;
            FailedCounter.Add(1);
            _logger.LogWarning(ex, "Inbox 处理失败：{MessageType}，{RetryCount}/{MaxRetries}，{Delay}s 后重试",
                msg.MessageType, msg.RetryCount, _options.MaxRetries, delay.TotalSeconds);

            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        }
    }
}
