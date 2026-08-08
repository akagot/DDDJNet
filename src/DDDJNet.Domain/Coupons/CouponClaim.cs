using DDDJNet.Domain.Coupons.Events;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Coupons;

/// <summary>
/// 用户优惠券领取记录聚合根。一个 (CouponId, CustomerId) 一条记录，记录当前余额。
/// <para>
/// 这是 DDD 中典型的"按业务身份划分聚合"案例：
/// 把"用户的券"和"券的定义"分成两个聚合，避免每次核销都要加载整个 Coupon 聚合。
/// </para>
/// </summary>
public class CouponClaim : AggregateRoot<CouponClaimId>, IAuditableEntity
{
    /// <summary>所属优惠券 Id。</summary>
    public CouponId CouponId { get; private set; }

    /// <summary>用户 Id。</summary>
    public Guid CustomerId { get; private set; }

    /// <summary>领取的份数（用户可能一次领多张）。</summary>
    public int TotalQuantity { get; private set; }

    /// <summary>已使用份数。</summary>
    public int UsedQuantity { get; private set; }

    /// <summary>是否被冻结（风控场景）。</summary>
    public bool IsFrozen { get; private set; }

    /// <summary>领取时间（UTC）。</summary>
    public DateTime ClaimedOn { get; private set; }

    /// <summary>剩余可使用份数。</summary>
    public int RemainingQuantity => Math.Max(0, TotalQuantity - UsedQuantity);

    /// <summary>该记录是否还能用。</summary>
    public bool IsUsable => !IsFrozen && RemainingQuantity > 0;

    protected CouponClaim() { }

    /// <summary>工厂方法：用户领取。</summary>
    public static Result<CouponClaim> Claim(CouponId couponId, Guid customerId, int quantity)
    {
        if (customerId == Guid.Empty)
            return Error.Validation("coupon.invalid_customer", "用户 Id 不能为空。");
        if (quantity <= 0)
            return Error.Validation("coupon.invalid_quantity", "领取数量必须为正。");

        return new CouponClaim
        {
            Id = CouponClaimId.New(),
            CouponId = couponId,
            CustomerId = customerId,
            TotalQuantity = quantity,
            UsedQuantity = 0,
            IsFrozen = false,
            ClaimedOn = DateTime.UtcNow,
        };
    }

    /// <summary>
    /// 增加总份数。供"已领取过的用户再次领取"场景使用——业务侧需在调用前校验
    /// <see cref="Coupon.PerUserLimit"/>。
    /// </summary>
    public void IncreaseTotal(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("数量必须为正。", nameof(quantity));
        if (IsFrozen)
            throw new InvalidOperationException("已冻结的券不能增加份数。");

        TotalQuantity += quantity;
        UpdatedOn = DateTime.UtcNow;
    }

    /// <summary>核销：使用一张券。</summary>
    public Result Use(int quantity = 1)
    {
        if (IsFrozen)
            return Error.Conflict("coupon.frozen", "该券已被冻结，不可使用。");
        if (quantity <= 0)
            return Error.Validation("coupon.invalid_quantity", "使用数量必须为正。");
        if (quantity > RemainingQuantity)
            return Error.Conflict("coupon.insufficient", $"券余额不足：剩余 {RemainingQuantity}，请求 {quantity}。");

        UsedQuantity += quantity;
        UpdatedOn = DateTime.UtcNow;
        RaiseDomainEvent(new CouponClaimUsedEvent(Id.Value, CouponId.Value, CustomerId, quantity, RemainingQuantity));
        return Result.Success();
    }

    /// <summary>风控冻结 / 解冻。</summary>
    public Result Freeze(string? reason = null)
    {
        if (IsFrozen)
            return Error.Conflict("coupon.already_frozen", "券已处于冻结状态。");
        IsFrozen = true;
        UpdatedOn = DateTime.UtcNow;
        RaiseDomainEvent(new CouponClaimFrozenEvent(Id.Value, CouponId.Value, CustomerId, reason));
        return Result.Success();
    }
}
