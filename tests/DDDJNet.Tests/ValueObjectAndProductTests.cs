using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Ordering.Products;
using DDDJNet.Domain.Ordering.Shared;
using DDDJNet.Shared.Common;

namespace DDDJNet.Tests;

/// <summary>
/// 值对象与商品聚合测试。验证"非法状态不可表达"的设计理念。
/// </summary>
public class ValueObjectAndProductTests
{
    [Fact]
    public void Money_相同金额与币种应相等()
    {
        var a = Money.Of(100, "CNY");
        var b = Money.Of(100, "cny"); // 大小写不敏感
        Assert.Equal(a, b);
    }

    [Fact]
    public void Money_不同币种相加应抛异常()
    {
        var cny = Money.Of(100, "CNY");
        var usd = Money.Of(10, "USD");
        Assert.Throws<InvalidOperationException>(() => cny.Add(usd));
    }

    [Fact]
    public void Money_负数应被拒绝()
    {
        Assert.Throws<ArgumentException>(() => Money.Of(-1, "CNY"));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("@no-user.com")]
    [InlineData("")]
    public void Email_非法邮箱应抛异常(string bad)
    {
        Assert.ThrowsAny<ArgumentException>(() => Email.Create(bad));
    }

    [Fact]
    public void Email_合法邮箱应小写化()
    {
        var email = Email.Create("Hello@World.COM");
        Assert.Equal("hello@world.com", email.Value);
    }

    [Fact]
    public void Email_相同地址应相等()
    {
        Assert.Equal(Email.Create("a@b.com"), Email.Create("A@B.COM"));
    }

    [Fact]
    public void Sku_应规范化为大写()
    {
        var sku = Sku.Create("kb-001");
        Assert.Equal("KB-001", sku.Value);
    }

    [Fact]
    public void Product_库存不足扣减应返回失败Result()
    {
        var product = Product.Create("鼠标", Sku.Create("MS-001"), Money.Of(50, "CNY"), 5).Value;

        var result = product.DeductStock(10);
        Assert.True(result.IsFailure);
        Assert.Equal("product.insufficient_stock", result.Error.Code);
        Assert.Equal(5, product.Stock); // 库存没变
    }

    [Fact]
    public void Product_正常扣减库存应成功()
    {
        var product = Product.Create("鼠标", Sku.Create("MS-001"), Money.Of(50, "CNY"), 10).Value;

        var result = product.DeductStock(3);
        Assert.True(result.IsSuccess);
        Assert.Equal(7, product.Stock);
    }

    [Fact]
    public void OrderStatus_状态机规则正确()
    {
        Assert.True(OrderStatus.Pending.CanTransitionTo(OrderStatus.Paid));
        Assert.True(OrderStatus.Paid.CanTransitionTo(OrderStatus.Shipped));
        Assert.True(OrderStatus.Shipped.CanTransitionTo(OrderStatus.Completed));
        Assert.True(OrderStatus.Pending.CanTransitionTo(OrderStatus.Cancelled));
        Assert.True(OrderStatus.Paid.CanTransitionTo(OrderStatus.Cancelled));

        // 已发货不能取消
        Assert.False(OrderStatus.Shipped.CanTransitionTo(OrderStatus.Cancelled));
        // 不能倒退
        Assert.False(OrderStatus.Paid.CanTransitionTo(OrderStatus.Pending));
    }

    [Fact]
    public void Customer_创建客户成功()
    {
        var email = Email.Create("alice@example.com");
        var addr = Address.Create("北京", "北京市", "朝阳区建国路1号");

        var result = Customer.Create("Alice", email, addr);

        Assert.True(result.IsSuccess);
        Assert.Equal("Alice", result.Value.Name);
        Assert.Equal(addr, result.Value.ShippingAddress);
    }
}
