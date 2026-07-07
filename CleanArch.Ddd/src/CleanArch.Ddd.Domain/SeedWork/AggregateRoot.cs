namespace CleanArch.Ddd.Domain.SeedWork;

/// <summary>
/// 聚合根。一致性的边界，外部只能通过聚合根访问聚合内部对象。
/// 领域事件由聚合根发布。
/// </summary>
/// <typeparam name="TId">标识类型。</typeparam>
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : notnull
{
    protected AggregateRoot() { }

    protected AggregateRoot(TId id) : base(id) { }
}

/// <summary>
/// 标记接口：标识一个实体为聚合根。
/// </summary>
public interface IAggregateRoot
{
    /// <summary>
    /// 当前聚合尚未派发的领域事件集合。
    /// </summary>
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    void AddDomainEvent(IDomainEvent domainEvent);

    void RemoveDomainEvent(IDomainEvent domainEvent);

    void ClearDomainEvents();
}
