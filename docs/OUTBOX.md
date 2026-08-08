<div align="center">

# 📬 DDDJNet Outbox 模式完全指南

### 把"分布式数据双写"问题一次性终结

</div>

---

> **一句话定位**：用一张本地表 + 后台进程，让"业务成功 ⇔ 事件入箱"原子化。

---

## 📑 目录

- [1. 为什么需要 Outbox（分布式双写）](#1-为什么需要-outbox分布式双写)
- [2. Outbox 核心原理](#2-outbox-核心原理)
- [3. DDDJNet 的 `OutboxMessage` 字段详解](#3-dddjnet-的-outboxmessage-字段详解)
- [4. 优先级、延迟投递、关联 ID](#4-优先级延迟投递关联-id)
- [5. Inbox Pattern（消费端幂等）](#5-inbox-pattern消费端幂等)
- [6. 死信队列（Outbox DLQ）](#6-死信队列outbox-dlq)
- [7. 与 MassTransit / Wolverine / CAP 的对比](#7-与-masstransit--wolverine--cap-的对比)
- [8. 实战代码示例](#8-实战代码示例)
- [9. 调试与运维技巧](#9-调试与运维技巧)
- [10. 反模式（千万别这么干）](#10-反模式千万别这么干)
- [11. 参考链接](#11-参考链接)

---

## 1. 为什么需要 Outbox（分布式双写）

### 1.1 经典崩溃场景

```csharp
// ❌ 反例:先存 DB,再发 MQ
db.Orders.Add(order);
await db.SaveChangesAsync();

await messageBus.PublishAsync(new OrderPlacedEvent(order.Id));  // 💥 这一步崩了!
```

**问题**：
- **DB 成功 + MQ 失败** → 下游系统看不到订单,数据不一致
- **DB 失败 + MQ 成功** → 通知了下游,但业务没做
- **进程崩溃** → 全乱

### 1.2 Outbox 怎么解决

```
┌─────────────────────────────────────────────────────────┐
│ BEGIN TRANSACTION                                        │
│                                                          │
│   INSERT INTO orders (...) VALUES (...)        -- 业务    │
│   INSERT INTO outbox_messages (...) VALUES (...) -- 消息 │
│                                                          │
│ COMMIT                                                   │
└─────────────────────────────────────────────────────────┘
                              │
                              ▼
┌────────────────── OutboxProcessor (后台) ────────────────┐
│  SELECT * FROM outbox_messages                           │
│  WHERE processed_on IS NULL                              │
│  ORDER BY priority DESC, scheduled_on ASC                │
│  FOR UPDATE SKIP LOCKED                                  │
│                                                          │
│  → 发到 MQ (RabbitMQ / Kafka / ...)                       │
│  → UPDATE outbox_messages SET processed_on = now()      │
└─────────────────────────────────────────────────────────┘
```

**核心思想**：**业务写和消息写在同一 DB 事务**——要死一起死，没有"半成功"。

---

## 2. Outbox 核心原理

### 2.1 三件事

| 步骤 | 谁做 | 怎么保证 |
|------|------|----------|
| **1) 写消息** | `OutboxSaveChangesInterceptor` | 与业务同事务 |
| **2) 投递消息** | `OutboxProcessor` (HostedService) | 轮询 + `FOR UPDATE SKIP LOCKED` |
| **3) 标记完成** | Processor 成功后 | `UPDATE processed_on = now()` |

### 2.2 关键 SQL

```sql
-- 多个实例并发轮询,SKIP LOCKED 保证不重复
SELECT * FROM outbox_messages
WHERE processed_on IS NULL
  AND (scheduled_on IS NULL OR scheduled_on <= now())
  AND retry_count < 5
ORDER BY priority DESC, occurred_on ASC
LIMIT 100
FOR UPDATE SKIP LOCKED;
```

> PostgreSQL / MySQL 8 / SQL Server 2019+ 都支持 `SKIP LOCKED`。

### 2.3 DDDJNet 现状

> 📁 `src/DDDJNet.Domain/Outbox/OutboxMessage.cs` 已经实现：
> - 优先级（Priority 0-9）
> - 延迟投递（ScheduledOn）
> - 关联 ID（CorrelationId / CausationId）
> - 多租户（TenantId）
>
> 📁 `src/DDDJNet.Infrastructure/Outbox/OutboxProcessor.cs` 已经实现：
> - `SELECT FOR UPDATE SKIP LOCKED`
> - 指数退避（Exponential Backoff）
> - 死信（`OutboxDeadLetter`）
> - OpenTelemetry Activity

---

## 3. DDDJNet 的 `OutboxMessage` 字段详解

```csharp
public sealed class OutboxMessage
{
    public Guid    Id           { get; private set; }  // 主键
    public string  EventType    { get; private set; }  // "OrderPlacedIntegrationEvent"
    public string  Payload      { get; private set; }  // JSON 序列化结果
    public DateTime OccurredOn  { get; private set; }  // 业务发生时间
    public DateTime CreatedOn   { get; private set; }  // 入箱时间
    public DateTime? ProcessedOn{ get; private set; }  // 投递成功时间
    public string?  Error       { get; private set; }  // 最后一次错误
    public int      RetryCount  { get; private set; }  // 已重试次数
    public DateTime? NextRetryOn{ get; private set; }  // 下次重试时间
    
    // ⭐ P0 增强:
    public int      Priority     { get; private set; } = 5; // 0-9,越大越优先
    public DateTime? ScheduledOn { get; private set; }       // 延迟投递
    public string?   CorrelationId{ get; private set; }      // 跨服务追踪
    public Guid?     CausationId { get; private set; }       // 上游事件
    public string?   TenantId    { get; private set; }       // 多租户
}
```

### 3.1 字段用途

| 字段 | 用途 |
|------|------|
| `EventType` | 消费端按类型多态分发 |
| `Payload` | 已序列化的 JSON,直接发布 |
| `RetryCount` / `NextRetryOn` | 失败重试 |
| `Priority` | 关键业务优先（如：VIP 订单 > 普通订单） |
| `ScheduledOn` | 延时消息（30 分钟后取消未支付订单） |
| `CorrelationId` | 跨服务追踪（OpenTelemetry Trace） |
| `CausationId` | 因果链（订单创建因 "支付超时取消" 触发） |
| `TenantId` | 多租户隔离 / 监控 |

---

## 4. 优先级、延迟投递、关联 ID

### 4.1 优先级

```csharp
// VIP 订单 - 优先级 9
OutboxMessage.FromEvent(
    new OrderPlacedIntegrationEvent(order.Id),
    payload,
    priority: 9);

// 后台批量同步 - 优先级 1
OutboxMessage.FromEvent(
    new CustomerSyncIntegrationEvent(customerId),
    payload,
    priority: 1);
```

`OutboxProcessor` 排序：
```sql
ORDER BY priority DESC, occurred_on ASC
```

### 4.2 延迟投递

```csharp
// 30 分钟后触发"未支付取消"事件
var scheduledEvent = new OrderCancelScheduledIntegrationEvent(order.Id);
OutboxMessage.FromEvent(
    scheduledEvent,
    payload,
    scheduledOn: DateTime.UtcNow.AddMinutes(30));
```

`OutboxProcessor` 过滤：
```sql
WHERE scheduled_on IS NULL OR scheduled_on <= now()
```

### 4.3 关联 ID（Trace 串联）

```csharp
public class OrderPlacedHandler(
    OutboxSaveChangesInterceptor interceptor) : IRequestHandler<PlaceOrderCommand>
{
    public async Task Handle(PlaceOrderCommand cmd, CancellationToken ct)
    {
        // 当前 Activity 自动提供 TraceId / SpanId
        var correlationId = Activity.Current?.TraceId.ToString();
        var causationId   = cmd.CauseEventId;  // 上游事件 ID

        var @event = new OrderPlacedIntegrationEvent(...);
        // interceptor 在 SaveChanges 时自动写入 OutboxMessage
    }
}
```

> 这样下游消费时,`CorrelationId` 就能在 Grafana Tempo / Jaeger 串起整条链路。

---

## 5. Inbox Pattern（消费端幂等）

> **Outbox 解决"业务→消息"的可靠性，Inbox 解决"消息→业务"的幂等性。**

### 5.1 为什么需要

MQ 的 at-least-once 投递 = **同一条消息可能被投递多次**：

```
订单服务  ──发──►  RabbitMQ  ──投──►  库存服务
                                       │
                            网络抖了一下,MQ 重投
                                       │
                                       ▼
                              INSERT inventory_log (重复!)
```

### 5.2 Inbox 怎么解决

```sql
-- 消费前先插入 (主键冲突 → 跳过)
INSERT INTO inbox_messages (message_id, message_type, consumer_type, received_on)
VALUES (@msgId, 'OrderPlaced', 'InventoryHandler', now())
ON CONFLICT (message_id, consumer_type) DO NOTHING;
-- ↑ 第二次投递:0 rows affected → 跳过

-- 业务处理...

UPDATE inbox_messages SET processed_on = now() WHERE message_id = @msgId;
```

### 5.3 DDDJNet InboxMessage

```csharp
public sealed class InboxMessage
{
    public Guid     MessageId    { get; set; }  // 主键(MQ 消息 ID)
    public string   MessageType  { get; set; }  // "OrderPlaced"
    public string   ConsumerType { get; set; }  // "InventoryHandler"
    public string   Payload      { get; set; }
    public DateTime ReceivedOn   { get; set; }
    public DateTime? ProcessedOn { get; set; }
    public string?  Error        { get; set; }
    public int      RetryCount   { get; set; }
}
```

### 5.4 实战 Handler

```csharp
public class OrderPlacedConsumer(
    AppDbContext db,
    IInventoryService inventory) : IConsumer<OrderPlacedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<OrderPlacedIntegrationEvent> ctx)
    {
        var msg = ctx.Message;
        
        // 1) Inbox 幂等检查
        var inbox = new InboxMessage
        {
            MessageId    = msg.EventId,
            MessageType  = msg.EventType,
            ConsumerType = nameof(OrderPlacedConsumer),
            Payload      = JsonSerializer.Serialize(msg),
            ReceivedOn   = DateTime.UtcNow
        };
        db.InboxMessages.Add(inbox);
        
        try
        {
            await db.SaveChangesAsync(ctx.CancellationToken);
            // ↑ 第二次投递:这里 PK 冲突,抛 DbUpdateException → 跳过
        }
        catch (DbUpdateException) { return; }  // 已消费过,跳过

        // 2) 业务处理
        await inventory.DecrementStockAsync(msg.OrderId, ctx.CancellationToken);

        // 3) 标记完成
        inbox.MarkProcessed();
        await db.SaveChangesAsync(ctx.CancellationToken);
    }
}
```

---

## 6. 死信队列（Outbox DLQ）

### 6.1 什么是死信

重试 N 次仍失败的消息，**不能无限重试**（会拖垮系统），需要隔离到死信表，人工介入。

### 6.2 DDDJNet 的 `OutboxDeadLetter`

```csharp
public sealed class OutboxDeadLetter
{
    public Guid     Id              { get; set; }  // 沿用 OutboxMessage.Id
    public string   EventType       { get; set; }
    public string   Payload         { get; set; }
    public DateTime OccurredOn      { get; set; }
    public DateTime CreatedOn       { get; set; }
    public DateTime DeadLetteredOn  { get; set; }  // 进入死信的时间
    public string   Error           { get; set; }  // 最后一次错误
    public int      RetryCount      { get; set; }
    public string?  CorrelationId   { get; set; }
    public string?  TenantId        { get; set; }
    public int      Priority        { get; set; }
}
```

### 6.3 进入死信的逻辑

```csharp
// OutboxProcessor 简化版
while (true)
{
    var batch = await FetchBatchAsync(100);
    foreach (var msg in batch)
    {
        try
        {
            await bus.PublishAsync(msg);
            msg.MarkAsProcessed();
        }
        catch (Exception ex)
        {
            msg.MarkAsFailed(ex.Message, Backoff(msg.RetryCount));
            if (msg.IsDeadLettered(MaxRetries))  // 默认 5 次
            {
                await MoveToDeadLetterAsync(msg);
            }
        }
    }
}
```

### 6.4 死信管理 API

```csharp
app.MapGet("/admin/dead-letters", async (AppDbContext db) =>
    await db.DeadLetters.OrderByDescending(d => d.DeadLetteredOn).ToListAsync());

app.MapPost("/admin/dead-letters/{id}/replay", async (Guid id, AppDbContext db) =>
{
    var dl = await db.DeadLetters.FindAsync(id);
    var msg = OutboxMessage.FromEvent(...);
    db.OutboxMessages.Add(msg);
    db.DeadLetters.Remove(dl);
    await db.SaveChangesAsync();
});
```

---

## 7. 与 MassTransit / Wolverine / CAP 的对比

| 维度 | **DDDJNet 自研** ⭐ | MassTransit | Wolverine | CAP |
|------|-------------------|-------------|-----------|-----|
| **许可证** | MIT | Apache 2.0 | **MIT** | MIT |
| **Outbox 内置** | ✅ | ✅ | ✅ | ✅ |
| **Inbox 幂等** | ✅ | ✅ | ✅ | ✅ |
| **DLQ** | ✅ `OutboxDeadLetter` | ✅ | ✅ | ✅ |
| **优先级** | ✅ 0-9 | ✅ | ✅ | ⚠️ 部分 |
| **延迟投递** | ✅ `ScheduledOn` | ✅ | ✅ ScheduleAsync | ✅ |
| **CorrelationId** | ✅ | ✅ | ✅ | ✅ |
| **MQ 后端** | 任意（自配） | RabbitMQ / Azure SB / Kafka | RabbitMQ / Kafka / Pulsar | RabbitMQ / Kafka / Redis |
| **Dashboard** | 🔧 自研 | ✅ RabbitMQ UI | ✅ 内置 | ✅ **官方 Dashboard 强** |
| **学习曲线** | 🟢 平缓 | 🟡 中等 | 🟡 中等 | 🟢 平缓 |
| **依赖** | 🟢 极轻 | 🟡 较重 | 🟡 中等 | 🟡 中等 |
| **与 EF Core 集成** | 🟢 原生 | 🟢 强 | 🟢 强 | 🟢 强 |
| **AOT 友好** | ✅ | ⚠️ 部分 | ✅ | ⚠️ |

> **DDDJNet 选型建议**：
> - 中小项目 + 完全可控 → **DDDJNet 自研**（默认）
> - 想要 Dashboard + 社区 → **CAP**
> - Saga + 复杂流程 → **Wolverine**
> - 大型分布式 → **MassTransit**（接受较重依赖）

---

## 8. 实战代码示例

### 8.1 完整流程

```csharp
// 1) 集成事件
public sealed record OrderPlacedIntegrationEvent(
    Guid EventId,
    DateTime OccurredOn,
    Guid OrderId,
    Guid CustomerId,
    decimal Total) : IIntegrationEvent;

// 2) 在聚合根里触发
public sealed class Order : AggregateRoot<OrderId>
{
    public static Order Place(CustomerId customerId, IReadOnlyList<OrderItem> items)
    {
        var order = new Order { /* ... */ };
        order.AddDomainEvent(new OrderPlacedDomainEvent(order.Id, customerId, ...));
        return order;
    }
}

// 3) DomainEventDispatchInterceptor 把 DomainEvent 转 IntegrationEvent
//    并通过 OutboxSaveChangesInterceptor 写入 outbox_messages

// 4) OutboxProcessor 后台轮询并投递
```

### 8.2 DomainEventDispatchInterceptor 简化

```csharp
public sealed class DomainEventDispatchInterceptor(
    OutboxSaveChangesInterceptor outbox) : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData e, InterceptionResult<int> r, CancellationToken ct = default)
    {
        // 1) 收集所有 DomainEvent
        var domainEvents = e.Context!.ChangeTracker
            .Entries<Entity>()
            .SelectMany(x => x.Entity.DomainEvents)
            .ToList();

        // 2) 转换为 IntegrationEvent 并入 Outbox
        foreach (var de in domainEvents)
        {
            var integrationEvent = de.ToIntegrationEvent();
            var json = JsonSerializer.Serialize(integrationEvent,
                DDDJNetJsonContext.Default.Options);
            
            // ⭐ 自动加 Correlation/Causation
            outbox.Add(OutboxMessage.FromEvent(
                integrationEvent, json,
                priority: de.Priority,
                scheduledOn: de.ScheduledOn,
                correlationId: Activity.Current?.TraceId.ToString(),
                causationId: de.CausationId));
        }

        // 3) 清空 DomainEvent
        foreach (var entry in e.Context.ChangeTracker.Entries<Entity>())
            entry.Entity.ClearDomainEvents();

        return await base.SavingChangesAsync(e, r, ct);
    }
}
```

### 8.3 OutboxProcessor 简化

```csharp
public sealed class OutboxProcessor(
    IServiceProvider sp,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    private static readonly ActivitySource Activity = new("DDDJNet.Outbox");

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var activity = Activity.StartActivity("process_batch");
                await ProcessBatchAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Outbox processing error");
            }
            await Task.Delay(TimeSpan.FromSeconds(1), ct);
        }
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        // SKIP LOCKED 防止多实例重复
        var batch = await db.OutboxMessages
            .FromSqlRaw("""
                SELECT * FROM outbox_messages
                WHERE processed_on IS NULL
                  AND (scheduled_on IS NULL OR scheduled_on <= now())
                  AND retry_count < 5
                ORDER BY priority DESC, occurred_on ASC
                LIMIT 100
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(ct);

        foreach (var msg in batch)
        {
            try
            {
                await bus.PublishAsync(msg.EventType, msg.Payload, ct);
                msg.MarkAsProcessed();
            }
            catch (Exception ex)
            {
                msg.MarkAsFailed(ex.Message, Backoff(msg.RetryCount));
                if (msg.IsDeadLettered(5))
                {
                    db.DeadLetters.Add(msg.ToDeadLetter());
                }
            }
        }
        await db.SaveChangesAsync(ct);
    }

    private static TimeSpan Backoff(int retry) =>
        TimeSpan.FromSeconds(Math.Pow(2, retry)); // 1s, 2s, 4s, 8s, 16s
}
```

---

## 9. 调试与运维技巧

### 9.1 监控指标

```csharp
// OutboxProcessor 已暴露
public static readonly Meter Meter = new("DDDJNet.Outbox");
public static readonly Counter<long> Processed = Meter.CreateCounter<long>(
    "outbox_processed_total", description: "成功投递数");
public static readonly Counter<long> Failed = Meter.CreateCounter<long>(
    "outbox_failed_total", description: "失败数");
public static readonly Histogram<double> Latency = Meter.CreateHistogram<double>(
    "outbox_latency_seconds", description: "从入箱到投递成功的延迟");
```

Grafana 关键查询：

```promql
# 1) 当前积压
outbox_pending_count

# 2) 平均处理延迟
rate(outbox_latency_seconds_sum[5m]) / rate(outbox_latency_seconds_count[5m])

# 3) 死信数(应 < 1)
sum(outbox_deadletter_count)
```

### 9.2 常见问题排查

| 症状 | 可能原因 | 排查 |
|------|----------|------|
| 积压暴涨 | Processor 慢 / MQ 慢 | `SELECT * FROM outbox_messages WHERE processed_on IS NULL ORDER BY created_on LIMIT 10` 看最新未处理 |
| 全部失败 | 序列化错 / MQ 不可达 | `SELECT * FROM outbox_messages WHERE error IS NOT NULL` |
| 死信堆积 | 业务侧 bug | 看 `outbox_dead_letters` 关联 `CorrelationId` |
| 消息重复消费 | 消费者未 Inbox | 加 Inbox 幂等 |

### 9.3 强制重放

```sql
-- 把所有失败消息重新入箱(慎用!)
UPDATE outbox_messages
SET processed_on = NULL, retry_count = 0, next_retry_on = NULL
WHERE error LIKE '%timeout%';
```

---

## 10. 反模式（千万别这么干）

| ❌ 反模式 | 💥 后果 | ✅ 正确做法 |
|----------|--------|------------|
| 先发 MQ 再写 DB | 业务失败但消息已发 | **Outbox 同事务** |
| 不用 SKIP LOCKED | 多实例重复发 | `FOR UPDATE SKIP LOCKED` |
| 无限重试 | 雪崩 | 最大 5 次 + DLQ |
| 序列化大对象到 Payload | DB 暴涨 | 消息只带 ID,消费端回查 |
| 不用 Inbox | 重复消费 | 消费端加 Inbox 幂等 |
| OutboxProcessor 单线程 | 性能瓶颈 | 多实例 + 水平扩展 |
| 把 trace 关联 ID 硬编码 | 链路断裂 | `Activity.Current?.TraceId` |
| 不监控 DLQ | 业务挂了没人知道 | Grafana 告警 |

---

## 11. 参考链接

- 📘 [Microservices.io - Pattern: Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- 📘 [Chris Richardson - Pattern: Outbox](https://chrisrichardson.net/post/antipatterns/2019/02/09/event-sourcing-applied/2020/02/02/outbox.html)
- 📘 [Microsoft - Asynchronous event-driven architecture](https://learn.microsoft.com/azure/architecture/guide/async-messaging/)
- 📘 [MassTransit Outbox](https://masstransit.io/documentation/patterns/transactional-outbox)
- 📘 [Wolverine Outbox](https://wolverinefx.io/guide/durability/)
- 📘 [DDDJNet 源码](https://github.com/dddjnet/dddjnet)

---

<div align="center">

**Outbox 看似简单，做对了难。** 它是微服务架构的"承重墙"。🧱

[⬅️ 返回文档导航](./INDEX.md) · [🏢 多租户指南](./MULTI-TENANCY.md) · [🌐 微服务实战](./MICROSERVICES.md)

</div>
