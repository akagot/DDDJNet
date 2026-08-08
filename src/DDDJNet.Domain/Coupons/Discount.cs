using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Coupons;

/// <summary>
/// 折扣值对象。把"折扣类型 + 数值"封成一个不可变的整体，规则都集中在这里。
/// <para>
/// 例：满 100 减 30 → <c>new Discount(DiscountType.FixedAmount, 30, 100)</c>；
/// 全场 8 折 → <c>new Discount(DiscountType.Percentage, 0.8m, 0)</c>。
/// </para>
/// </summary>
public sealed class Discount : ValueObject
{
    /// <summary>折扣类型。</summary>
    public DiscountType Type { get; }

    /// <summary>折扣值。固定金额时为元（如 30），百分比时为 0~1 的小数（如 0.8 表示 8 折）。</summary>
    public decimal Value { get; }

    /// <summary>最低消费门槛（元）。0 表示无门槛。</summary>
    public decimal MinOrderAmount { get; }

    /// <summary>最大优惠金额（元，百分比折扣时生效，防止 100% off 把订单干成 0）。0 表示不限。</summary>
    public decimal MaxDiscountAmount { get; }

    private Discount(DiscountType type, decimal value, decimal minOrderAmount, decimal maxDiscountAmount)
    {
        Type = type;
        Value = value;
        MinOrderAmount = minOrderAmount;
        MaxDiscountAmount = maxDiscountAmount;
    }

    /// <summary>工厂方法：构造一个折扣值对象，所有不变量都在这里守住。</summary>
    public static Result<Discount> Create(DiscountType type, decimal value, decimal minOrderAmount = 0, decimal maxDiscountAmount = 0)
    {
        if (type == DiscountType.FixedAmount && value <= 0)
            return Error.Validation("coupon.invalid_fixed_value", "固定折扣金额必须为正数。");
        if (type == DiscountType.Percentage && (value <= 0m || value >= 1m))
            return Error.Validation("coupon.invalid_percentage", "百分比折扣必须在 (0, 1) 区间内。");
        if (minOrderAmount < 0)
            return Error.Validation("coupon.invalid_min_amount", "最低消费门槛不能为负。");
        if (maxDiscountAmount < 0)
            return Error.Validation("coupon.invalid_max_discount", "最大优惠金额不能为负。");

        return new Discount(type, value, minOrderAmount, maxDiscountAmount);
    }

    /// <summary>计算实际优惠金额。订单总额为 0 时返回 0。</summary>
    public decimal Calculate(decimal orderAmount)
    {
        if (orderAmount < MinOrderAmount) return 0m;

        var raw = Type == DiscountType.FixedAmount
            ? Value
            : Math.Round(orderAmount * Value, 2, MidpointRounding.AwayFromZero);

        if (MaxDiscountAmount > 0 && raw > MaxDiscountAmount)
            raw = MaxDiscountAmount;

        // 实际优惠不能超过订单金额本身
        return raw > orderAmount ? orderAmount : raw;
    }

    /// <inheritdoc/>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Type;
        yield return Value;
        yield return MinOrderAmount;
        yield return MaxDiscountAmount;
    }
}
