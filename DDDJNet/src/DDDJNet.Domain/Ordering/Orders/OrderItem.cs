using DDDJNet.Domain.Ordering.Products;
using DDDJNet.Domain.Ordering.Shared;
using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Orders;

/// <summary>
/// 订单明细行——订单聚合内部的实体。注意它不是聚合根，外部不能直接持有或修改它，
/// 一切改动都必须经过 <see cref="Order"/> 聚合根（保证订单总价等不变量不被破坏）。
/// </summary>
public class OrderItem : Entity<OrderItemId>
{
    /// <summary>所属订单 Id（外键，但不暴露导航属性给外部随意改）。</summary>
    public OrderId OrderId { get; private set; } = default!;

    /// <summary>商品 Id。</summary>
    public ProductId ProductId { get; private set; } = default!;

    /// <summary>下单时的商品名快照（商品名日后改名也不影响历史订单）。</summary>
    public string ProductName { get; private set; } = default!;

    /// <summary>下单时的单价快照。</summary>
    public Money UnitPrice { get; private set; } = default!;

    /// <summary>购买数量（必须 &gt; 0）。</summary>
    public int Quantity { get; private set; }

    /// <summary>该行小计 = 单价 × 数量。</summary>
    public Money SubTotal => UnitPrice.Multiply(Quantity);

    // 受保护构造，供 EF Core 反序列化与 Order 聚合根内部创建使用。
    protected OrderItem() { }

    /// <summary>工厂方法：仅供 Order 聚合根调用。</summary>
    internal static OrderItem Create(OrderId orderId, ProductId productId, string productName, Money unitPrice, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("购买数量必须大于 0。", nameof(quantity));

        return new OrderItem
        {
            Id = OrderItemId.New(),
            OrderId = orderId,
            ProductId = productId,
            ProductName = productName,
            UnitPrice = unitPrice,
            Quantity = quantity,
        };
    }
}

/// <summary>订单明细行强类型 Id。</summary>
public readonly record struct OrderItemId
{
    public Guid Value { get; }
    private OrderItemId(Guid value) => Value = value;
    public static OrderItemId New() => new(Guid.NewGuid());
    public static OrderItemId From(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}
