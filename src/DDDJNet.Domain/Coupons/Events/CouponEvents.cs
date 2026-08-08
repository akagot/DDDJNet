using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Coupons.Events;

/// <summary>领域事件：优惠券已激活。</summary>
public sealed record CouponActivatedEvent(Guid CouponId, string Code) : DomainEvent;

/// <summary>领域事件：优惠券状态变更（暂停/过期/耗尽）。</summary>
public sealed record CouponStatusChangedEvent(Guid CouponId, string Code, string NewStatus) : DomainEvent;

/// <summary>领域事件：用户领取了优惠券。</summary>
public sealed record CouponClaimedEvent(Guid CouponId, string Code, int Quantity, int ClaimedTotal) : DomainEvent;

/// <summary>领域事件：优惠券被使用（核销）。</summary>
public sealed record CouponUsedEvent(Guid CouponId, string Code, int Quantity, int UsedTotal) : DomainEvent;

/// <summary>领域事件：用户的某张券被使用。</summary>
public sealed record CouponClaimUsedEvent(Guid ClaimId, Guid CouponId, Guid CustomerId, int Quantity, int Remaining) : DomainEvent;

/// <summary>领域事件：用户的某张券被风控冻结。</summary>
public sealed record CouponClaimFrozenEvent(Guid ClaimId, Guid CouponId, Guid CustomerId, string? Reason) : DomainEvent;
