using DDDJNet.Shared.Common;

namespace DDDJNet.Sample.OrderService.Domain.Orders;

/// <summary>订单行(实体,隶属于 Order 聚合)。</summary>
public sealed class OrderLine
{
    public string ProductId { get; private set; } = default!;
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; } = default!;

    private OrderLine() { }

    public OrderLine(string productId, int quantity, Money unitPrice)
    {
        Guard.AgainstNullOrEmpty(productId);
        Guard.AgainstNegative(quantity);
        Guard.AgainstNull(unitPrice);

        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Money Subtotal() => UnitPrice.Multiply(Quantity);
}
