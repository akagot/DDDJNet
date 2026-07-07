using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Orders.Events;

/// <summary>
/// 领域事件：订单已下单。订单创建成功后由 <c>Order</c> 聚合根抛出。
/// 订阅方可以做：发邮件、扣库存、写统计、推送通知……这些副作用都不该耦合在订单聚合里。
/// </summary>
/// <param name="OrderId">订单 Id。</param>
/// <param name="CustomerId">下单客户 Id。</param>
/// <param name="TotalAmount">订单总金额。</param>
public sealed record OrderPlacedEvent(Guid OrderId, Guid CustomerId, decimal TotalAmount) : DomainEvent;

/// <summary>
/// 领域事件：订单状态已变更。订阅方可据此触发"已支付→通知发货"等流程。
/// </summary>
/// <param name="OrderId">订单 Id。</param>
/// <param name="FromStatus">原状态名。</param>
/// <param name="ToStatus">新状态名。</param>
public sealed record OrderStatusChangedEvent(Guid OrderId, string FromStatus, string ToStatus) : DomainEvent;
