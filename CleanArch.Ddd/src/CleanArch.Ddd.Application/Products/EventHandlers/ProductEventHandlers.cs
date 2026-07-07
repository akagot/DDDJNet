using CleanArch.Ddd.Application.Common.Events;
using CleanArch.Ddd.Domain.Products.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CleanArch.Ddd.Application.Products.EventHandlers;

/// <summary>
/// 领域事件处理器示例：商品创建后输出审计日志。
/// 此处可扩展为：发邮件通知、推送消息、同步搜索引擎等。
/// 注意：事件处理应保持幂等，避免阻塞主流程。
///
/// 处理器订阅 DomainEventNotification&lt;TEvent&gt; 而非 TEvent 本身，
/// 这样领域层不需要依赖 MediatR 即可派发事件。
/// </summary>
internal sealed class ProductCreatedEventHandler : INotificationHandler<DomainEventNotification<ProductCreatedEvent>>
{
    private readonly ILogger<ProductCreatedEventHandler> _logger;

    public ProductCreatedEventHandler(ILogger<ProductCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(DomainEventNotification<ProductCreatedEvent> notification, CancellationToken cancellationToken)
    {
        var e = notification.DomainEvent;
        _logger.LogInformation(
            "领域事件 [ProductCreated]：Id={Id}, Name={Name}, Sku={Sku}, 价格={Amount} {Currency}",
            e.ProductId, e.Name, e.Sku, e.PriceAmount, e.PriceCurrency);
        return Task.CompletedTask;
    }
}

internal sealed class ProductPriceChangedEventHandler : INotificationHandler<DomainEventNotification<ProductPriceChangedEvent>>
{
    private readonly ILogger<ProductPriceChangedEventHandler> _logger;

    public ProductPriceChangedEventHandler(ILogger<ProductPriceChangedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(DomainEventNotification<ProductPriceChangedEvent> notification, CancellationToken cancellationToken)
    {
        var e = notification.DomainEvent;
        _logger.LogInformation(
            "领域事件 [ProductPriceChanged]：Id={Id}, {Old} -> {New} {Currency}",
            e.ProductId, e.OldAmount, e.NewAmount, e.Currency);
        return Task.CompletedTask;
    }
}

internal sealed class ProductPublishedEventHandler : INotificationHandler<DomainEventNotification<ProductPublishedEvent>>
{
    private readonly ILogger<ProductPublishedEventHandler> _logger;

    public ProductPublishedEventHandler(ILogger<ProductPublishedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(DomainEventNotification<ProductPublishedEvent> notification, CancellationToken cancellationToken)
    {
        var e = notification.DomainEvent;
        _logger.LogInformation("领域事件 [ProductPublished]：Id={Id}, Name={Name}", e.ProductId, e.Name);
        return Task.CompletedTask;
    }
}

internal sealed class ProductDiscontinuedEventHandler : INotificationHandler<DomainEventNotification<ProductDiscontinuedEvent>>
{
    private readonly ILogger<ProductDiscontinuedEventHandler> _logger;

    public ProductDiscontinuedEventHandler(ILogger<ProductDiscontinuedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(DomainEventNotification<ProductDiscontinuedEvent> notification, CancellationToken cancellationToken)
    {
        var e = notification.DomainEvent;
        _logger.LogWarning("领域事件 [ProductDiscontinued]：Id={Id}, 原因={Reason}", e.ProductId, e.Reason);
        return Task.CompletedTask;
    }
}
