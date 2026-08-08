using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Orders;

/// <summary>订单已下立的集成事件(用于跨服务通知库存预占、营销发券等)。</summary>
public sealed record OrderPlacedIntegrationEvent(
    Guid EventId,
    DateTime OccurredOn,
    string OrderId,
    string CustomerId,
    decimal TotalAmount,
    string Currency,
    IReadOnlyList<OrderPlacedLine> Lines) : IntegrationEvent;

/// <summary>订单行信息(用于集成事件跨服务传输)。</summary>
public sealed record OrderPlacedLine(string ProductId, int Quantity, decimal UnitPrice);
