using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Orders;

/// <summary>订单状态变化的集成事件(用于通知下游:发货、取消、完成等)。</summary>
public sealed record OrderStatusChangedIntegrationEvent(
    Guid EventId,
    DateTime OccurredOn,
    string OrderId,
    string FromStatus,
    string ToStatus,
    string? Reason) : IntegrationEvent;
