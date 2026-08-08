using DDDJNet.Domain.Coupons;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using MediatR;

namespace DDDJNet.Application.Coupons;

/// <summary>优惠券 DTO。</summary>
public sealed record CouponDto(
    Guid Id, string Name, string Code, string Status,
    int TotalQuantity, int ClaimedQuantity, int UsedQuantity, int RemainingQuantity,
    DiscountType DiscountType, decimal DiscountValue,
    decimal MinOrderAmount, decimal MaxDiscountAmount,
    DateTime ValidFrom, DateTime ValidUntil)
{
    public static CouponDto From(Coupon coupon) => new(
        coupon.Id.Value, coupon.Name, coupon.Code, coupon.Status.Name,
        coupon.TotalQuantity, coupon.ClaimedQuantity, coupon.UsedQuantity, coupon.RemainingQuantity,
        coupon.Discount.Type, coupon.Discount.Value,
        coupon.Discount.MinOrderAmount, coupon.Discount.MaxDiscountAmount,
        coupon.ValidFrom, coupon.ValidUntil);
}

/// <summary>创建优惠券草稿。</summary>
public sealed record DraftCouponCommand(
    string Name, string Code,
    DiscountType DiscountType, decimal DiscountValue,
    decimal MinOrderAmount = 0, decimal MaxDiscountAmount = 0,
    int TotalQuantity = 0, int PerUserLimit = 1,
    DateTime? ValidFrom = null, DateTime? ValidUntil = null)
    : IRequest<Result<CouponDto>>;

public sealed class DraftCouponHandler(ICouponRepository repository)
    : IRequestHandler<DraftCouponCommand, Result<CouponDto>>
{
    public async Task<Result<CouponDto>> Handle(DraftCouponCommand request, CancellationToken cancellationToken)
    {
        var discount = Discount.Create(request.DiscountType, request.DiscountValue, request.MinOrderAmount, request.MaxDiscountAmount);
        if (discount.IsFailure) return discount.Error;

        var from = request.ValidFrom ?? DateTime.UtcNow;
        var until = request.ValidUntil ?? DateTime.UtcNow.AddMonths(1);

        var coupon = Coupon.Draft(request.Name, request.Code, discount.Value, request.TotalQuantity, request.PerUserLimit, from, until);
        if (coupon.IsFailure) return coupon.Error;

        await repository.AddAsync(coupon.Value, cancellationToken);
        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);
        return CouponDto.From(coupon.Value);
    }
}

/// <summary>激活优惠券。</summary>
public sealed record ActivateCouponCommand(Guid CouponId) : IRequest<Result<CouponDto>>;

public sealed class ActivateCouponHandler(ICouponRepository repository)
    : IRequestHandler<ActivateCouponCommand, Result<CouponDto>>
{
    public async Task<Result<CouponDto>> Handle(ActivateCouponCommand request, CancellationToken cancellationToken)
    {
        var coupon = await repository.GetByIdAsync(CouponId.From(request.CouponId), cancellationToken);
        if (coupon is null) return Error.NotFound("coupon.not_found", $"优惠券 {request.CouponId} 不存在。");

        var activate = coupon.Activate();
        if (activate.IsFailure) return activate.Error;

        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);
        return CouponDto.From(coupon);
    }
}

/// <summary>用户领取。</summary>
public sealed record ClaimCouponCommand(string Code, Guid CustomerId, int Quantity = 1)
    : IRequest<Result<CouponClaimDto>>;

public sealed class ClaimCouponHandler(ICouponRepository couponRepo, ICouponClaimRepository claimRepo)
    : IRequestHandler<ClaimCouponCommand, Result<CouponClaimDto>>
{
    public async Task<Result<CouponClaimDto>> Handle(ClaimCouponCommand request, CancellationToken cancellationToken)
    {
        var coupon = await couponRepo.GetByCodeAsync(request.Code, cancellationToken);
        if (coupon is null) return Error.NotFound("coupon.not_found", $"优惠码 {request.Code} 不存在。");

        var record = coupon.RecordClaim(request.Quantity);
        if (record.IsFailure) return record.Error;

        var existing = await claimRepo.GetAsync(coupon.Id, request.CustomerId, cancellationToken);
        if (existing is null)
        {
            var claim = CouponClaim.Claim(coupon.Id, request.CustomerId, request.Quantity);
            if (claim.IsFailure) return claim.Error;
            await claimRepo.AddAsync(claim.Value, cancellationToken);
            await couponRepo.UnitOfWork.SaveChangesAsync(cancellationToken);
            return CouponClaimDto.From(claim.Value);
        }
        else
        {
            // 已存在记录：增加总份数（业务上限由 Coupon.PerUserLimit 决定，可在外面校验）
            existing.IncreaseTotal(request.Quantity);
            await couponRepo.UnitOfWork.SaveChangesAsync(cancellationToken);
            return CouponClaimDto.From(existing);
        }
    }
}

/// <summary>用户券 DTO。</summary>
public sealed record CouponClaimDto(
    Guid Id, Guid CouponId, Guid CustomerId,
    int TotalQuantity, int UsedQuantity, int RemainingQuantity,
    bool IsFrozen, DateTime ClaimedOn)
{
    public static CouponClaimDto From(CouponClaim claim) => new(
        claim.Id.Value, claim.CouponId.Value, claim.CustomerId,
        claim.TotalQuantity, claim.UsedQuantity, claim.RemainingQuantity,
        claim.IsFrozen, claim.ClaimedOn);
}
