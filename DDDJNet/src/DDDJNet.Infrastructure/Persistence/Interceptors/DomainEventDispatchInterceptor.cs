using DDDJNet.Domain.SeedWork;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DDDJNet.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 领域事件分发拦截器。在 <c>SaveChangesAsync</c> 时介入：
/// <list type="number">
/// <item>保存前：收集所有被追踪聚合根的领域事件并通过 MediatR 发布。</item>
/// <item>发布后清空聚合根的事件收集箱，避免重复发布。</item>
/// </list>
/// <para>
/// 这样业务代码只管 <c>RaiseDomainEvent</c>，"何时发布、怎么发布"完全由基础设施接管——领域层零感知。
/// </para>
/// </summary>
public sealed class DomainEventDispatchInterceptor : SaveChangesInterceptor
{
    private readonly IPublisher _publisher;

    public DomainEventDispatchInterceptor(IPublisher publisher) => _publisher = publisher;

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        await DispatchDomainEventsAsync(eventData.Context, cancellationToken);
        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private async Task DispatchDomainEventsAsync(DbContext? context, CancellationToken cancellationToken)
    {
        if (context is null) return;

        // 统一收集所有携带领域事件的聚合根（通过 IAggregateRoot 非泛型接口）。
        var aggregates = context.ChangeTracker.Entries<IAggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = aggregates.SelectMany(a => a.DomainEvents).ToList();
        foreach (var domainEvent in domainEvents)
            await _publisher.Publish(domainEvent, cancellationToken);

        foreach (var aggregate in aggregates)
            aggregate.ClearDomainEvents();
    }
}
