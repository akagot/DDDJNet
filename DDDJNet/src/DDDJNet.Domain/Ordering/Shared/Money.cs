using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Shared;

/// <summary>
/// 金额值对象 = 数量 + 币种。这是 DDD 经典值对象案例：
/// <list type="bullet">
/// <item>不可变（修改金额要返回新实例）。</item>
/// <item>靠"数量+币种"判定相等。</item>
/// <item>运算必须同币种，否则报错——把"币种不一致"这种 bug 挡在编译/运行期最前哨。</item>
/// </list>
/// </summary>
public sealed class Money : ValueObject
{
    /// <summary>金额数量（用 decimal 而非 double，避免浮点精度坑）。</summary>
    public decimal Amount { get; }

    /// <summary>ISO 4217 币种代码，例如 "CNY"、"USD"。</summary>
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = Math.Round(amount, 2);
        Currency = currency.ToUpperInvariant();
    }

    /// <summary>工厂方法：构造一个金额。负数会被拒绝（金额本身不该为负，"欠款"用别的概念表达）。</summary>
    public static Money Of(decimal amount, string currency)
    {
        if (amount < 0)
            throw new ArgumentException("金额不能为负。", nameof(amount));
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new ArgumentException("币种必须是 3 位 ISO 4217 代码，例如 CNY。", nameof(currency));

        return new Money(amount, currency);
    }

    /// <summary>零元（常用于初始化）。</summary>
    public static Money Zero(string currency) => new(0, currency);

    /// <summary>加法：必须同币种。</summary>
    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    /// <summary>减法：必须同币种。</summary>
    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount - other.Amount, Currency);
    }

    /// <summary>乘法（按数量缩放，比如单价 × 数量）。</summary>
    public Money Multiply(int quantity) => new(Amount * quantity, Currency);

    private void EnsureSameCurrency(Money other)
    {
        if (!string.Equals(Currency, other.Currency, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"币种不一致：{Currency} vs {other.Currency}，无法运算。");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount:0.00} {Currency}";
}
