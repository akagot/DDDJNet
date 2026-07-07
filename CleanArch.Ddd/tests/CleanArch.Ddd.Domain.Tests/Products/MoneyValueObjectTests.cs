using CleanArch.Ddd.Domain.Products;
using FluentAssertions;

namespace CleanArch.Ddd.Domain.Tests.Products;

public class MoneyValueObjectTests
{
    [Fact]
    public void Create_WithValidValues_ShouldRoundToTwoDecimals()
    {
        var money = Money.Create(10.125m, "cny");
        money.Amount.Should().Be(10.12m);
        money.Currency.Should().Be("CNY");
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldThrow()
    {
        var act = () => Money.Create(-1, "CNY");
        act.Should().Throw<Domain.SeedWork.DomainException>().WithMessage("金额不能为负");
    }

    [Fact]
    public void Add_DifferentCurrencies_ShouldThrow()
    {
        var a = Money.Create(10, "CNY");
        var b = Money.Create(5, "USD");
        var act = () => a.Add(b);
        act.Should().Throw<Domain.SeedWork.DomainException>();
    }

    [Fact]
    public void Equals_SameAmountAndCurrency_ShouldBeEqual()
    {
        var a = Money.Create(100, "CNY");
        var b = Money.Create(100, "CNY");
        a.Should().Be(b);
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void Multiply_ShouldReturnTotalAmount()
    {
        var unit = Money.Create(12.5m, "CNY");
        var total = unit.Multiply(4);
        total.Amount.Should().Be(50m);
    }
}
