using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 可产生集成事件(Integration Event)的实体/聚合根的标记接口。
/// <para>
/// 区分 <see cref="IDomainEvent"/> 与 <see cref="IIntegrationEvent"/>:
/// 领域事件是进程内、立即处理;集成事件是跨服务、最终一致、需要落 Outbox。</para>
/// <para>
/// 把"集成事件集合"从 <see cref="AggregateRoot{TId}"/> 里抽出来,
/// 让纯进程内聚合根不需要为这个能力付内存代价。</para>
/// </summary>
public interface IHasIntegrationEvents
{
    /// <summary>待发布的集成事件(只读)。</summary>
    IReadOnlyList<IIntegrationEvent> IntegrationEvents { get; }

    /// <summary>添加一个集成事件,SaveChanges 时由 <c>OutboxSaveChangesInterceptor</c> 收集入箱。</summary>
    void AddIntegrationEvent(IIntegrationEvent @event);

    /// <summary>清空集成事件(拦截器持久化 Outbox 后调用)。</summary>
    void ClearIntegrationEvents();
}

/// <summary>
/// <see cref="IHasIntegrationEvents"/> 的便捷基类,内置集合。
/// </summary>
public abstract class HasIntegrationEvents : IHasIntegrationEvents
{
    private readonly List<IIntegrationEvent> _integrationEvents = [];

    /// <inheritdoc/>
    public IReadOnlyList<IIntegrationEvent> IntegrationEvents => _integrationEvents.AsReadOnly();

    /// <inheritdoc/>
    public void AddIntegrationEvent(IIntegrationEvent @event) =>
        _integrationEvents.Add(Guard.AgainstNull(@event));

    /// <inheritdoc/>
    public void ClearIntegrationEvents() => _integrationEvents.Clear();
}
