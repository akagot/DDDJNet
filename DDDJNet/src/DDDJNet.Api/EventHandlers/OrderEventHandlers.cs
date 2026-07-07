using DDDJNet.Domain.Ordering.Orders.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DDDJNet.Api.EventHandlers;

/// <summary>
/// 订单下单事件处理器。订阅 <see cref="OrderPlacedEvent"/>，做"下单后"的副作用——
/// 比如发欢迎邮件、推送通知、写统计。这些逻辑与订单聚合完全解耦，互不影响。
/// <para>
/// 它在 Application/Api 层而非 Domain 层，因为"发邮件"这类副作用不属于领域知识。
/// </para>
/// </summary>
public sealed class OrderPlacedEventHandler : INotificationHandler<OrderPlacedEvent>
{
    private readonly ILogger<OrderPlacedEventHandler> _logger;

    public OrderPlacedEventHandler(ILogger<OrderPlacedEventHandler> logger) => _logger = logger;

    public Task Handle(OrderPlacedEvent notification, CancellationToken cancellationToken)
    {
        // 演示用：真实场景里这里会调用邮件服务 / 消息队列 / 通知中心。
        _logger.LogInformation(
            "🎉 订单已下单！订单号：{OrderId}，客户：{CustomerId}，金额：{TotalAmount}",
            notification.OrderId, notification.CustomerId, notification.TotalAmount);

        return Task.CompletedTask;
    }
}

/// <summary>订单状态变更事件处理器——演示订阅状态变更。</summary>
public sealed class OrderStatusChangedEventHandler : INotificationHandler<OrderStatusChangedEvent>
{
    private readonly ILogger<OrderStatusChangedEventHandler> _logger;

    public OrderStatusChangedEventHandler(ILogger<OrderStatusChangedEventHandler> logger) => _logger = logger;

    public Task Handle(OrderStatusChangedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "📦 订单 {OrderId} 状态变更：{FromStatus} → {ToStatus}",
            notification.OrderId, notification.FromStatus, notification.ToStatus);
        return Task.CompletedTask;
    }
}
