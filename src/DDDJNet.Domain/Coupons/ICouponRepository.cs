using DDDJNet.Domain.Coupons;
using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Coupons;

/// <summary>优惠券定义仓储接口。</summary>
public interface ICouponRepository : IRepository<Coupon, CouponId>
{
    /// <summary>按优惠码查找（用户输入的串）。</summary>
    Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>查询当前可领取的活动券。</summary>
    Task<IReadOnlyList<Coupon>> GetActiveAsync(CancellationToken cancellationToken = default);
}

/// <summary>用户优惠券领取记录仓储接口。</summary>
public interface ICouponClaimRepository : IRepository<CouponClaim, CouponClaimId>
{
    /// <summary>按用户 + 券定义查记录。</summary>
    Task<CouponClaim?> GetAsync(CouponId couponId, Guid customerId, CancellationToken cancellationToken = default);

    /// <summary>列出某用户当前所有可用的券。</summary>
    Task<IReadOnlyList<CouponClaim>> ListUsableByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
}
