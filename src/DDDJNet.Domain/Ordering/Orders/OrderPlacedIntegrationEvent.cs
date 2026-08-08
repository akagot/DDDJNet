using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Orders;

/// <summary>订单已下立的集成事件(用于跨服务通知库存预占、营销发券等)。</summary>
/// <remarks>
/// <para>EventId、OccurredOn 由基类 <see cref="DDDJNet.Domain.SeedWork.IntegrationEvent"/> 默认生成,
/// 业务字段为 OrderId / CustomerId / TotalAmount / Currency / Lines。</para>
/// </remarks>
public sealed record OrderPlacedIntegrationEvent(
    string OrderId,
    string CustomerId,
    decimal TotalAmount,
    string Currency,
    IReadOnlyList<OrderPlacedLine> Lines) : IntegrationEvent;

/// <summary>订单行信息(用于集成事件跨服务传输)。</summary>
public sealed record OrderPlacedLine(string ProductId, int Quantity, decimal UnitPrice);
