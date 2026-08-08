using DDDJNet.Api.Common;
using DDDJNet.Application.Coupons;
using DDDJNet.Domain.Coupons;
using DDDJNet.Shared.Common;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace DDDJNet.Api.Endpoints;

/// <summary>优惠券端点。</summary>
public static class CouponEndpoints
{
    public static IEndpointRouteBuilder MapCouponEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/coupons")
            .WithTags("Coupons")
            .WithOpenApi();

        // 草稿优惠券（运营创建）
        group.MapPost("/", async (ISender sender, [FromBody] DraftCouponRequest req, CancellationToken ct) =>
        {
            var result = await sender.Send(new DraftCouponCommand(
                req.Name, req.Code, req.DiscountType, req.DiscountValue,
                req.MinOrderAmount, req.MaxDiscountAmount, req.TotalQuantity, req.PerUserLimit,
                req.ValidFrom, req.ValidUntil), ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/coupons/{result.Value.Id}", result.Value)
                : OrderEndpoints.MapError(result.Error);
        })
        .WithName("DraftCoupon")
        .Produces<CouponDto>(201)
        .Produces<ErrorResponse>(400);

        // 激活
        group.MapPost("/{id:guid}/activate", async (ISender sender, Guid id, CancellationToken ct) =>
        {
            var result = await sender.Send(new ActivateCouponCommand(id), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : OrderEndpoints.MapError(result.Error);
        })
        .WithName("ActivateCoupon")
        .Produces<CouponDto>(200)
        .Produces<ErrorResponse>(409);

        // 领取
        group.MapPost("/claim", async (ISender sender, [FromBody] ClaimCouponRequest req, CancellationToken ct) =>
        {
            var result = await sender.Send(new ClaimCouponCommand(req.Code, req.CustomerId, req.Quantity), ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/coupons/claims/{result.Value.Id}", result.Value)
                : OrderEndpoints.MapError(result.Error);
        })
        .WithName("ClaimCoupon")
        .Produces<CouponClaimDto>(201)
        .Produces<ErrorResponse>(404);

        return app;
    }

    public sealed record DraftCouponRequest(
        string Name, string Code,
        DiscountType DiscountType, decimal DiscountValue,
        decimal MinOrderAmount = 0, decimal MaxDiscountAmount = 0,
        int TotalQuantity = 0, int PerUserLimit = 1,
        DateTime? ValidFrom = null, DateTime? ValidUntil = null);

    public sealed record ClaimCouponRequest(string Code, Guid CustomerId, int Quantity = 1);
}
