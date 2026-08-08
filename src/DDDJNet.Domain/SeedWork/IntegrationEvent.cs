namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 集成事件（Integration Event）—— 用于跨限界上下文、跨微服务传递的"业务消息"。
/// <para>
/// 与 <see cref="IDomainEvent"/>（领域事件）的区别：
/// <list type="bullet">
/// <item><b>领域事件</b>：进程内、立即、最终一致；由聚合根发出，基础设施层用 MediatR 同步派发。</item>
/// <item><b>集成事件</b>：跨进程、跨服务、最终一致；走消息中间件（RabbitMQ/Kafka 等），先入 Outbox 再投递。</item>
/// </list>
/// </para>
/// <para>
/// <b>关键设计</b>：本接口<b>同时继承</b> <see cref="IDomainEvent"/>，这样聚合根可以
/// 用 <c>RaiseDomainEvent</c> 把它加进 <c>DomainEvents</c> 集合里，
/// 由 <c>OutboxSaveChangesInterceptor</c> 统一收集，<b>不必再单独维护一个 "IntegrationEvents" 集合</b>。
/// 这种"一个集合、双向分发"的模式既保持了 <c>IHasIntegrationEvents</c> 抽象的语义清晰度，
/// 又把 Outbox 拦截器的实现简化为"扫描所有领域事件"（详见 OutboxSaveChangesInterceptor 注释）。
/// </para>
/// <para>
/// 使用 <see cref="Outbox.OutboxMessage"/> 实体 + 基础设施层的 <c>OutboxSaveChangesInterceptor</c>
/// 保证"业务保存"与"事件入箱"的原子性；后台进程再从 Outbox 拉出来发到 MQ。</para>
/// </summary>
public interface IIntegrationEvent : IDomainEvent
{
    /// <summary>事件唯一 Id（用于去重 / Inbox 幂等校验）。</summary>
    Guid EventId { get; }

    /// <summary>事件类型（用于消息中间件路由 + 反序列化）。</summary>
    string EventType { get; }
}

/// <summary>
/// 集成事件抽象基类。继承 <see cref="DomainEvent"/> 的所有能力，
/// 多 <see cref="EventId"/> 用于去重，<see cref="EventType"/> 用于多态消息分发。
/// <para>
/// 推荐所有集成事件都继承本类，避免手写重复代码。</para>
/// </summary>
public abstract record IntegrationEvent : DomainEvent, IIntegrationEvent
{
    /// <inheritdoc/>
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <inheritdoc/>
    public string EventType => GetType().FullName ?? GetType().Name;
}
