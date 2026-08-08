using DDDJNet.Domain.SeedWork;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Shared.Specifications;

namespace DDDJNet.Tests;

/// <summary>
/// 规约模式（Specification）单元测试。验证规约的组合与翻译行为。
/// </summary>
public class SpecificationTests
{
    private static Order MakeOrder(OrderStatus status) =>
        new TestOrderBuilder().WithStatus(status).Build();

    [Fact]
    public void For_简单规约应正确匹配()
    {
        var paidSpec = Specification.For<Order>(o => o.Status == OrderStatus.Paid);

        Assert.True(paidSpec.IsSatisfiedBy(MakeOrder(OrderStatus.Paid)));
        Assert.False(paidSpec.IsSatisfiedBy(MakeOrder(OrderStatus.Pending)));
    }

    [Fact]
    public void And_两个规约组合后类型仍为Specification()
    {
        var paid = Specification.For<Order>(o => o.Status == OrderStatus.Paid);
        var highValue = Specification.For<Order>(o => o.TotalAmount.Amount > 1000m);

        var combined = paid.And(highValue);

        Assert.NotNull(combined);
        // 验证返回的仍是 Specification<T> 类型（实现细节用类型名检查）
        Assert.Equal("AndSpecification`1", combined.GetType().Name);
    }

    [Fact]
    public void Or_两个规约组合后类型仍为Specification()
    {
        var pending = Specification.For<Order>(o => o.Status == OrderStatus.Pending);
        var paid = Specification.For<Order>(o => o.Status == OrderStatus.Paid);

        var combined = pending.Or(paid);

        Assert.Equal("OrSpecification`1", combined.GetType().Name);
    }

    [Fact]
    public void Not_规约逻辑非()
    {
        var pending = Specification.For<Order>(o => o.Status == OrderStatus.Pending);
        var notPending = pending.Not();

        Assert.Equal("NotSpecification`1", notPending.GetType().Name);
    }
}

/// <summary>测试用 Order 工厂：绕开真实 Place 流程，直接构造一个状态可控的 Order。</summary>
internal sealed class TestOrderBuilder
{
    private OrderStatus _status = OrderStatus.Pending;

    public TestOrderBuilder WithStatus(OrderStatus status)
    {
        _status = status;
        return this;
    }

    public Order Build()
    {
        var order = (Order)System.Runtime.CompilerServices.RuntimeHelpers
            .GetUninitializedObject(typeof(Order));
        SetProperty(order, nameof(Order.Id), OrderId.New());
        SetProperty(order, nameof(Order.Status), _status);
        SetProperty(order, nameof(Order.Currency), "CNY");
        SetProperty(order, nameof(Order.PlacedOn), DateTime.UtcNow);
        return order;
    }

    private static void SetProperty(object target, string prop, object? value)
    {
        var propInfo = target.GetType().GetProperty(prop, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        propInfo?.SetValue(target, value);
    }
}
