namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 聚合根基类。聚合（Aggregate）=一组紧密相关的对象，对外作为一个整体被加载、修改、持久化；
/// 聚合根（Aggregate Root）=这组对象的"门面"，外部只能通过它来操作聚合内部，从而保证不变量（Invariant）。
/// <para>
/// 举个例子：<c>Order</c> 是聚合根，<c>OrderItem</c> 是它内部的实体。
/// 你不能绕过 <c>Order</c> 直接改 <c>OrderItem</c>，否则订单总价的约束就没人守了。
/// </para>
/// <para>
/// 这里还承载了"领域事件"的收集箱：聚合根在执行业务方法时 <see cref="RaiseDomainEvent"/>，
/// 仓储保存后由基础设施统一发布出去。</para>
/// </summary>
/// <typeparam name="TId">聚合根主键类型。</typeparam>
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : notnull
{
    // 领域事件收集箱：用一个 List 存，发布后清空。并发场景下用 ConcurrentQueue 更稳，
    // 但聚合根通常在单次请求线程内使用，List 足够且更轻量。
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>尚未发布的领域事件（只读视图）。</summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>添加一个领域事件到收集箱。</summary>
    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    /// <summary>清空领域事件（仓储保存成功后调用）。</summary>
    public void ClearDomainEvents() => _domainEvents.Clear();
}

/// <summary>
/// 聚合根标记接口，同时暴露领域事件能力，方便仓储/拦截器统一处理（无需泛型）。
/// </summary>
public interface IAggregateRoot
{
    /// <summary>尚未发布的领域事件（只读视图）。</summary>
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    /// <summary>清空领域事件（仓储保存成功后调用）。</summary>
    void ClearDomainEvents();
}
