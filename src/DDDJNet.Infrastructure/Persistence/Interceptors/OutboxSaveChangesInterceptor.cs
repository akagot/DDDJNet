using System.Text.Json;
using DDDJNet.Domain.Outbox;
using DDDJNet.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace DDDJNet.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Outbox 保存拦截器：在 <c>SaveChanges</c> 提交前扫描所有"既是领域事件、又是集成事件"的实体，
/// 把它们转成 <see cref="OutboxMessage"/> 一并写入数据库。保证"业务变更"与"事件入箱"的原子性。
/// <para>
/// <b>工作机制</b>（2026 重构版）：
/// <list type="number">
/// <item>聚合根调用 <c>RaiseDomainEvent(...)</c> 把 <see cref="IIntegrationEvent"/>（同时实现 <see cref="IDomainEvent"/>）
/// 加进 <c>DomainEvents</c> 集合。</item>
/// <item>本拦截器遍历 <c>ChangeTracker</c> 中所有 <see cref="IAggregateRoot"/> 实体，
/// 用 <c>OfType&lt;IIntegrationEvent&gt;()</c> 过滤出需要"跨服务"广播的事件。</item>
/// <item>把每个事件序列化为 JSON 写入 <c>outbox_messages</c> 表，<b>与业务变更同一事务</b>。</item>
/// <item>后台 <see cref="DDDJNet.Infrastructure.Outbox.OutboxProcessor"/> 从 outbox 表中拉取消息发布到外部 broker。</item>
/// </list>
/// </para>
/// <para>
/// 这种"一个集合、双向分发"的模式相比单独维护 <c>IHasIntegrationEvents.IntegrationEvents</c>，
/// 优势是：① 调用方零差异（都用 <c>RaiseDomainEvent</c>）；② 拦截器逻辑简化；③ 易于 AOT/源生成器扫描。
/// </para>
/// </summary>
public sealed class OutboxSaveChangesInterceptor(
    ILogger<OutboxSaveChangesInterceptor> logger) : SaveChangesInterceptor
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
    };

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ConvertDomainEventsToOutboxMessages(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ConvertDomainEventsToOutboxMessages(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    private void ConvertDomainEventsToOutboxMessages(DbContext? context)
    {
        if (context is null) return;

        // 1. 收集所有聚合根中标记为"集成事件"的领域事件（可与进程内 DomainEvent 并存）。
        //    IIntegrationEvent : IDomainEvent —— 用 OfType<IIntegrationEvent>() 同时覆盖"继承 IntegrationEvent"
        //    与"实现 IIntegrationEvent 接口但不继承 IntegrationEvent"两种写法（向后兼容）。
        var outboxEvents = context.ChangeTracker.Entries<IAggregateRoot>()
            .SelectMany(e => e.Entity.DomainEvents)
            .OfType<IIntegrationEvent>()
            .ToList();

        if (outboxEvents.Count == 0) return;

        // 2. 转成 OutboxMessage 实体，加入 DbContext 一起持久化。
        foreach (var @event in outboxEvents)
        {
            var payload = JsonSerializer.Serialize(@event, @event.GetType(), JsonOptions);
            var message = OutboxMessage.FromEvent(@event, payload);
            context.Set<OutboxMessage>().Add(message);

            logger.LogDebug("📥 Outbox 入箱：{EventType} ({EventId})", @event.EventType, @event.EventId);
        }
    }
}
