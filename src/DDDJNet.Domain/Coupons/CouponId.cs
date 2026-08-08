using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Coupons;

/// <summary>
/// 优惠券强类型 Id。强类型 Id 能让"传错参数"在编译期就翻车。
/// </summary>
public readonly record struct CouponId
{
    public Guid Value { get; }
    private CouponId(Guid value) => Value = value;
    public static CouponId New() => new(Guid.NewGuid());
    public static CouponId From(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}

/// <summary>
/// 用户领取记录 Id（每张券每个用户一条记录）。
/// </summary>
public readonly record struct CouponClaimId
{
    public Guid Value { get; }
    private CouponClaimId(Guid value) => Value = value;
    public static CouponClaimId New() => new(Guid.NewGuid());
    public static CouponClaimId From(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}
