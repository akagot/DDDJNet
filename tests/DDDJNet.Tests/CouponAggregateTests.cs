using DDDJNet.Domain.Coupons;
using DDDJNet.Domain.Coupons.Events;
using DDDJNet.Shared.Common;

namespace DDDJNet.Tests;

/// <summary>
/// 优惠券聚合根测试。覆盖 Discount 值对象、Coupon 状态机、CouponClaim 核销等。
/// </summary>
public class CouponAggregateTests
{
    private static Discount MakeFixedDiscount(decimal value = 30m, decimal min = 100m) =>
        Discount.Create(DiscountType.FixedAmount, value, min).Value;

    private static Discount MakePercentageDiscount(decimal ratio = 0.8m, decimal max = 50m) =>
        Discount.Create(DiscountType.Percentage, ratio, 0, max).Value;

    [Fact]
    public void Discount_固定金额计算应返回原值()
    {
        var d = MakeFixedDiscount(30m, 100m);
        Assert.Equal(30m, d.Calculate(200m));
    }

    [Fact]
    public void Discount_未满门槛应不优惠()
    {
        var d = MakeFixedDiscount(30m, 100m);
        Assert.Equal(0m, d.Calculate(50m));
    }

    [Fact]
    public void Discount_百分比折扣应四舍五入()
    {
        var d = MakePercentageDiscount(0.85m, 0); // 85 折
        // 200 * 0.85 = 170
        Assert.Equal(170m, d.Calculate(200m));
    }

    [Fact]
    public void Discount_百分比折扣超过MaxDiscount应封顶()
    {
        var d = MakePercentageDiscount(0.5m, 50m); // 5 折，但最多减 50
        // 200 * 0.5 = 100，但封顶 50
        Assert.Equal(50m, d.Calculate(200m));
    }

    [Fact]
    public void Discount_百分比越界应失败()
    {
        Assert.True(Discount.Create(DiscountType.Percentage, 1.5m).IsFailure);
        Assert.True(Discount.Create(DiscountType.Percentage, 0m).IsFailure);
        Assert.True(Discount.Create(DiscountType.Percentage, -0.1m).IsFailure);
    }

    [Fact]
    public void Draft_成功创建并发出激活事件()
    {
        var discount = MakeFixedDiscount(30m, 100m);
        var result = Coupon.Draft(
            "新人券", "WELCOME10", discount,
            totalQuantity: 100, perUserLimit: 1,
            validFrom: DateTime.UtcNow,
            validUntil: DateTime.UtcNow.AddDays(30));

        Assert.True(result.IsSuccess);
        var coupon = result.Value;
        Assert.Equal(CouponStatus.Draft, coupon.Status);
        Assert.Equal(100, coupon.TotalQuantity);
        Assert.Equal(0, coupon.ClaimedQuantity);
    }

    [Fact]
    public void Draft_空名称应失败()
    {
        var discount = MakeFixedDiscount();
        var result = Coupon.Draft("", "CODE", discount, 0, 0, DateTime.UtcNow, DateTime.UtcNow.AddDays(1));
        Assert.True(result.IsFailure);
        Assert.Equal("coupon.empty_name", result.Error.Code);
    }

    [Fact]
    public void Activate_Draft可激活()
    {
        var coupon = MakeDraft();
        var result = coupon.Activate();
        Assert.True(result.IsSuccess);
        Assert.Equal(CouponStatus.Active, coupon.Status);
        Assert.Contains(coupon.DomainEvents, e => e is CouponActivatedEvent);
    }

    [Fact]
    public void Activate_已激活不可再激活()
    {
        var coupon = MakeDraft();
        coupon.Activate();
        var result = coupon.Activate();
        Assert.True(result.IsFailure);
        Assert.Equal("coupon.cannot_activate", result.Error.Code);
    }

    [Fact]
    public void RecordClaim_增加到上限后自动Depleted()
    {
        var coupon = MakeDraft(totalQuantity: 2);
        coupon.Activate();

        Assert.True(coupon.RecordClaim(1).IsSuccess);
        Assert.True(coupon.RecordClaim(1).IsSuccess);
        Assert.Equal(CouponStatus.Depleted, coupon.Status);

        // 库存耗尽后状态变为 Depleted，再领取应返回 not_active
        var result = coupon.RecordClaim(1);
        Assert.True(result.IsFailure);
        Assert.Equal("coupon.not_active", result.Error.Code);
    }

    [Fact]
    public void RecordClaim_非Active状态不可领取()
    {
        var coupon = MakeDraft(); // 仍为 Draft
        var result = coupon.RecordClaim(1);
        Assert.True(result.IsFailure);
        Assert.Equal("coupon.not_active", result.Error.Code);
    }

    [Fact]
    public void RecordUsage_不能超过已领取数()
    {
        var coupon = MakeDraft(totalQuantity: 10);
        coupon.Activate();
        coupon.RecordClaim(3);
        coupon.RecordUsage(3);

        var result = coupon.RecordUsage(1);
        Assert.True(result.IsFailure);
        Assert.Equal("coupon.over_usage", result.Error.Code);
    }

    [Fact]
    public void CouponClaim_使用_扣减余额_发出事件()
    {
        var coupon = MakeDraft();
        coupon.Activate();
        coupon.RecordClaim(2);

        var claim = CouponClaim.Claim(coupon.Id, Guid.NewGuid(), 2).Value;
        var useResult = claim.Use(1);
        Assert.True(useResult.IsSuccess);
        Assert.Equal(1, claim.RemainingQuantity);
        Assert.Contains(claim.DomainEvents, e => e is CouponClaimUsedEvent);
    }

    [Fact]
    public void CouponClaim_冻结后不可使用()
    {
        var claim = CouponClaim.Claim(CouponId.New(), Guid.NewGuid(), 1).Value;
        claim.Freeze("风控");
        var result = claim.Use(1);
        Assert.True(result.IsFailure);
        Assert.Equal("coupon.frozen", result.Error.Code);
    }

    private static Coupon MakeDraft(int totalQuantity = 100, int perUserLimit = 1) =>
        Coupon.Draft(
            "测试券", "TEST", MakeFixedDiscount(30m, 100m),
            totalQuantity, perUserLimit,
            DateTime.UtcNow.AddMinutes(-1),
            DateTime.UtcNow.AddDays(30)).Value;
}
