using CleanArch.Ddd.Domain.SeedWork;

namespace CleanArch.Ddd.Domain.Products;

/// <summary>
/// 货币价值对象。由金额与货币代码组成，不可变。
/// 体现了 DDD 中"值对象封装业务规则"的理念。
/// </summary>
public sealed class Money : ValueObject
{
    /// <summary>金额。最小单位为元。</summary>
    public decimal Amount { get; }

    /// <summary>ISO 4217 货币代码，如 CNY / USD。</summary>
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Create(decimal amount, string currency = "CNY")
    {
        DomainException.When(amount < 0, "金额不能为负", "MONEY_NEGATIVE");
        DomainException.When(string.IsNullOrWhiteSpace(currency), "货币代码不能为空", "MONEY_CURRENCY_EMPTY");
        DomainException.When(currency.Length != 3, "货币代码必须为 3 位 ISO 4217", "MONEY_CURRENCY_INVALID");

        return new Money(decimal.Round(amount, 2, MidpointRounding.ToEven), currency.ToUpperInvariant());
    }

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return Create(Amount - other.Amount, Currency);
    }

    public Money Multiply(int quantity)
    {
        DomainException.When(quantity < 0, "数量不能为负", "MONEY_QTY_NEGATIVE");
        return new Money(Amount * quantity, Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        DomainException.When(
            !Currency.Equals(other.Currency, StringComparison.Ordinal),
            $"货币不匹配：{Currency} vs {other.Currency}",
            "MONEY_CURRENCY_MISMATCH");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount:N2} {Currency}";
}
