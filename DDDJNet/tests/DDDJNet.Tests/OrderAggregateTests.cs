using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Ordering.Orders.Events;
using DDDJNet.Domain.Ordering.Products;
using DDDJNet.Domain.Ordering.Shared;
using DDDJNet.Shared.Common;

namespace DDDJNet.Tests;

/// <summary>
/// 订单聚合根测试。这些测试既是质量保障，也是"如何使用 DDDJNet 领域层"的活文档。
/// </summary>
public class OrderAggregateTests
{
    private static readonly CustomerId CustomerId = CustomerId.New();

    private static (Product Product, Money Price) MakeProduct(string name = "键盘", decimal price = 199m)
    {
        var priceVo = Money.Of(price, "CNY");
        var result = Product.Create(name, Sku.Create("KB-001"), priceVo, 100);
        return (result.Value, priceVo);
    }

    [Fact]
    public void Place_成功创建订单并抛出领域事件()
    {
        // 准备
        var (product, price) = MakeProduct();

        // 执行
        var result = Order.Place(
            CustomerId, "CNY",
            [(product.Id, product.Name, price, 2)]);

        // 断言
        Assert.True(result.IsSuccess);
        var order = result.Value;
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(398m, order.TotalAmount.Amount); // 199 * 2
        Assert.Single(order.Items);
        // 领域事件应该被抛出
        Assert.Contains(order.DomainEvents, e => e is OrderPlacedEvent);
    }

    [Fact]
    public void Place_空明细行应返回校验失败()
    {
        var result = Order.Place(CustomerId, "CNY", []);

        Assert.True(result.IsFailure);
        Assert.Equal("order.empty_lines", result.Error.Code);
    }

    [Fact]
    public void Place_币种不一致应失败()
    {
        var (_, price) = MakeProduct();
        // 明细用 CNY，订单用 USD → 不一致
        var result = Order.Place(
            CustomerId, "USD",
            [(ProductId.New(), "测试", price, 1)]);

        Assert.True(result.IsFailure);
        Assert.Equal("order.currency_mismatch", result.Error.Code);
    }

    [Fact]
    public void 状态机_Pending到Paid到Shipped到Completed应依次成功()
    {
        var (product, price) = MakeProduct();
        var order = Order.Place(CustomerId, "CNY", [(product.Id, product.Name, price, 1)]).Value;

        Assert.True(order.MarkAsPaid().IsSuccess);
        Assert.Equal(OrderStatus.Paid, order.Status);

        Assert.True(order.Ship().IsSuccess);
        Assert.Equal(OrderStatus.Shipped, order.Status);

        Assert.True(order.Complete().IsSuccess);
        Assert.Equal(OrderStatus.Completed, order.Status);

        // 每次状态变更都应有事件
        Assert.Equal(3, order.DomainEvents.Count(e => e is OrderStatusChangedEvent));
    }

    [Fact]
    public void 状态机_跳过支付直接发货应失败()
    {
        var (product, price) = MakeProduct();
        var order = Order.Place(CustomerId, "CNY", [(product.Id, product.Name, price, 1)]).Value;

        var result = order.Ship(); // Pending → Shipped 非法
        Assert.True(result.IsFailure);
        Assert.Equal("order.invalid_transition", result.Error.Code);
        Assert.Equal(OrderStatus.Pending, order.Status); // 状态没变
    }

    [Fact]
    public void Cancel_已完成订单不能取消()
    {
        var (product, price) = MakeProduct();
        var order = Order.Place(CustomerId, "CNY", [(product.Id, product.Name, price, 1)]).Value;
        order.MarkAsPaid();
        order.Ship();
        order.Complete();

        var result = order.Cancel("不想要了");
        Assert.True(result.IsFailure);
        Assert.Equal("order.cannot_cancel", result.Error.Code);
    }

    [Fact]
    public void Cancel_待支付订单可以取消()
    {
        var (product, price) = MakeProduct();
        var order = Order.Place(CustomerId, "CNY", [(product.Id, product.Name, price, 1)]).Value;

        var result = order.Cancel("改主意了");
        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal("改主意了", order.Remark);
    }
}
