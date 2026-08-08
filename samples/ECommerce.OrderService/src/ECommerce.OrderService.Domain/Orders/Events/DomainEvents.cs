using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Sample.OrderService.Domain.Orders.Events;

/// <summary>订单下立的领域事件(进程内,MediatR 派发)。</summary>
public sealed record OrderPlacedDomainEvent(
    OrderId OrderId,
    string CustomerId,
    Money TotalAmount,
    DateTime OccurredOn) : DomainEvent;

/// <summary>订单取消的领域事件。</summary>
public sealed record OrderCancelledDomainEvent(
    OrderId OrderId,
    string PreviousStatus,
    string Reason) : DomainEvent;
