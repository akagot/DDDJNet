using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Coupons;

/// <summary>
/// 优惠券状态机。
/// </summary>
public sealed class CouponStatus : Enumeration<CouponStatus>
{
    public static readonly CouponStatus Draft = new(nameof(Draft), 0);
    public static readonly CouponStatus Active = new(nameof(Active), 1);
    public static readonly CouponStatus Paused = new(nameof(Paused), 2);
    public static readonly CouponStatus Expired = new(nameof(Expired), 3);
    public static readonly CouponStatus Depleted = new(nameof(Depleted), 4);

    private CouponStatus(string name, int value) : base(name, value) { }

    public bool CanBeActivated() => this == Draft || this == Paused;
    public bool IsUsable() => this == Active;
}
