using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Sample.OrderService.Domain.Orders.Events;

/// <summary>订单下立的集成事件(走 Outbox → RabbitMQ → 库存服务、营销服务等)。</summary>
public sealed record OrderPlacedIntegrationEvent(
    Guid EventId,
    DateTime OccurredOn,
    string OrderId,
    string CustomerId,
    decimal TotalAmount,
    string Currency,
    IReadOnlyList<OrderPlacedLine> Lines) : IntegrationEvent;

public sealed record OrderPlacedLine(string ProductId, int Quantity, decimal UnitPrice);
