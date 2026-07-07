using CleanArch.Ddd.Domain.SeedWork;

namespace CleanArch.Ddd.Domain.Products.Events;

/// <summary>
/// 领域事件：产品创建。
/// </summary>
public sealed record ProductCreatedEvent(
    Guid ProductId,
    string Name,
    string Sku,
    decimal PriceAmount,
    string PriceCurrency,
    DateTimeOffset OccurredOn) : IDomainEvent;

/// <summary>
/// 领域事件：产品价格变更。
/// </summary>
public sealed record ProductPriceChangedEvent(
    Guid ProductId,
    decimal OldAmount,
    decimal NewAmount,
    string Currency,
    DateTimeOffset OccurredOn) : IDomainEvent;

/// <summary>
/// 领域事件：产品上架。
/// </summary>
public sealed record ProductPublishedEvent(
    Guid ProductId,
    string Name,
    DateTimeOffset OccurredOn) : IDomainEvent;

/// <summary>
/// 领域事件：产品下架。
/// </summary>
public sealed record ProductDiscontinuedEvent(
    Guid ProductId,
    string Reason,
    DateTimeOffset OccurredOn) : IDomainEvent;
