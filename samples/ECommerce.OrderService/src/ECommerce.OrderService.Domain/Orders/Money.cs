using DDDJNet.Shared.Common;

namespace DDDJNet.Sample.OrderService.Domain.Orders;

/// <summary>
/// 金额值对象(值对象 = 不可变 + 相等性按值比较 + 自带校验)。
/// <para>避免"价格用 double"导致的浮点精度问题(经典: 0.1 + 0.2 != 0.3)。</para>
/// </summary>
public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency) => new(0m, currency);

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException($"币种不一致: {Currency} vs {other.Currency}");
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Multiply(int factor) => new(Amount * factor, Currency);

    public static Money operator +(Money a, Money b) => a.Add(b);
    public static Money operator *(Money a, int factor) => a.Multiply(factor);

    public override string ToString() => $"{Amount:N2} {Currency}";
}
