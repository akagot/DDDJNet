using DDDJNet.Domain.Coupons;
using DDDJNet.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;

namespace DDDJNet.Infrastructure.Persistence.Repositories;

/// <summary>优惠券定义仓储实现。</summary>
internal sealed class CouponRepository(ApplicationDbContext context)
    : Repository<Coupon, CouponId>(context), ICouponRepository
{
    public Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(x => x.Code == code.Trim().ToUpperInvariant(), cancellationToken);

    public async Task<IReadOnlyList<Coupon>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await DbSet
            .Where(x => x.Status == CouponStatus.Active && x.ValidFrom <= now && x.ValidUntil >= now)
            .OrderBy(x => x.ValidUntil)
            .ToListAsync(cancellationToken);
    }
}

/// <summary>用户优惠券领取记录仓储实现。</summary>
internal sealed class CouponClaimRepository(ApplicationDbContext context)
    : Repository<CouponClaim, CouponClaimId>(context), ICouponClaimRepository
{
    public Task<CouponClaim?> GetAsync(CouponId couponId, Guid customerId, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(x => x.CouponId == couponId && x.CustomerId == customerId, cancellationToken);

    public async Task<IReadOnlyList<CouponClaim>> ListUsableByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(x => x.CustomerId == customerId && !x.IsFrozen && x.UsedQuantity < x.TotalQuantity)
            .OrderByDescending(x => x.ClaimedOn)
            .ToListAsync(cancellationToken);
    }
}
