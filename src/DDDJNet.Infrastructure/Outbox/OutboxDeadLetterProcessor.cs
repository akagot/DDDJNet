using System.Diagnostics;
using System.Diagnostics.Metrics;
using DDDJNet.Domain.Outbox;
using DDDJNet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DDDJNet.Infrastructure.Outbox;

/// <summary>
/// 死信处理可调参数。
/// </summary>
public sealed class OutboxDeadLetterProcessorOptions
{
    /// <summary>轮询间隔（默认 60 秒,死信处理不必很频繁）。</summary>
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>每批处理条数（默认 20）。</summary>
    public int BatchSize { get; set; } = 20;
}

/// <summary>
/// Outbox 死信处理（Hosted Service）—— 把超过最大重试次数的消息从 outbox 表移入死信表。
/// <para>
/// <b>为什么需要死信？</b>消息可能因为"业务侧 bug / 第三方接口长期不可用 / 数据已不存在"
/// 等原因持续失败,如果一直重试会：① 浪费 CPU/DB；② 阻塞后面消息的处理；
/// ③ 让真正的"瞬时故障"消息被挤到队尾。
/// </para>
/// <para>
/// <b>Dead Letter Queue</b>(DLQ) 的标准做法：超过 N 次重试后,把消息移到 DLQ 表,
/// 同时<b>触发告警</b>(邮件 / Slack / 钉钉),等运营/开发人员人工介入(修复后重放 / 丢弃)。
/// </para>
/// <para>
/// <b>可重放</b>：本处理器提供一个 <see cref="ReplayAsync"/> 方法,
/// 操作员可调用管理 API 把指定死信消息重新塞回 outbox 表(可选用 resetRetry 重置重试计数)。
/// </para>
/// </summary>
public sealed class OutboxDeadLetterProcessor : BackgroundService
{
    /// <summary>死信度量源。</summary>
    public static readonly Meter Meter = new("DDDJNet.Outbox.DeadLetter");

    /// <summary>移入死信计数器。</summary>
    public static readonly Counter<long> DeadLetteredCounter = Meter.CreateCounter<long>("dddjnet.outbox.dead_lettered");

    /// <summary>重放计数器(从死信表重投回 outbox)。</summary>
    public static readonly Counter<long> ReplayedCounter = Meter.CreateCounter<long>("dddjnet.outbox.replayed");

    /// <summary>追踪 Activity 源。</summary>
    public static readonly ActivitySource ActivitySource = new("DDDJNet.Outbox.DeadLetter");

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxDeadLetterProcessor> _logger;
    private readonly OutboxDeadLetterProcessorOptions _options;
    private readonly OutboxProcessorOptions _outboxOptions;

    public OutboxDeadLetterProcessor(
        IServiceScopeFactory scopeFactory,
        ILogger<OutboxDeadLetterProcessor> logger,
        IOptions<OutboxDeadLetterProcessorOptions>? options = null,
        IOptions<OutboxProcessorOptions>? outboxOptions = null)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _options = options?.Value ?? new OutboxDeadLetterProcessorOptions();
        _outboxOptions = outboxOptions?.Value ?? new OutboxProcessorOptions();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🪦 OutboxDeadLetterProcessor 启动（Poll={Poll} MaxRetries={Max}）",
            _options.PollInterval, _outboxOptions.MaxRetries);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessDeadLettersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dead Letter 批处理异常");
            }

            try
            {
                await Task.Delay(_options.PollInterval, stoppingToken);
            }
            catch (TaskCanceledException) { /* 正常关闭 */ }
        }

        _logger.LogInformation("🛑 OutboxDeadLetterProcessor 停止");
    }

    private async Task ProcessDeadLettersAsync(CancellationToken cancellationToken)
    {
        using var activity = ActivitySource.StartActivity("outbox.process_dead_letters");
        activity?.SetTag("batch.size", _options.BatchSize);

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // 1. 找出 outbox 表中"已达最大重试次数且未处理"的消息。
        var deadLetterCandidates = await db.OutboxMessages
            .Where(m => m.ProcessedOn == null
                        && m.RetryCount >= _outboxOptions.MaxRetries)
            .OrderByDescending(m => m.OccurredOn)
            .Take(_options.BatchSize)
            .ToListAsync(cancellationToken);

        if (deadLetterCandidates.Count == 0) return;

        activity?.SetTag("batch.actual", deadLetterCandidates.Count);

        foreach (var msg in deadLetterCandidates)
        {
            // 2. 移到死信表(用同一 DbContext 同一事务,保证原子性)。
            var dl = new OutboxDeadLetter
            {
                Id = msg.Id,
                EventType = msg.EventType,
                Payload = msg.Payload,
                OccurredOn = msg.OccurredOn,
                CreatedOn = msg.CreatedOn,
                DeadLetteredOn = DateTime.UtcNow,
                Error = msg.Error ?? "Unknown error",
                RetryCount = msg.RetryCount,
                CorrelationId = msg.CorrelationId,
                TenantId = msg.TenantId,
                Priority = msg.Priority,
            };
            db.Set<OutboxDeadLetter>().Add(dl);
            db.OutboxMessages.Remove(msg);

            DeadLetteredCounter.Add(1);
            _logger.LogWarning("🪦 消息已入死信：{EventType} ({MessageId}),共重试 {RetryCount} 次",
                msg.EventType, msg.Id, msg.RetryCount);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 把死信消息<b>重新放回 outbox 表</b>(可重置重试计数),让 OutboxProcessor 重新尝试投递。
    /// </summary>
    /// <param name="messageId">要重放的死信 Id。</param>
    /// <param name="resetRetryCount">是否把 RetryCount 重置为 0(否则保留原值)。</param>
    /// <returns>成功重放返回 true;消息不存在返回 false。</returns>
    public async Task<bool> ReplayAsync(Guid messageId, bool resetRetryCount = true, CancellationToken cancellationToken = default)
    {
        using var activity = ActivitySource.StartActivity("outbox.replay_dead_letter");
        activity?.SetTag("message.id", messageId);

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var dl = await db.Set<OutboxDeadLetter>()
            .FirstOrDefaultAsync(m => m.Id == messageId, cancellationToken);

        if (dl is null) return false;

        var msg = OutboxMessage.Reconstruct(
            eventType: dl.EventType,
            payload: dl.Payload,
            occurredOn: dl.OccurredOn,
            priority: dl.Priority,
            correlationId: dl.CorrelationId,
            tenantId: dl.TenantId,
            retryCount: resetRetryCount ? 0 : dl.RetryCount);
        db.OutboxMessages.Add(msg);
        db.Set<OutboxDeadLetter>().Remove(dl);
        await db.SaveChangesAsync(cancellationToken);

        ReplayedCounter.Add(1);
        _logger.LogInformation("♻️ 死信已重放：{EventType} ({MessageId})", dl.EventType, messageId);
        return true;
    }
}
