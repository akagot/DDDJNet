using MediatR;

namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 领域事件标记接口。继承自 MediatR 的 <see cref="INotification"/>，
/// 这样领域事件既能保持"领域层自己定义"的纯粹性，又能被应用层的 MediatR 管道无缝调度。
/// <para>
/// 领域事件代表"领域中已经发生的重要事情"，比如"订单已下单"、"库存已扣减"。
/// 聚合根产生事件、仓储在保存时发布事件、其它限界上下文或副作用处理器订阅事件——解耦由此而来。
/// </para>
/// </summary>
public interface IDomainEvent : INotification
{
    /// <summary>事件发生时间（UTC）。</summary>
    DateTime OccurredOn { get; }
}
