using CleanArch.Ddd.Domain.SeedWork;
using MediatR;

namespace CleanArch.Ddd.Application.Common.Events;

/// <summary>
/// 领域事件包装通知。将领域层的 IDomainEvent 适配到 MediatR INotification，
/// 这样领域事件处理器统一订阅 DomainEventNotification&lt;TEvent&gt;，
/// 同时保持领域层对 MediatR 零依赖。
/// </summary>
/// <typeparam name="TDomainEvent">具体领域事件类型。</typeparam>
public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification
    where TDomainEvent : IDomainEvent;
