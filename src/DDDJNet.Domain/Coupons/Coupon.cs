using DDDJNet.Domain.Coupons.Events;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Coupons;

/// <summary>
/// 优惠券聚合根。整个 Coupon 上下文的"主角"。
/// <para>
/// 优惠券 = "可以重复领取的活动定义"，记录"发多少、用多少、剩多少"；
/// 用户领取后会生成 <see cref="CouponClaim"/>，那是另一个聚合。
/// </para>
/// <para>
/// 这个聚合不变量：
/// <list type="bullet">
/// <item>总量、总领取数、已使用数三者一致：<c>Used &lt;= Claimed &lt;= Total</c>。</item>
/// <item>状态机：Draft → Active → (Paused → Active) / Expired / Depleted。</item>
/// <item>折扣规则在 <see cref="Discount"/> 值对象里。</item>
/// </list>
/// </para>
/// </summary>
public class Coupon : AggregateRoot<CouponId>, IAuditableEntity
{
    /// <summary>优惠券名（运营起的名字）。</summary>
    public string Name { get; private set; } = default!;

    /// <summary>优惠码（用户输入的串，唯一）。</summary>
    public string Code { get; private set; } = default!;

    /// <summary>折扣值对象。</summary>
    public Discount Discount { get; private set; } = default!;

    /// <summary>总发行量。0 表示不限量。</summary>
    public int TotalQuantity { get; private set; }

    /// <summary>已被领取的总量。</summary>
    public int ClaimedQuantity { get; private set; }

    /// <summary>已被使用的总量（核销数）。</summary>
    public int UsedQuantity { get; private set; }

    /// <summary>每位用户限领数量。0 表示不限。</summary>
    public int PerUserLimit { get; private set; }

    /// <summary>生效时间（UTC）。</summary>
    public DateTime ValidFrom { get; private set; }

    /// <summary>失效时间（UTC）。</summary>
    public DateTime ValidUntil { get; private set; }

    /// <summary>当前状态。</summary>
    public CouponStatus Status { get; private set; } = CouponStatus.Draft;

    /// <summary>剩余可领取数（<see cref="TotalQuantity"/> 为 0 时返回 int.MaxValue）。</summary>
    public int RemainingQuantity =>
        TotalQuantity <= 0 ? int.MaxValue : Math.Max(0, TotalQuantity - ClaimedQuantity);

    /// <summary>当前是否在有效期内（服务器时间）。</summary>
    public bool IsWithinValidPeriod(DateTime nowUtc) =>
        ValidFrom <= nowUtc && nowUtc <= ValidUntil;

    protected Coupon() { }

    /// <summary>工厂方法：草稿态优惠券。</summary>
    public static Result<Coupon> Draft(
        string name, string code, Discount discount,
        int totalQuantity, int perUserLimit,
        DateTime validFrom, DateTime validUntil)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Error.Validation("coupon.empty_name", "优惠券名称不能为空。");
        if (string.IsNullOrWhiteSpace(code))
            return Error.Validation("coupon.empty_code", "优惠码不能为空。");
        if (totalQuantity < 0)
            return Error.Validation("coupon.invalid_total", "发行总量不能为负。");
        if (perUserLimit < 0)
            return Error.Validation("coupon.invalid_per_user", "每人限领不能为负。");
        if (validUntil <= validFrom)
            return Error.Validation("coupon.invalid_period", "失效时间必须晚于生效时间。");

        return new Coupon
        {
            Id = CouponId.New(),
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            Discount = discount,
            TotalQuantity = totalQuantity,
            PerUserLimit = perUserLimit,
            ValidFrom = validFrom,
            ValidUntil = validUntil,
            Status = CouponStatus.Draft,
        };
    }

    /// <summary>激活优惠券。仅 Draft/Paused 可激活。</summary>
    public Result Activate()
    {
        if (!Status.CanBeActivated())
            return Error.Conflict("coupon.cannot_activate", $"当前状态 {Status.Name} 不允许激活。");

        Status = CouponStatus.Active;
        UpdatedOn = DateTime.UtcNow;
        RaiseDomainEvent(new CouponActivatedEvent(Id.Value, Code));
        return Result.Success();
    }

    /// <summary>暂停发放。</summary>
    public Result Pause()
    {
        if (Status != CouponStatus.Active)
            return Error.Conflict("coupon.cannot_pause", $"仅运行中的优惠券可暂停，当前 {Status.Name}。");

        Status = CouponStatus.Paused;
        UpdatedOn = DateTime.UtcNow;
        RaiseDomainEvent(new CouponStatusChangedEvent(Id.Value, Code, Status.Name));
        return Result.Success();
    }

    /// <summary>用户领取：增加领取数，自动耗尽时切换为 Depleted。</summary>
    public Result RecordClaim(int quantity = 1)
    {
        if (Status != CouponStatus.Active)
            return Error.Conflict("coupon.not_active", $"优惠券当前不可领取：{Status.Name}。");
        if (quantity <= 0)
            return Error.Validation("coupon.invalid_quantity", "领取数量必须为正。");
        if (ClaimedQuantity + quantity > TotalQuantity && TotalQuantity > 0)
            return Error.Conflict("coupon.out_of_stock", $"优惠券已被领完：已领 {ClaimedQuantity}，库存 {TotalQuantity}。");

        ClaimedQuantity += quantity;
        UpdatedOn = DateTime.UtcNow;

        RaiseDomainEvent(new CouponClaimedEvent(Id.Value, Code, quantity, ClaimedQuantity));

        if (TotalQuantity > 0 && ClaimedQuantity >= TotalQuantity)
        {
            Status = CouponStatus.Depleted;
            RaiseDomainEvent(new CouponStatusChangedEvent(Id.Value, Code, Status.Name));
        }

        return Result.Success();
    }

    /// <summary>核销：成功使用后调用。</summary>
    public Result RecordUsage(int quantity = 1)
    {
        if (Status != CouponStatus.Active)
            return Error.Conflict("coupon.not_active", $"优惠券当前不可用：{Status.Name}。");
        if (quantity <= 0)
            return Error.Validation("coupon.invalid_quantity", "核销数量必须为正。");
        if (UsedQuantity + quantity > ClaimedQuantity)
            return Error.Conflict("coupon.over_usage", "核销数超过已领取数。");

        UsedQuantity += quantity;
        UpdatedOn = DateTime.UtcNow;
        RaiseDomainEvent(new CouponUsedEvent(Id.Value, Code, quantity, UsedQuantity));
        return Result.Success();
    }

    /// <summary>系统调度：标记过期。供后台 job 调用。</summary>
    public void MarkExpired()
    {
        if (Status == CouponStatus.Active || Status == CouponStatus.Paused)
        {
            Status = CouponStatus.Expired;
            UpdatedOn = DateTime.UtcNow;
            RaiseDomainEvent(new CouponStatusChangedEvent(Id.Value, Code, Status.Name));
        }
    }
}
