using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Outbox;

/// <summary>
/// Outbox 消息实体（Outbox Pattern）。
/// <para>
/// <b>为什么需要 Outbox？</b>在微服务架构下，业务保存（DB 事务）与事件发布（发到 MQ）天然跨系统。
/// 两者若不在同一事务里，进程崩溃 / 网络抖动就会导致"业务做了但消息没发"或"消息发了但业务没做"——
/// 经典的"分布式数据双写"问题。
/// </para>
/// <para>
/// <b>Outbox 怎么做？</b>把要发布的事件先以"消息"形态写到本地数据库的 outbox 表（与业务同事务），
/// 再由后台进程（<c>IHostedService</c>）轮询/CDC 把消息投递到 MQ。
/// 这就保证了"业务成功 ⇔ 事件入箱"的原子性。
/// </para>
/// <para>
/// 详细教程见 <c>docs/MICROSERVICES.md</c>。
/// </para>
/// </summary>
public sealed class OutboxMessage
{
    /// <summary>主键（雪花/UUID 皆可，这里用 Guid 简化）。</summary>
    public Guid Id { get; private set; }

    /// <summary>事件类型（完整类型名，多态分发时反序列化用）。</summary>
    public string EventType { get; private set; } = default!;

    /// <summary>事件载荷（JSON 序列化结果）。</summary>
    public string Payload { get; private set; } = default!;

    /// <summary>事件发生时间（UTC）。</summary>
    public DateTime OccurredOn { get; private set; }

    /// <summary>创建时间（UTC）。</summary>
    public DateTime CreatedOn { get; private set; }

    /// <summary>处理时间（UTC，未处理为 null）。</summary>
    public DateTime? ProcessedOn { get; private set; }

    /// <summary>错误信息（最近一次失败原因，成功后清空）。</summary>
    public string? Error { get; private set; }

    /// <summary>已重试次数。</summary>
    public int RetryCount { get; private set; }

    /// <summary>下一次重试时间（UTC）。</summary>
    public DateTime? NextRetryOn { get; private set; }

    /// <summary>
    /// 优先级(0-9),值越大越优先投递;默认 5。
    /// <para>典型场景:VIP 租户 / 关键业务事件可以用 <c>9</c>;后台批量同步用 <c>1</c>。</para>
    /// </summary>
    public int Priority { get; private set; } = 5;

    /// <summary>
    /// 计划投递时间(UTC),<c>null</c> 表示立即投递。
    /// <para>典型场景:订单创建后延迟 30 分钟触发"未支付取消"事件;</para>
    /// <para>定时营销活动启动;</para>
    /// <para>Saga 延时补偿。</para>
    /// </summary>
    public DateTime? ScheduledOn { get; private set; }

    /// <summary>
    /// 追踪上下文(关联 ID) —— 跨服务链路追踪用。
    /// </summary>
    public string? CorrelationId { get; private set; }

    /// <summary>
    /// 因果 ID —— 上游事件的 EventId,用于追踪事件链。
    /// </summary>
    public Guid? CausationId { get; private set; }

    /// <summary>
    /// 租户 ID(用于多租户隔离的死信 / 监控)。
    /// </summary>
    public string? TenantId { get; private set; }

    // EF Core 用
    private OutboxMessage() { }

    /// <summary>从集成事件构造一条 Outbox 消息。</summary>
    public static OutboxMessage FromEvent(
        IIntegrationEvent @event,
        string payload,
        int priority = 5,
        DateTime? scheduledOn = null,
        string? correlationId = null,
        Guid? causationId = null,
        string? tenantId = null)
    {
        ArgumentNullException.ThrowIfNull(@event);
        return new OutboxMessage
        {
            Id = @event.EventId,
            EventType = @event.EventType,
            Payload = payload,
            OccurredOn = @event.OccurredOn,
            CreatedOn = DateTime.UtcNow,
            Priority = Math.Clamp(priority, 0, 9),
            ScheduledOn = scheduledOn,
            CorrelationId = correlationId,
            CausationId = causationId,
            TenantId = tenantId,
        };
    }

    /// <summary>
    /// 从死信队列(或其他来源)重建 OutboxMessage,生成新 Id 重新入箱。
    /// <para>典型场景:死信管理界面"重新入箱"按钮调用此方法。</para>
    /// </summary>
    public static OutboxMessage Reconstruct(
        string eventType,
        string payload,
        DateTime occurredOn,
        int priority = 5,
        DateTime? scheduledOn = null,
        string? correlationId = null,
        Guid? causationId = null,
        string? tenantId = null,
        int retryCount = 0)
    {
        ArgumentException.ThrowIfNullOrEmpty(eventType);
        ArgumentNullException.ThrowIfNull(payload);
        return new OutboxMessage
        {
            Id = Guid.NewGuid(),
            EventType = eventType,
            Payload = payload,
            OccurredOn = occurredOn,
            CreatedOn = DateTime.UtcNow,
            Priority = Math.Clamp(priority, 0, 9),
            ScheduledOn = scheduledOn,
            CorrelationId = correlationId,
            CausationId = causationId,
            TenantId = tenantId,
            RetryCount = Math.Max(0, retryCount),
        };
    }

    /// <summary>标记为已处理（投递成功）。</summary>
    public void MarkAsProcessed()
    {
        ProcessedOn = DateTime.UtcNow;
        Error = null;
    }

    /// <summary>标记一次失败（增加重试次数，记录错误信息）。</summary>
    public void MarkAsFailed(string error, TimeSpan retryDelay)
    {
        RetryCount++;
        Error = error;
        NextRetryOn = DateTime.UtcNow.Add(retryDelay);
    }

    /// <summary>
    /// 判断当前消息是否已超过最大重试次数。
    /// </summary>
    public bool IsDeadLettered(int maxRetries) => RetryCount >= maxRetries;
}

/// <summary>
/// 死信队列(Outbox DLQ)—— OutboxProcessor 在重试超过阈值时把消息移到这里。
/// <para>操作员可以人工介入:重新入箱 / 丢弃 / 编辑 payload 后重放。</para>
/// </summary>
public sealed class OutboxDeadLetter
{
    /// <summary>原 OutboxMessage 的主键,沿用以便去重查询。</summary>
    public Guid Id { get; set; }

    /// <summary>事件类型。</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>事件载荷。</summary>
    public string Payload { get; set; } = string.Empty;

    /// <summary>事件发生时间(UTC)。</summary>
    public DateTime OccurredOn { get; set; }

    /// <summary>创建时间(UTC)。</summary>
    public DateTime CreatedOn { get; set; }

    /// <summary>进入死信的时间(UTC)。</summary>
    public DateTime DeadLetteredOn { get; set; }

    /// <summary>最后一次错误信息。</summary>
    public string Error { get; set; } = string.Empty;

    /// <summary>重试次数。</summary>
    public int RetryCount { get; set; }

    /// <summary>追踪上下文。</summary>
    public string? CorrelationId { get; set; }

    /// <summary>租户 ID。</summary>
    public string? TenantId { get; set; }

    /// <summary>优先级(原值)。</summary>
    public int Priority { get; set; }
}
