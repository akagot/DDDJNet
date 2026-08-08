using DDDJNet.Sample.OrderService.Domain.Orders;
using DDDJNet.Shared.Common;
using FluentAssertions;
using Xunit;

namespace DDDJNet.Sample.OrderService.UnitTests;

/// <summary>Order 聚合根单元测试 —— 演示 DDDJNet 推荐的"业务规则即测试"风格。</summary>
public class OrderTests
{
    [Fact]
    public void Place_With_Valid_Data_Should_Succeed_And_Raise_DomainEvent()
    {
        // Arrange
        var orderId = OrderId.New();
        var address = new Address("CN", "Shanghai", "Shanghai", "Nanjing Rd 100");

        // Act
        var result = Order.Place(
            orderId,
            "cust-001",
            address,
            new[] { ("sku-001", 2, new Money(99m, "CNY")) });

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(OrderStatus.Placed);
        result.Value.TotalAmount.Amount.Should().Be(198m);
        result.Value.DomainEvents.Should().ContainSingle(e => e is Events.OrderPlacedDomainEvent);
    }

    [Fact]
    public void Place_With_Empty_Lines_Should_Fail()
    {
        var address = new Address("CN", "Shanghai", "Shanghai", "Nanjing Rd 100");
        var result = Order.Place(OrderId.New(), "cust-001", address, Array.Empty<(string, int, Money)>());
        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Cancel_A_Placed_Order_Should_Succeed()
    {
        var address = new Address("CN", "Shanghai", "Shanghai", "Nanjing Rd 100");
        var order = Order.Place(
            OrderId.New(),
            "cust-001",
            address,
            new[] { ("sku-001", 1, new Money(50m, "CNY")) }).Value;

        var result = order.Cancel("Customer requested");
        result.IsSuccess.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_An_Already_Cancelled_Order_Should_Conflict()
    {
        var address = new Address("CN", "Shanghai", "Shanghai", "Nanjing Rd 100");
        var order = Order.Place(
            OrderId.New(),
            "cust-001",
            address,
            new[] { ("sku-001", 1, new Money(50m, "CNY")) }).Value;

        order.Cancel("first cancel");
        var second = order.Cancel("second cancel");
        second.IsFailure.Should().BeTrue();
        second.Error.Type.Should().Be(ErrorType.Conflict);
    }
}
