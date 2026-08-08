namespace DDDJNet.Domain.Coupons;

/// <summary>
/// 折扣类型——固定金额还是百分比，决定了 <see cref="Calculate"/> 走哪条分支。
/// </summary>
public enum DiscountType
{
    /// <summary>固定金额减免，例如 -¥30。</summary>
    FixedAmount = 1,

    /// <summary>按订单总额百分比减免，例如 8 折 = 20% off。</summary>
    Percentage = 2,
}
