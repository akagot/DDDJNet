namespace DDDJNet.Domain.Outbox;

/// <summary>
/// Inbox 模式 —— 消费端幂等性表。
/// <para>
/// 消费者在处理消息前先 <c>INSERT</c> 一条 <c>InboxMessage</c> 记录,主键冲突 → 跳过;
/// 处理成功后更新 <c>ProcessedOn</c>。这样**同一消息即使被 MQ 投递多次,也只会执行一次业务逻辑**。</para>
/// </summary>
public sealed class InboxMessage
{
    /// <summary>消息 ID(主键,通常来自 MQ 的 <c>MessageId</c> / <c>EventId</c>)。</summary>
    public Guid MessageId { get; set; }

    /// <summary>消息类型(全限定名,便于消费端路由)。</summary>
    public string MessageType { get; set; } = string.Empty;

    /// <summary>消费者类型(全限定名,区分不同 Handler)。</summary>
    public string ConsumerType { get; set; } = string.Empty;

    /// <summary>消息体(序列化后的 JSON / Avro / Protobuf)。</summary>
    public string Payload { get; set; } = string.Empty;

    /// <summary>接收到消息的时间(UTC)。</summary>
    public DateTime ReceivedOn { get; set; }

    /// <summary>处理完成的时间(UTC);<c>null</c> 表示未完成。</summary>
    public DateTime? ProcessedOn { get; set; }

    /// <summary>处理失败的错误信息。</summary>
    public string? Error { get; set; }

    /// <summary>重试次数。</summary>
    public int RetryCount { get; set; }
}
