using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Orders;

/// <summary>订单状态变化的集成事件(用于通知下游:发货、取消、完成等)。</summary>
/// <remarks>EventId / OccurredOn 由基类默认生成,业务字段为 OrderId / FromStatus / ToStatus / Reason。</remarks>
public sealed record OrderStatusChangedIntegrationEvent(
    string OrderId,
    string FromStatus,
    string ToStatus,
    string? Reason) : IntegrationEvent;
