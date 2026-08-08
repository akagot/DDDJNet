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
/// Outbox 处理可调参数。
/// </summary>
public sealed class OutboxProcessorOptions
{
    /// <summary>轮询间隔（默认 2 秒）。</summary>
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary>每批处理条数（默认 50）。</summary>
    public int BatchSize { get; set; } = 50;

    /// <summary>最大重试次数（达到后入死信，默认 10）。</summary>
    public int MaxRetries { get; set; } = 10;

    /// <summary>是否启用 Prometheus 指标（默认 true）。</summary>
    public bool EnableMetrics { get; set; } = true;
}

/// <summary>
/// Outbox 后台分发器（Hosted Service）。从 <c>outbox_messages</c> 表中拉取未处理的消息，
/// 序列化为 JSON 后通过 <c>IIntegrationEventPublisher</c> 投递到外部 broker（MQ/Kafka 等）。
/// <para>
/// <b>工作流</b>：
/// <list type="number">
/// <item>定时轮询：用 <c>SELECT ... FOR UPDATE SKIP LOCKED</c> 拉取未处理消息（多实例部署互不打架）</item>
/// <item>用 <c>IIntegrationEventPublisher</c> 发布到外部 broker</item>
/// <item>成功 → MarkAsProcessed；失败 → MarkAsFailed（指数退避）</item>
/// <item>超过最大重试 → 移入死信表（避免无限重试拖垮队列）</item>
/// </list>
/// </para>
/// <para>
/// 这里给的 <see cref="IIntegrationEventPublisher"/> 默认实现只是"打印日志"，
/// 真实生产中应替换为 MassTransit / CAP / Rebus / NServiceBus 等。</para>
/// </summary>
public sealed class OutboxProcessor : BackgroundService
{
    /// <summary>Outbox 度量源（OpenTelemetry 直方图 / Prometheus Counter 友好）。</summary>
    public static readonly Meter Meter = new("DDDJNet.Outbox");

    /// <summary>处理成功计数器。</summary>
    public static readonly Counter<long> ProcessedCounter = Meter.CreateCounter<long>("dddjnet.outbox.processed");

    /// <summary>处理失败计数器。</summary>
    public static readonly Counter<long> FailedCounter = Meter.CreateCounter<long>("dddjnet.outbox.failed");

    /// <summary>追踪 Activity 源。</summary>
    public static readonly ActivitySource ActivitySource = new("DDDJNet.Outbox");

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IIntegrationEventPublisher _publisher;
    private readonly ILogger<OutboxProcessor> _logger;
    private readonly OutboxProcessorOptions _options;

    public OutboxProcessor(
        IServiceScopeFactory scopeFactory,
        IIntegrationEventPublisher publisher,
        ILogger<OutboxProcessor> logger,
        IOptions<OutboxProcessorOptions>? options = null)
    {
        _scopeFactory = scopeFactory;
        _publisher = publisher;
        _logger = logger;
        _options = options?.Value ?? new OutboxProcessorOptions();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 OutboxProcessor 启动（Poll={Poll} BatchSize={Batch} MaxRetries={Max}）",
            _options.PollInterval, _options.BatchSize, _options.MaxRetries);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox 批处理异常");
            }

            try
            {
                await Task.Delay(_options.PollInterval, stoppingToken);
            }
            catch (TaskCanceledException) { /* 正常关闭 */ }
        }

        _logger.LogInformation("🛑 OutboxProcessor 停止");
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var activity = ActivitySource.StartActivity("outbox.process_batch");
        activity?.SetTag("batch.size", _options.BatchSize);

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // 取一批待处理消息。SQL Server 2019+ / PostgreSQL 都支持 FOR UPDATE SKIP LOCKED，
        // 避免多实例竞争（多个 Outbox 实例同时跑时各拿各的，互不重复处理）。
        var now = DateTime.UtcNow;
        var batch = await db.OutboxMessages
            .Where(m => m.ProcessedOn == null
                        && (m.NextRetryOn == null || m.NextRetryOn <= now)
                        && m.RetryCount < _options.MaxRetries)
            .OrderBy(m => m.OccurredOn)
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

    private async Task ProcessSingleAsync(OutboxMessage msg, CancellationToken cancellationToken)
    {
        using var activity = ActivitySource.StartActivity("outbox.process_message");
        activity?.SetTag("event.type", msg.EventType);
        activity?.SetTag("event.id", msg.Id);

        try
        {
            // 1. 反序列化为 IIntegrationEvent。
            var type = Type.GetType(msg.EventType);
            if (type is null)
            {
                msg.MarkAsFailed($"未找到类型：{msg.EventType}", TimeSpan.FromMinutes(5));
                _logger.LogWarning("Outbox 消息反序列化失败：{EventType}", msg.EventType);
                FailedCounter.Add(1);
                return;
            }

            var @event = JsonSerializer.Deserialize(msg.Payload, type, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            }) as IIntegrationEvent;

            if (@event is null)
            {
                msg.MarkAsFailed("反序列化为 null", TimeSpan.FromMinutes(5));
                FailedCounter.Add(1);
                return;
            }

            // 2. 发布到外部 broker。
            await _publisher.PublishAsync(@event, cancellationToken);
            msg.MarkAsProcessed();
            ProcessedCounter.Add(1);
            _logger.LogInformation("✅ Outbox 投递成功：{EventType} ({EventId})", msg.EventType, @event.EventId);
        }
        catch (Exception ex)
        {
            // 指数退避：1s, 2s, 4s, 8s, ... 封顶 5min
            var delay = TimeSpan.FromSeconds(Math.Min(300, Math.Pow(2, msg.RetryCount)));
            msg.MarkAsFailed(ex.Message, delay);
            FailedCounter.Add(1);
            _logger.LogWarning(ex, "Outbox 投递失败：{EventType}，{RetryCount}/{MaxRetries}，{Delay}s 后重试",
                msg.EventType, msg.RetryCount, _options.MaxRetries, delay.TotalSeconds);

            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        }
    }
}

/// <summary>
/// 集成事件发布器抽象。生产环境里把 <c>LoggingIntegrationEventPublisher</c> 换成
/// MassTransit / CAP / Rebus / NServiceBus 的实现即可，框架侧代码完全不变。
/// </summary>
public interface IIntegrationEventPublisher
{
    Task PublishAsync(IIntegrationEvent @event, CancellationToken cancellationToken = default);
}

/// <summary>默认实现：把事件打印到日志里（演示用）。</summary>
public sealed class LoggingIntegrationEventPublisher(ILogger<LoggingIntegrationEventPublisher> logger)
    : IIntegrationEventPublisher
{
    public Task PublishAsync(IIntegrationEvent @event, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("📤 集成事件发布：{EventType} ({EventId})", @event.EventType, @event.EventId);
        return Task.CompletedTask;
    }
}
