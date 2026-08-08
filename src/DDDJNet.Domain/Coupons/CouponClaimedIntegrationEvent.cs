using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Coupons;

/// <summary>优惠券被领取的集成事件(用于跨服务通知 Marketing / Notification 等)。</summary>
public sealed record CouponClaimedIntegrationEvent(
    Guid EventId,
    DateTime OccurredOn,
    string CouponCode,
    string CustomerId,
    int Quantity,
    decimal DiscountAmount,
    string Currency) : IntegrationEvent;
