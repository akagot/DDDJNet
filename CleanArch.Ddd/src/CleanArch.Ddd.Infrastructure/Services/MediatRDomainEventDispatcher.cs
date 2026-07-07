using CleanArch.Ddd.Application.Common.Events;
using CleanArch.Ddd.Domain.Abstractions;
using CleanArch.Ddd.Domain.SeedWork;
using MediatR;

namespace CleanArch.Ddd.Infrastructure.Services;

/// <summary>
/// 领域事件派发器：将领域层的 IDomainEvent 包装为 DomainEventNotification&lt;T&gt;，
/// 通过 MediatR IPublisher 派发到对应处理器。
/// </summary>
internal sealed class MediatRDomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IPublisher _publisher;
    private readonly ILogger<MediatRDomainEventDispatcher> _logger;

    public MediatRDomainEventDispatcher(IPublisher publisher, ILogger<MediatRDomainEventDispatcher> logger)
    {
        _publisher = publisher;
        _logger = logger;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in events)
        {
            try
            {
                // 通过反射构造 DomainEventNotification<TEvent>，因为事件类型运行时才确定
                var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
                var notification = Activator.CreateInstance(notificationType, domainEvent)
                    ?? throw new InvalidOperationException($"无法创建通知 {notificationType.Name}");

                // INotificationHandler<DomainEventNotification<TEvent>> 由 MediatR 解析
                await _publisher.Publish((INotification)notification, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // 单个事件失败不影响其它事件派发
                _logger.LogError(ex, "派发领域事件 {EventType} 失败", domainEvent.GetType().Name);
            }
        }
    }
}
