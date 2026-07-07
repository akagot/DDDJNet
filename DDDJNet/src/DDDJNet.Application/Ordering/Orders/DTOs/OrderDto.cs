using DDDJNet.Domain.Ordering.Orders;
using Mapster;

namespace DDDJNet.Application.Ordering.Orders.DTOs;

/// <summary>
/// 订单列表/详情返回 DTO。注意它和领域实体 <c>Order</c> 解耦——
/// API 对外只暴露 DTO，领域结构怎么变都不影响接口契约。
/// </summary>
public sealed record OrderDto
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string Status { get; init; } = default!;
    public string Currency { get; init; } = default!;
    public decimal TotalAmount { get; init; }
    public string? Remark { get; init; }
    public DateTime PlacedOn { get; init; }
    public List<OrderItemDto> Items { get; init; } = [];
}

/// <summary>订单明细 DTO。</summary>
public sealed record OrderItemDto
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = default!;
    public decimal UnitPrice { get; init; }
    public string Currency { get; init; } = default!;
    public int Quantity { get; init; }
    public decimal SubTotal { get; init; }
}

/// <summary>Order → OrderDto 的映射配置。</summary>
public sealed class OrderMappingConfig : IMapFrom<Order>
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Order, OrderDto>()
            .Map(d => d.Id, s => s.Id.Value)
            .Map(d => d.CustomerId, s => s.CustomerId.Value)
            .Map(d => d.Status, s => s.Status.Name)
            .Map(d => d.TotalAmount, s => s.TotalAmount.Amount)
            .Map(d => d.Items, s => s.Items);

        config.NewConfig<OrderItem, OrderItemDto>()
            .Map(d => d.Id, s => s.Id.Value)
            .Map(d => d.ProductId, s => s.ProductId.Value)
            .Map(d => d.UnitPrice, s => s.UnitPrice.Amount)
            .Map(d => d.Currency, s => s.UnitPrice.Currency)
            .Map(d => d.SubTotal, s => s.SubTotal.Amount);
    }
}
