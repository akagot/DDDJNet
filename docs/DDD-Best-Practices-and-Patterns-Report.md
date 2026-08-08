# DDD 最佳实践与模式研究报告（DDDJNet 版）

> **目标项目**：DDDJNet（基于 DDD 的 .NET 微服务框架，仓储位置 `/workspace/src/`）
> **报告时间**：2026-08-08
> **覆盖范围**：聚合根、值对象、领域事件 / 集成事件、规约模式、CQRS、Outbox、Saga、仓储、ACL、限界上下文、Event Storming、领域/应用/基础设施服务
> **参考资料**：Eric Evans《Domain-Driven Design》、Vaughn Vernon《Implementing Domain-Driven Design》、Vladimir Khorikov《Functional C#》、Microsoft / AWS / Google Cloud 架构文档、Ardalis.Specification 官方仓库、张逸《解构领域驱动设计》、DDD Europe 社区资料

---

## 目录

1. [聚合根（Aggregate Root）](#1-聚合根aggregate-root)
2. [值对象（Value Object）](#2-值对象value-object)
3. [领域事件 vs 集成事件](#3-领域事件-vs-集成事件)
4. [规约模式（Specification Pattern）](#4-规约模式specification-pattern)
5. [CQRS](#5-cqrs)
6. [Outbox 模式](#6-outbox-模式)
7. [Saga 模式](#7-saga-模式)
8. [仓储模式（Repository）](#8-仓储模式repository)
9. [防腐层（Anti-Corruption Layer）](#9-防腐层anti-corruption-layer)
10. [限界上下文（Bounded Context）](#10-限界上下文bounded-context)
11. [Event Storming（事件风暴）](#11-event-storming事件风暴)
12. [Domain / Application / Infrastructure Service](#12-domain--application--infrastructure-service)
13. [DDDJNet 综合改造清单](#13-dddjnet-综合改造清单)
14. [参考资料](#14-参考资料)

---

## 1. 聚合根（Aggregate Root）

### 1.1 Eric Evans & Vaughn Vernon 的经典原则

Vaughn Vernon 在《Implementing Domain-Driven Design》中提出聚合设计的 **四条铁律**：

| # | 原则 | 含义 |
|---|------|------|
| 1 | **在一致性边界内建模真实不变量** | 一个事务只能修改一个聚合，聚合内部的不变量必须在事务结束时一致 |
| 2 | **设计小聚合** | 大聚合带来并发争抢与性能灾难；理想聚合只有"根 + 必要的值对象" |
| 3 | **通过 ID 引用其他聚合** | 聚合之间不持有对象引用，只持有 Id（强类型 Id 更佳） |
| 4 | **聚合边界外用最终一致性** | 跨聚合变更通过领域事件 + 异步处理器实现，不要试图用分布式事务兜底 |

> 引用：[Vaughn Vernon](https://www.archi-lab.io/infopages/ddd/aggregate-design-rules-vernon.html)：
> *"A large-cluster Aggregate will never perform or scale well. ... It was deficient from the start because the false invariants and a desire for compositional convenience drove the design."*

**聚合根的关键特征**：
- **全局唯一身份**，内部实体只有局部身份（仅在聚合内可识别）
- **外部只能从仓储拿根**，不能拿内部实体
- **所有变更通过根完成**，根持有不变量守护责任
- **删除级联**：根被删除时内部实体一并删除
- **一次事务只持久化一个聚合**（这是规则也是约束）

### 1.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **大聚合** | `Order` 包含 `Customer`、`OrderLines`、`Payments`、`Shipments` | 高并发场景下锁竞争严重；DDD 一致性被"过度追求完整"破坏 |
| **贫血聚合** | `Order` 只有属性 + 公开 setter，状态流转在 Service 里 | 业务规则散落、不可测试、聚合根沦为数据容器 |
| **跨聚合事务** | 一个 UseCase 同时 `Save` 多个聚合 | 隐含 2PC 难题；正确做法是聚合内事务 + 聚合间最终一致 |
| **聚合间对象引用** | `Order` 直接持有 `Customer` 对象 | 破坏边界；外部可以绕过 `Order` 改 `Customer` |
| **漏掉不变量** | 业务规则只放在 Service 校验 | 业务规则可被绕过；并发场景下多个线程同时改造成脏数据 |
| **公开 setter** | 实体属性 `public set;` | "告诉，别问" 原则被破坏；状态机无法守护 |

### 1.3 DDDJNet 当前实现评估

**文件**：`/workspace/src/DDDJNet.Domain/SeedWork/AggregateRoot.cs`、`/workspace/src/DDDJNet.Domain/Ordering/Orders/Order.cs`、`/workspace/src/DDDJNet.Domain/Coupons/Coupon.cs`、`/workspace/src/DDDJNet.Domain/Inventory/Items/InventoryItem.cs`

✅ **已做到**：
- `Order` 是优秀的"小聚合"：根 + `OrderItem` 列表 + `Money` 值对象，未把 `Customer`/`Product` 拉进来
- 不变量在工厂方法 + 业务方法中守护（"至少 1 个明细行"、"币种一致"、"状态机转换合法"）
- 业务方法返回 `Result` 而不是抛异常（Rich Domain 模式）
- 跨聚合用 ID 引用：`Order` 持 `CustomerId`/`ProductId`，不持对象
- 智能枚举 `OrderStatus` 携带 `CanTransitionTo` 状态机逻辑

⚠️ **可改进**：

1. **聚合根的 ID 用 `Guid`（v4）而非 `Guid.CreateVersion7()`**  
   报告 `DDDJNet-Framework-Research-Report` 已建议改 v7 以获得时间序索引。当前 `OrderId.New()` 等生成器可统一升级。

2. **`AggregateRoot` 的领域事件 List 不是线程安全的**  
   注释承认了这点（"聚合根通常在单次请求线程内使用"）。若要在并发场景使用，应改为 `ConcurrentQueue` 或加锁。

3. **缺少乐观并发令牌**  
   虽有 `ConcurrencyExtensions.cs` 但未见使用；`Order` 等聚合缺少 `[ConcurrencyCheck]` 或 `<rowversion>` 字段。

4. **`Order.Place` 工厂方法的入参是 `IEnumerable<...>` 元组**  
   可读性差，建议改为专门的 `PlaceOrderLine` DTO 或 `OrderDraft` 概念。

5. **聚合根缺少"重建"能力**  
   没有"从事件流重放"或"从快照恢复"的方法，未来引入 Event Sourcing 会卡住。

### 1.4 改进建议 + 代码示例

**示例：增加乐观并发令牌 + 重建方法**

```csharp
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>乐观并发令牌（由 EF Core RowVersion / etag 填充）。</summary>
    [ConcurrencyCheck]
    public uint Version { get; protected set; }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    protected void RaiseDomainEvent(IDomainEvent @event) => _domainEvents.Add(@event);
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>Event Sourcing 用：从事件流重放重建聚合。</summary>
    public void LoadFromHistory(IEnumerable<IDomainEvent> history)
    {
        foreach (var @event in history)
            Apply(@event);   // 子类实现
    }

    protected abstract void Apply(IDomainEvent @event);
}
```

**示例：聚合根用 UUIDv7**

```csharp
public abstract class AggregateRootGuid : AggregateRoot<Guid>
{
    protected AggregateRootGuid() => Id = Guid.CreateVersion7();   // 时间序 ID
    protected AggregateRootGuid(Guid id) => Id = id;
}
```

---

## 2. 值对象（Value Object）

### 2.1 最佳实践

Vaughn Vernon 的值对象判别三问：
1. 它是否**描述了事物的某个特征**？
2. 它是否**可以完全用属性值定义**？
3. 它在创建后是否**完全不可变**？

如果三个都是 YES——它就是值对象。

**核心特征**：
- **不可变**（immutable）：任何"修改"必须返回新实例
- **无身份**：靠属性值判定相等（`Equals`/`GetHashCode` 基于值）
- **自描述行为**：把校验、运算、转换封装在自己内部（如 `Money.Add(other)`）
- **领域概念完整**：例如 `Money(100, USD)` 不是用 `decimal amount` + `string currency` 两个参数满天飞

> Microsoft .NET 官方建议：值对象首选 `readonly record struct`（栈分配 + 零拷贝 + 不可变 + 自动 `Equals`）。

### 2.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **可变的 Money** | `Money` 字段有 `public set` | 加法后原对象被改，并发场景炸 |
| **值对象当作实体** | 给 `Address` 加 `Guid Id` | 失去值语义；两个 `Address` 字段全等却不 Equals |
| **Stringly-typed** | 用 `string currency` 而非 `Currency` 值对象 | 失去类型安全，编译器无法阻止"USD + 100" |
| **缺失自描述方法** | 调用方 `a.Amount + b.Amount` 但忘了校验币种 | 不变量失效，运行时才发现 |
| **持久化为多个独立列** | `Money.Amount` `Money.Currency` 分两列存 | 失去聚合完整性；改 `Currency` 但没改 `Amount` 不会触发一致性 |

### 2.3 DDDJNet 当前实现评估

**文件**：`/workspace/src/DDDJNet.Domain/SeedWork/ValueObject.cs`、`/workspace/src/DDDJNet.Domain/Ordering/Shared/Money.cs`、`/workspace/src/DDDJNet.Domain/Ordering/Customers/Email.cs`

✅ **已做到**：
- `Money` 完美：私有构造、工厂 `Money.Of()`、自描述 `Add`/`Subtract`/`Multiply`、币种校验、值相等
- `Email` 强制小写、Trim、值相等
- `ValueObject` 基类提供 `SequenceEqual` 实现 `Equals`/`GetHashCode`

⚠️ **可改进**：

1. **`ValueObject` 用 `class` 而非 `readonly record struct`**  
   值对象应当首选结构体以获得栈分配 + 零拷贝性能。当前 `Money` 是 `class` 会带来 GC 压力。建议改：
   ```csharp
   public readonly record struct Money(decimal Amount, string Currency) : IValueObject
   {
       public Money Add(Money other) => Currency != other.Currency
           ? throw new DomainException("货币不一致")
           : this with { Amount = Amount + other.Amount };
   }
   ```
   `record struct` 自动实现 `Equals`/`GetHashCode`/解构，**不用手写 `GetEqualityComponents`**。

2. **基类 `ValueObject` 不能直接被 `record struct` 继承**  
   改造时需要 `IValueObject` 接口 + `IEnumerable<object?> GetEqualityComponents()` 扩展方法 + record struct 自己实现（或干脆不继承基类）。

3. **`Money` 的 `Money.Zero(currency)` 不参与运算时仍创建实例**  
   可考虑静态缓存 `Money.Zero("CNY")` 等，但需谨慎线程安全。

4. **没有 `ValueObject` 的 LINQ/JSON/EF Core 转换器**  
   持久化时 `Money` 会被 EF Core 当作 Owned Entity 映射为多列，建议提供 `ValueConverter<Money, (decimal, string)>`。

### 2.4 改进建议 + 代码示例

**示例：`readonly record struct` 重构 `Money`**

```csharp
public readonly record struct Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; }

    // 用静态工厂保证校验
    public static Money Of(decimal amount, string currency)
    {
        if (amount < 0) throw new DomainException("金额不能为负");
        if (currency?.Length != 3) throw new DomainException("币种必须 3 位 ISO 4217");
        return new Money { Amount = Math.Round(amount, 2), Currency = currency.ToUpperInvariant() };
    }

    public static Money Zero(string c) => Of(0, c);

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException($"币种不一致：{Currency} vs {other.Currency}");
        return Of(Amount + other.Amount, Currency);
    }

    public override string ToString() => $"{Amount:0.00} {Currency}";
}
```

**示例：EF Core 转换器**

```csharp
public class MoneyConverter : ValueConverter<Money, string>
{
    public MoneyConverter() : base(
        v => $"{v.Amount:0.00}|{v.Currency}",
        v => Parse(v)) { }

    private static Money Parse(string s)
    {
        var parts = s.Split('|');
        return Money.Of(decimal.Parse(parts[0]), parts[1]);
    }
}
```

---

## 3. 领域事件 vs 集成事件

### 3.1 最佳实践

| 维度 | 领域事件（Domain Event） | 集成事件（Integration Event） |
|------|--------------------------|------------------------------|
| **范围** | 进程内、同一 BC | 跨进程 / 跨服务 |
| **传输** | MediatR / Wolverine in-memory | 消息中间件（RabbitMQ/Kafka） |
| **持久性** | 通常不持久化（聚合 Save 后即清空） | 必须持久化（Outbox 落库） |
| **一致性** | 强（同事务） | 最终一致 |
| **重试** | 通常不需要 | 必须 + 幂等消费 |
| **命名** | 过去时：`OrderPlaced` | 过去时 + 源服务前缀：`Orders.OrderPlacedV1` |
| **契约** | C# 类，可任意引用 | DTO，不可引用领域类型；可演进需带 Version |

**Microsoft 官方指引**：
- 领域事件命名一律用**过去时**（"已经发生"），便于直接转为 Integration Event；
- Integration Event 必须含 `EventId`（去重）、`OccurredOn`、`SourceService`、可选 `correlationId`/`causationId`（分布式追踪）；
- **永远不要把 Integration Event 直接当 Domain Event 用**——前者面向外部，schema 演进需兼容；后者面向内部，schema 可随领域调整。

### 3.2 常见反模式

| 反模式 | 症状 |
|--------|------|
| **领域事件里塞 Entity** | `OrderPlacedEvent { Order Order; }` 被序列化到 MQ，跨服务后 `Order` 类无法反序列化 |
| **Integration Event 与 Domain Event 共用同一类型** | 上游改了内部字段名，下游炸了 |
| **直接 Publish 不入 Outbox** | 双写问题——业务提交了但消息没发，系统进入不一致状态 |
| **缺少 EventId** | 消费者无法去重，重试导致副作用翻倍 |
| **缺少 Version** | 跨服务升级时旧消息无法解析 |
| **领域事件里发 HTTP / RPC** | 把同步耦合塞进"领域事件"，最终一致性失效 |

### 3.3 DDDJNet 当前实现评估

**文件**：`/workspace/src/DDDJNet.Domain/SeedWork/IDomainEvent.cs`、`/workspace/src/DDDJNet.Domain/SeedWork/DomainEvent.cs`、`/workspace/src/DDDJNet.Domain/SeedWork/IntegrationEvent.cs`、`/workspace/src/DDDJNet.Infrastructure/Persistence/Interceptors/OutboxSaveChangesInterceptor.cs`

✅ **已做到**：
- `IDomainEvent` 继承 `MediatR.INotification` —— 进程内派发
- `IIntegrationEvent` 含 `EventId`/`OccurredOn`/`EventType` —— 支持去重 + 多态分发
- `OutboxSaveChangesInterceptor` 把 `IAggregateRoot.DomainEvents` 中 `OfType<IIntegrationEvent>()` 的事件落入 Outbox
- `Order` 同时 `RaiseDomainEvent(OrderPlacedEvent)` + `OrderPlacedIntegrationEvent`（按 docs 描述）

⚠️ **可改进**：

1. **当前 `OutboxSaveChangesInterceptor` 隐式约定"集成事件必须实现 `IIntegrationEvent`"**  
   这个约束靠"开发人员自觉"——可在基类上加约束或用更显式的"集成事件聚合根"接口。

2. **`IntegrationEvent` 没有 `SourceService` / `Version` 字段**  
   报告 `dddjnet-tactical-patterns-report-2026` 已建议加上，便于多服务集群 + 跨服务升级。

3. **`IDomainEvent` 强制依赖 MediatR**  
   报告已建议改 Wolverine 摆脱商业化风险。当前 `IDomainEvent : INotification` 让领域层带上了 MediatR 依赖。

4. **缺少 Domain Event → Integration Event 的显式映射**  
   当前靠"集成事件 = 领域事件实现 IIntegrationEvent"，但领域事件可能含 Entity 引用。推荐加 `IIntegrationEventMapper<>`。

5. **Outbox 表结构未公开**  
   未在报告中看到 `OutboxMessage` 的字段列表（`RetryCount`/`NextRetryOn`/`ProcessedOn` 等），若缺少会导致生产事故。

### 3.4 改进建议 + 代码示例

**示例：完整的 `IIntegrationEvent` 契约**

```csharp
public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
    string EventType { get; }
    string SourceService { get; }      // 新增：来源服务（如 "Orders"）
    int Version { get; }               // 新增：schema 版本
    string? CorrelationId { get; }     // 新增：分布式追踪
    string? CausationId { get; }       // 新增：因果链
}
```

**示例：Domain → Integration 显式映射**

```csharp
// 在 Application 层定义 mapper（不是 Domain，因为映射是"对外的协议"）
public class OrderPlacedIntegrationEventMapper
    : IIntegrationEventMapper<OrderPlacedEvent, OrderPlacedIntegrationEvent>
{
    public OrderPlacedIntegrationEvent Map(OrderPlacedEvent domain) => new(
        EventId: Guid.NewGuid(),
        OrderId: domain.OrderId,
        CustomerId: domain.CustomerId,
        TotalAmount: domain.TotalAmount,
        OccurredOn: domain.OccurredOn
    );
}
```

**示例：聚合根"显式集成事件"接口（避免靠 OfType 嗅探）**

```csharp
public interface IHasIntegrationEvents : IAggregateRoot
{
    IReadOnlyCollection<IIntegrationEvent> IntegrationEvents { get; }
    void ClearIntegrationEvents();
}

// Outbox 拦截器改写
var entries = context.ChangeTracker.Entries<IHasIntegrationEvents>().ToList();
foreach (var entry in entries)
{
    foreach (var ie in entry.Entity.IntegrationEvents)
        context.Set<OutboxMessage>().Add(OutboxMessage.FromEvent(ie, Serialize(ie)));
    entry.Entity.ClearIntegrationEvents();
}
```

---

## 4. 规约模式（Specification Pattern）

### 4.1 最佳实践

Specification 模式把"业务查询规则"封装为一等公民，便于**组合（AND/OR/NOT）** 和**复用**。ardalis/Specification 库（截至 2025-11 的 9.3.1）维护者明确表态：

> "This library implements **query specifications**... 加入 in-memory 组合会引入 10KB+ 内存分配。"  
> —— ardalis 维护者 GitHub Issue #539

**核心用法**：

```csharp
// 单结果
public class OrderByIdSpec : SingleResultSpecification<Order>
{
    public OrderByIdSpec(OrderId id) =>
        Query.Where(o => o.Id == id).Include(o => o.Lines);
}

// 列表 + 动态过滤
public class OrdersByFilterSpec : Specification<Order>
{
    public OrdersByFilterSpec(OrderFilter f)
    {
        Query.Include(o => o.Lines)
             .Where(o => o.Status == f.Status, f.Status.HasValue)
             .Where(o => o.CreatedAt >= f.From, f.From.HasValue)
             .OrderByDescending(o => o.CreatedAt)
             .TagWith("OrdersByFilterSpec");   // SQL Profiler 里好找
    }
}
```

**评估器（Evaluator）链**：ardalis 实现里把 `Where`/`OrderBy`/`Pagination`/`Include`/`AsNoTracking` 等拆为 13 个独立 `IEvaluator`，按顺序应用到 `IQueryable`。

### 4.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **大泥团规约** | 一个规约里塞 12 个 `.Where` | 难以复用，调试噩梦 |
| **规约里写业务规则校验** | `IsSatisfiedBy` 做"能否下单" | 性能差、应改聚合根业务方法 |
| **把 `IQueryable` 暴露在 Repository 外** | `repo.Query` 直接返回 `IQueryable` | ORM 泄漏到应用层 |
| **Evaluator 顺序错乱** | 自定义 Evaluator `Add()` 却在 Pagination 之后执行 | 数据条数不对，Count 与 List 不一致 |
| **字符串 Include** | `Include("Customer.Addresses")` | 重构时改名不会失败 |

### 4.3 DDDJNet 当前实现评估

**文件**：`/workspace/src/DDDJNet.Shared/Specifications/Specification.cs`、`/workspace/src/DDDJNet.Shared/Specifications/QuerySpecification.cs`、`/workspace/src/DDDJNet.Infrastructure/Persistence/EfSpecificationEvaluator.cs`

✅ **已做到**：
- 抽象 `Specification<T>` + `And`/`Or`/`Not` 组合
- `EfSpecificationEvaluator` 支持 `Where`/`OrderBy`/`Skip`/`Take`/`AsNoTracking`
- 明确注释"只用来表达查询条件，不建议封装业务规则校验"（与 ardalis 立场一致）

⚠️ **可改进**：

1. **当前 `Specification<T>` 的组合用 `Expression.Invoke`**  
   EF Core 5+ 已能"inline lambda"，但当前实现仍走 `Expression.Invoke` 路径，对某些 SQL Provider（如 SQL Server）会引入 `CASE WHEN` 子查询，性能不是最优。

2. **没有 Include 评估器**  
   注释说"够 90% 场景使用"，但 Order 详情查询天然需要 `Include(Lines)`，目前缺失。

3. **`ISpecification<T>` 接口的成员与 `Specification<T>` 抽象类分离**  
   `EfSpecificationEvaluator.GetQuery` 接收 `ISpecification<TResult>?`，但 `IRepository.FirstOrDefaultAsync(Specification<T> spec, ...)` 又只接收 `Specification<T>`——类型不统一。

4. **`OrderQueries` 没有用 Specification**  
   `GetOrdersHandler` 直接调仓储的 `GetByCustomerAsync`——破坏了"查询 90% 走 Spec"的纪律。

5. **缺少 `TagWith` 支持**  
   SQL Profiler / pg_stat_statements 调试时极有用。

### 4.4 改进建议 + 代码示例

**示例：用 Lambda 替换 `Expression.Invoke`（性能提升）**

```csharp
internal sealed class AndSpecification<T> : Specification<T>
{
    private readonly Specification<T> _left;
    private readonly Specification<T> _right;
    public AndSpecification(Specification<T> left, Specification<T> right) { _left = left; _right = right; }

    public override Expression<Func<T, bool>> ToExpression()
    {
        // 用 ExpressionVisitor 替换 Parameter，合成单一 Lambda，避免 Expression.Invoke
        var leftExpr = _left.ToExpression();
        var rightExpr = _right.ToExpression();
        var parameter = leftExpr.Parameters[0];
        var rightBody = new ParameterReplacer(parameter).Visit(rightExpr.Body);
        var body = Expression.AndAlso(leftExpr.Body, rightBody!);
        return Expression.Lambda<Func<T, bool>>(body, parameter);
    }
}

internal sealed class ParameterReplacer : ExpressionVisitor
{
    private readonly ParameterExpression _param;
    public ParameterReplacer(ParameterExpression param) => _param = param;
    protected override Expression VisitParameter(ParameterExpression node) => _param;
}
```

**示例：补 Include 评估器**

```csharp
public sealed class IncludeEvaluator : IEvaluator
{
    public static readonly IncludeEvaluator Instance = new();
    public bool IsCriteriaEvaluator => false;
    public IQueryable<T> GetQuery<T>(IQueryable<T> query, ISpecification<T> spec) where T : class
    {
        if (spec.IncludeExpressions is { Count: > 0 } includes)
            query = includes.Aggregate(query, (q, include) => q.Include(include));
        return query;
    }
}
```

**示例：`OrderQueries` 改用 Specification**

```csharp
public class OrdersByFilterSpec : Specification<Order>
{
    public OrdersByFilterSpec(int page, int pageSize, OrderStatus? status)
    {
        Query.Include(o => o.Lines)
             .Where(o => status == null || o.Status == status)
             .OrderByDescending(o => o.PlacedOn)
             .Skip((page - 1) * pageSize)
             .Take(pageSize)
             .TagWith($"OrdersByFilterSpec[page={page},status={status}]");
    }
}

// Handler
public async Task<PagedResult<OrderDto>> Handle(GetOrdersQuery q, CancellationToken ct)
{
    var spec = new OrdersByFilterSpec(q.Page, q.PageSize, OrderStatus.FromName(q.Status));
    return await _orderRepository.ToPagedResultAsync(spec, q.Page, q.PageSize, ct);
}
```

---

## 5. CQRS

### 5.1 最佳实践

CQRS（Command Query Responsibility Segregation）= 把"改状态"（Command）和"读状态"（Query）拆成两条独立路径。原因：
- 读模型可以**反范式化**（如宽表 + 物化视图）以极致性能
- 写模型专注于**不变量守护**（Rich Domain）
- 两侧可**独立扩展**（读多写少时单独加读副本）
- 写侧事务短 → 加锁少 → 并发高

**业界常见落地形态**：

| 形态 | 说明 | 复杂度 |
|------|------|--------|
| **单一模型** | 读写都走同一 Repository | 低（DDDJNet 当前） |
| **Mediator 分发** | MediatR/Wolverine 派发 Command/Query Handler | 中（DDDJNet 已用） |
| **读写分离** | 读侧直连 Denormalized Read DB | 中-高 |
| **完整 CQRS + ES** | 写侧事件溯源 + 投影异步构建读模型 | 高 |

### 5.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **Command 里有 read 逻辑** | Command 处理器从 DB 读一堆再写 | 性能差；CQS 失效 |
| **Query 改了状态** | Query 处理器 `SaveChanges()` | 缓存读模型立刻失效，调试地狱 |
| **把 Query DTO 直接当 Entity 返回** | 读写模型耦合 | 跨服务升级困难 |
| **强制全程 CQRS** | 简单 CRUD 也加 Handler + Validator | 过度工程，团队学习成本暴涨 |
| **MediatR Handler 变上帝类** | 一个 Handler 1000 行 | 业务编排、规则、IO 全混在一起 |

### 5.3 DDDJNet 当前实现评估

**文件**：`/workspace/src/DDDJNet.Application/Ordering/Orders/Commands/CreateOrderCommand.cs`、`/workspace/src/DDDJNet.Application/Ordering/Orders/Queries/OrderQueries.cs`、`/workspace/src/DDDJNet.Application/Common/Behaviors/`

✅ **已做到**：
- Command 与 Query 严格分文件（`Commands/` `Queries/`）
- `CreateOrderHandler` 用 MediatR `IRequestHandler<,>` 编排：查产品 → 扣库存 → 创建订单 → 持久化
- 返回 `Result<T>` 而非异常
- `Application/Common/Behaviors/` 有 `LoggingBehavior`/`ValidationBehavior`/`UnhandledExceptionBehavior`（自动横切）

⚠️ **可改进**：

1. **MediatR v13+ 已商业化**  
   报告 `DDDJNet-Framework-Research-Report` 强烈建议迁移到 **Wolverine**（MIT、~70× 性能、内建 Outbox/Saga）。

2. **`CreateOrderHandler` 在循环里同步 await 多次**  
   可改为 `Task.WhenAll` 批量加载产品，并行扣库存（N+1 性能问题）。

3. **Query Handler 没用 Specification**  
   已在第 4 节列出。

4. **缺少 Read Model 与 Write Model 的物理隔离**  
   当前读写共用同一 EF Core DbContext；如未来读多写少，可加 `ReadDbContext` 走只读副本 + 物化视图。

5. **没有 `IRequestPreProcessor` / `IRequestPostProcessor`**  
   当前用 Pipeline Behavior 做横切；可加 Pre/Post Processor 做更细粒度的事务管理。

### 5.4 改进建议 + 代码示例

**示例：Command Handler 改造——并行加载 + 明确的事务边界**

```csharp
public class CreateOrderHandler(IOrderRepository orders, ICustomerRepository customers,
                                IProductRepository products, IUnitOfWork uow) : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(CreateOrderCommand cmd, CancellationToken ct)
    {
        var customer = await customers.GetByIdAsync(CustomerId.From(cmd.CustomerId), ct);
        if (customer is null) return Error.NotFound("customer.not_found");

        // 并行加载所有产品
        var productIds = cmd.Lines.Select(l => ProductId.From(l.ProductId)).Distinct();
        var products = (await products.GetByIdsAsync(productIds, ct)).ToDictionary(p => p.Id);

        var lineItems = new List<(ProductId, string, Money, int)>();
        foreach (var line in cmd.Lines)
        {
            if (!products.TryGetValue(ProductId.From(line.ProductId), out var product))
                return Error.NotFound("product.not_found");
            if (!product.IsActive)
                return Error.Conflict("product.inactive");

            var deduct = product.DeductStock(line.Quantity);
            if (deduct.IsFailure) return deduct.Error;

            lineItems.Add((product.Id, product.Name, product.Price, line.Quantity));
        }

        var placeResult = Order.Place(customer.Id, cmd.Currency, lineItems);
        if (placeResult.IsFailure) return placeResult.Error;

        await orders.AddAsync(placeResult.Value, ct);
        await uow.SaveChangesAsync(ct);
        return placeResult.Value.Adapt<OrderDto>();
    }
}
```

**示例：Wolverine 替代 MediatR**

```csharp
// 静态方法 Handler（无接口、无基类）
public static class CreateOrderHandler
{
    public static async Task<(Result<OrderDto> Result, OrderPlacedIntegrationEvent? Event)> Handle(
        CreateOrderCommand cmd,
        IOrderRepository orders,
        IProductRepository products,
        ICustomerRepository customers,
        CancellationToken ct)
    {
        // ... 业务逻辑 ...
        return (Result.Success(order.Adapt<OrderDto>()), new OrderPlacedIntegrationEvent(...));
    }
}
```

---

## 6. Outbox 模式

### 6.1 最佳实践

**双写问题**是微服务集成的经典痛点：

```
1. Save Order (DB commit OK)
2. Publish OrderCreated → Broker 不可用
3. 系统进入不一致状态
```

Outbox 模式通过**把消息与业务数据写入同一数据库事务**根除该问题：

```
1. 在同一 DB 事务内 Save Order + Insert OutboxMessage
2. 后台 Polling 进程从 outbox 表读未发送消息
3. 发布到 Broker，成功则 MarkAsProcessed，失败则指数退避
4. 超过最大重试 → Dead Letter Queue
```

**两种主流实现路径**：

| 实现 | 原理 | 优劣 |
|------|------|------|
| **Polling Publisher** | 后台线程每 N 秒拉一批 | 简单；延迟 = Poll Interval |
| **Transaction Log Tailing (CDC)** | 监听 DB binlog/WAL | 近实时；运维复杂（Debezium 等） |

**业界方案对比**：

| 方案 | 优势 | 适用 |
|------|------|------|
| **MassTransit EF Outbox** | 与 EF Core / MassTransit 深度集成；In-Memory Outbox 也支持 Saga | 已选 MT 体系 |
| **CAP** | 独立库，不绑定消息框架；支持多 DB / 多 Broker | 微服务、跨语言 |
| **Brighter Outbox** | 与 Brighter 命令管道天然融合 | CQRS + Task Queue |
| **Wolverine** | 与 Wolverine 同样深度集成 + Source Gen | 选 Wolverine 时 |

### 6.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **业务事务与 Outbox 不同事务** | 业务提交后再 `INSERT INTO outbox` | 双写问题未解决 |
| **Outbox 处理器不带锁** | 多个实例同时拉同一行 | 消息重复发送 |
| **失败无限重试** | Outbox 行一直失败导致 Backlog 积压 | 整个表越来越大，DB 性能崩 |
| **没有 Dead Letter** | 失败消息一直在表里 | 上面那个症状的延伸 |
| **幂等键缺失** | 消费者无法去重 | 副作用翻倍 |
| **Payload 不可重新解析** | `EventType` 用动态类型 + AssemblyQualifiedName | 升级后旧消息无法反序列化 |

### 6.3 DDDJNet 当前实现评估

**文件**：`/workspace/src/DDDJNet.Infrastructure/Outbox/OutboxProcessor.cs`、`/workspace/src/DDDJNet.Infrastructure/Persistence/Interceptors/OutboxSaveChangesInterceptor.cs`、`/workspace/src/DDDJNet.Domain/Outbox/OutboxMessage.cs`

✅ **已做到**：
- `OutboxSaveChangesInterceptor` 在 `SaveChanges` 前扫描聚合根的 `DomainEvents` 中 `OfType<IIntegrationEvent>` 的事件 → 转 `OutboxMessage` 一并持久化
- `OutboxProcessor` 是 `BackgroundService`，有 `PollInterval` / `BatchSize` / `MaxRetries` 配置
- 失败指数退避（`Math.Pow(2, retry)` 封顶 5 分钟）+ 死信
- OpenTelemetry 友好：`Meter` / `Counter` / `ActivitySource` 都已就位
- `IIntegrationEventPublisher` 是抽象，可换 MassTransit/CAP/Rebus/NServiceBus

⚠️ **可改进**：

1. **没有 `FOR UPDATE SKIP LOCKED` 或显式锁**  
   注释提到了 PostgreSQL/SQL Server 支持，但代码里只是 `ToListAsync()`——多实例部署时可能同一条消息被两个处理器取走。  
   建议：先 `BEGIN` 事务 + `SELECT ... FOR UPDATE SKIP LOCKED` + 立即 `UPDATE` 标记 in-flight + 提交，再发布。

2. **失败重试时间不持久化到 `ProcessedOn`**  
   `OutboxMessage` 的 `NextRetryOn` + `RetryCount` 必须确保不被同批次其他实例读到。当前实现靠 `(m.NextRetryOn == null || m.NextRetryOn <= now)`，但 SELECT 期间行可能被改。

3. **集成事件 `EventType` 用 `Type.FullName`，无 Version**  
   跨服务升级时旧消息反序列化失败（已在第 3 节讨论）。

4. **`IIntegrationEventPublisher.PublishAsync` 失败后 OutboxProcessor 才标 Failed**  
   真正的"事务性 Outbox"应该用 In-Memory Outbox 兜底（保证消费成功才标 Processed）。

5. **死信表未实现**  
   注释说"超过最大重试 → 移入死信表"，但代码只 `MarkAsFailed`，没看到 DeadLetter 表或单独处理逻辑。

6. **没有 `OutboxMessage` 的 `CorrelationId` / `CausationId`**  
   分布式追踪断链。

### 6.4 改进建议 + 代码示例

**示例：加 `FOR UPDATE SKIP LOCKED` 抢占式处理**

```csharp
private async Task ProcessBatchAsync(CancellationToken ct)
{
    using var scope = _scopeFactory.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);

    // 1. 抢占一批
    var batch = await db.OutboxMessages
        .FromSqlRaw(@"
            SELECT * FROM outbox_messages
            WHERE ""ProcessedOn"" IS NULL
              AND (""NextRetryOn"" IS NULL OR ""NextRetryOn"" <= {0})
              AND ""RetryCount"" < {1}
            ORDER BY ""OccurredOn""
            LIMIT {2}
            FOR UPDATE SKIP LOCKED",
            DateTime.UtcNow, _options.MaxRetries, _options.BatchSize)
        .ToListAsync(ct);

    // 2. 立即标记 in-flight（让其他实例跳过）
    var now = DateTime.UtcNow;
    foreach (var msg in batch) msg.MarkInFlight(now);

    await db.SaveChangesAsync(ct);
    await tx.CommitAsync(ct);

    // 3. 逐条发布
    foreach (var msg in batch)
        await ProcessSingleAsync(msg, ct);
}
```

**示例：死信表**

```csharp
public class DeadLetterOutboxMessage
{
    public Guid Id { get; set; }
    public Guid OriginalMessageId { get; set; }
    public string EventType { get; set; } = default!;
    public string Payload { get; set; } = default!;
    public string LastError { get; set; } = default!;
    public int RetryCount { get; set; }
    public DateTime FailedAt { get; set; }
    public string? ReviewedBy { get; set; }   // 谁看过
    public string? Resolution { get; set; }    // 怎么处理的
}
```

**示例：OutboxMessage 加追踪字段**

```csharp
public class OutboxMessage
{
    // ... existing fields ...
    public string? CorrelationId { get; set; }
    public string? CausationId { get; set; }
    public string SourceService { get; set; } = "Orders";
    public int EventVersion { get; set; } = 1;
}
```

---

## 7. Saga 模式

### 7.1 最佳实践

**Saga = 跨服务长事务的最终一致性方案**。两个核心组成：
- **本地事务（LT）**：每个服务内的原子操作
- **补偿事务（CT）**：LT 失败时反向撤销

**两种编排方式**：

| 维度 | 编排（Orchestration） | 编舞（Choreography） |
|------|----------------------|----------------------|
| 中央协调者 | 有（Saga 实例 / 状态机） | 无 |
| 状态可观测性 | 高（Saga 表是真相源） | 低（事件流散落） |
| 复杂度 | 中（状态机代码） | 低（事件订阅） |
| 适合场景 | 复杂长事务、需补偿、多步骤 | 简单流、fan-out 多订阅者 |
| 失败定位 | 一目了然 | 翻事件流找"哪个事件没发" |
| 实现 | MassTransit State Machine / Temporal / Step Functions / Wolverine State  | 纯事件流 |

**Microsoft Azure 架构指引**：
- 短事务 < 5min：用 MassTransit State Machine
- 长事务或跨团队/语言：用 Temporal / AWS Step Functions
- **任何 Saga 都要配合 Outbox + 幂等消费**

**关键设计原则**（MassTransit 8.3+）：
- 同一 Consume 上下文内多次 `TransitionTo` 只在最后持久化一次
- **Pessimistic Concurrency + In-Memory Outbox** 才能避免重复消息导致的双重副作用
- 状态机的 `InstanceState` 必须有索引

### 7.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **2PC 跨服务** | 强一致性分布式事务 | 阻塞严重；2PC Coordinator 故障 = 全局死锁 |
| **缺少补偿** | Saga 步骤失败后无法回滚 | 数据不一致 |
| **业务逻辑耦合在编排器** | Saga Orchestrator 里写业务规则 | 重用性差，状态机臃肿 |
| **状态机过度复杂** | 一个 Saga 30+ 状态 | 维护噩梦；应拆为多个 Saga |
| **没幂等消费** | 重试导致重复扣款 | 用户投诉 |
| **同步调用替代 Saga** | HTTP 链路串行 5 个服务 | 耦合、性能差、单点故障 |
| **缺少超时** | Saga 实例永远 in-flight | 表无限增长 |

### 7.3 DDDJNet 当前实现评估

❌ **当前未实现 Saga 模式**：
- 没有 `SagaStateMachine` / `SagaState` 类
- 没有 Orchestrator / Choreographer 抽象
- OutboxProcessor 只能发布 Integration Event，没有"等响应 → 推进状态机"的能力

⚠️ **可改进**：

DDDJNet 当前定位是"单服务内的 DDD 框架"，Saga 是**跨服务的横切关注点**。建议：

1. **短期（v0.5）**：明确"Saga 不在 DDDJNet 框架内，业务项目自己用 MassTransit/Wolverine 实现"；提供 `Saga` 基类与 `ISagaState` 接口供业务方继承。
2. **中期（v1.0）**：集成 Wolverine State Machine（MIT、Source Gen），提供 Saga 状态持久化助手。
3. **长期**：若引入 Temporal.NET SDK，提供 Workflow 包装。

### 7.4 改进建议 + 代码示例

**示例：Saga 抽象基类（业务项目继承）**

```csharp
public abstract class SagaState
{
    public Guid CorrelationId { get; set; }      // Saga 实例 ID（也用作主键）
    public string CurrentState { get; set; } = default!;
    public uint Version { get; set; }            // 乐观并发
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedOn { get; set; }
}

public abstract class Saga<TState> where TState : SagaState, new()
{
    public Task<TState> NewInstanceAsync(Guid correlationId, CancellationToken ct) =>
        Task.FromResult(new TState { CorrelationId = correlationId });

    public abstract Task HandleAsync(TState state, IDomainEvent @event, CancellationToken ct);
}
```

**示例：Order Saga 状态机（Wolverine 风格）**

```csharp
public class OrderSagaState : SagaState
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Amount { get; set; }
    public bool StockReserved { get; set; }
    public bool PaymentCaptured { get; set; }
}

// 纯函数式 Handler
public static class OrderSaga
{
    public static OrderSagaState Start(StartOrderSaga cmd) =>
        new() { CorrelationId = cmd.CorrelationId, OrderId = cmd.OrderId, CustomerId = cmd.CustomerId, Amount = cmd.Amount, CurrentState = "Started" };

    public static (OrderSagaState, IEnumerable<object>) OnStockReserved(OrderSagaState s, StockReservedEvent e)
    {
        s.StockReserved = true;
        if (s.PaymentCaptured) return (s with { CurrentState = "Completed" }, new[] { new CompleteOrder(s.OrderId) });
        return (s, Array.Empty<object>());
    }

    public static (OrderSagaState, IEnumerable<object>) OnPaymentCaptured(OrderSagaState s, PaymentCapturedEvent e)
    {
        s.PaymentCaptured = true;
        if (s.StockReserved) return (s with { CurrentState = "Completed" }, new[] { new CompleteOrder(s.OrderId) });
        return (s, Array.Empty<object>());
    }
}
```

---

## 8. 仓储模式（Repository）

### 8.1 最佳实践

Eric Evans 在蓝皮书里定义仓储为"在领域层和数据映射层之间充当中介，使用类似集合的接口来访问领域对象"。Vaughn Vernon 的补充：
- **聚合根才配 Repository**：`IOrderRepository` 内部加载 `Order.Lines`，但**不暴露** `IOrderLineRepository`
- **UoW 已被 EF Core 替代**：`DbContext` 本身就是 UoW；不要再造一个 `IUnitOfWork`
- **仓储只暴露必要方法**：`GetByIdAsync` / `GetBySpecAsync` / `ListAsync` / `Add` / `Update` / `Delete`
- **写操作最好直接用 DbContext**：更易追踪审计字段

**Ardalis 模板**：
```csharp
public interface IRepositoryBase<T> where T : class
{
    Task<T?> GetByIdAsync(object id, CancellationToken ct = default);
    Task<T?> GetBySpecAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<List<T>> ListAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<int> CountAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task<int> UpdateAsync(T entity, CancellationToken ct = default);
    Task<int> DeleteAsync(T entity, CancellationToken ct = default);
}
```

### 8.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **每个 Entity 一个 Repository** | `IOrderRepository` + `IOrderLineRepository` | 突破聚合边界；绕开聚合根修改 |
| **Repository 暴露 IQueryable** | `repo.Query` 直接返回 `IQueryable` | ORM 泄漏；业务层写 LINQ |
| **GetByXxx 方法爆炸** | `GetByCustomerAndStatusAndDate(...)` | 不可组合；改需求就要改接口 |
| **Repository 写业务规则** | `repo.GetActiveOrders()` 过滤 "Active" 是业务规则 | 业务逻辑散落 |
| **抽象的 IRepository<T, TId>** | 强求所有聚合根都从同一泛型基类 | 不灵活；有些聚合根需要专属方法 |
| **UoW 与 DbContext 二选一** | 用自定义 UoW 包装 DbContext | 重复造轮子 |

### 8.3 DDDJNet 当前实现评估

**文件**：`/workspace/src/DDDJNet.Domain/SeedWork/IRepository.cs`、`/workspace/src/DDDJNet.Infrastructure/Persistence/Repositories/Repository.cs`、`/workspace/src/DDDJNet.Domain/Ordering/Repositories.cs`

✅ **已做到**：
- `IRepository<TAggregate, TId>` 泛型接口，约束在 `AggregateRoot<TId>`——遵守"只有聚合根才有仓储"
- `Repository<,>` 抽象基类提供 `GetByIdAsync` / `FirstOrDefaultAsync(spec)` / `FindAsync(spec)` / `AddAsync` / `AnyAsync(spec)`
- 仓储接口放在 **Domain 层**，实现放 **Infrastructure**——依赖倒置正确
- `IUnitOfWork` 暴露 `SaveChangesAsync`——但实现就是 `DbContext`（注释也说了）

⚠️ **可改进**：

1. **`IRepository<T, TId>` 接口与 `ISpecification<T>` / `Specification<T>` 类型不一致**  
   接口里 `FirstOrDefaultAsync(Specification<T> spec, ...)` 用的是 `Specification<T>` 抽象类，但 EfSpecificationEvaluator 接受 `ISpecification<T>` 接口。要统一。

2. **`IOrderRepository.GetByCustomerAsync` 是专属方法**  
   当前 `OrderQueries` 直接调它，绕开了 Specification。建议加一个 `OrderByCustomerSpec : Specification<Order>` 替代。

3. **没有 `CountAsync` / `PagedResult` 方法**  
   `EfRepositoryExtensions.ToPagedResultAsync` 是扩展方法，但没暴露在 `IRepository` 上。

4. **没有 `Update` / `Delete` 方法**  
   EF Core 习惯是 DbContext 直接 `Update()`，仓储是否需要 `Update` 历来有争议。但若要"领域层定义接口"，接口完整些更好。

5. **`Repository<,>.FirstOrDefaultAsync(spec)` 直接 `.Where(spec.ToExpression())`**  
   没用 `EfSpecificationEvaluator`——意味着拿不到 `Include` / `AsNoTracking` / `TagWith` 等能力。

### 8.4 改进建议 + 代码示例

**示例：仓储统一 `ISpecification<T>`**

```csharp
public interface IRepository<TAggregate, in TId>
    where TAggregate : AggregateRoot<TId>
    where TId : notnull
{
    Task<TAggregate?> GetByIdAsync(TId id, CancellationToken ct = default);

    Task<TAggregate?> FirstOrDefaultAsync(ISpecification<TAggregate> spec, CancellationToken ct = default);
    Task<IReadOnlyList<TAggregate>> ListAsync(ISpecification<TAggregate> spec, CancellationToken ct = default);
    Task<int> CountAsync(ISpecification<TAggregate> spec, CancellationToken ct = default);
    Task<PagedResult<TAggregate>> ListPagedAsync(ISpecification<TAggregate> spec, int page, int pageSize, CancellationToken ct = default);
    Task<bool> AnyAsync(ISpecification<TAggregate> spec, CancellationToken ct = default);

    Task AddAsync(TAggregate aggregate, CancellationToken ct = default);

    IUnitOfWork UnitOfWork { get; }
}

// 实现走 EfSpecificationEvaluator
public async Task<IReadOnlyList<TAggregate>> ListAsync(ISpecification<TAggregate> spec, CancellationToken ct = default)
{
    var query = EfSpecificationEvaluator.Instance.GetQuery(DbSet.AsQueryable(), spec);
    return await query.ToListAsync(ct);
}
```

**示例：专属仓储（仍然走 Specification）**

```csharp
public interface IOrderRepository : IRepository<Order, OrderId>
{
    // 不再写 GetByCustomerAsync，而是用 OrderByCustomerSpec
}

// Handler 调用
var spec = new OrderByCustomerSpec(customerId, page, pageSize);
var orders = await _orderRepository.ListPagedAsync(spec, page, pageSize, ct);
```

---

## 9. 防腐层（Anti-Corruption Layer）

### 9.1 最佳实践

Eric Evans 在蓝皮书里把 ACL 定义为"在不同子系统间转换模型的层"。其作用：**让外部模型的不洁不会污染我们的领域**。

**ACL 三件套**：
- **Facade（外观）**：对内暴露干净的领域接口
- **Adapter（适配器）**：对外部系统做协议/技术适配（HTTP/MQ/DB/...)
- **Translator（翻译器）**：把外部模型字段映射到本地上下文

**典型场景**：
1. 集成遗留 ERP / 老数据库
2. 接入第三方 SaaS（Stripe / 物流 / 短信）
3. 跨 Bounded Context 整合（上游已固定，下游不能改）
4. Strangler Fig 迁移（同时跑新旧两套，逐步替换）

### 9.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **直接把外部 DTO 传到 Domain** | 领域层 `using Stripe;` | 领域被外部污染；升级时炸 |
| **ACL 只翻译数据不校验语义** | 字段翻译完就返回 | 上游字段含义改了没发现 |
| **ACL 在 Domain 层实现** | 翻译逻辑写在 Aggregate 内 | 污染领域；外部 IO 进入 Domain |
| **没有 Facade** | 应用层直接调 Adapter | Application 层需要知道外部细节 |
| **翻译过度** | 把上游 100 字段全翻译过来 | 维护成本高；上游改字段全要改 |

### 9.3 DDDJNet 当前实现评估

❌ **当前没有显式 ACL**：
- 没有 `IAcl` / `IAclTranslator` / `IAclAdapter` 抽象
- 集成事件消费没有"翻译"步骤（消费端拿到的可能直接是外部 DTO）

⚠️ **可改进**：

DDDJNet 当前以"单 BC 单服务"为主，ACL 不是核心。但若未来接入第三方支付、物流等外部服务，建议提供 ACL 基类模板。

### 9.4 改进建议 + 代码示例

**示例：ACL 三件套基类**

```csharp
// 1. Facade：领域看到的接口（Domain 层定义）
public interface IPaymentAcl
{
    Task<Result<PaymentReceipt>> ChargeAsync(ChargeRequest request, CancellationToken ct);
}

// 2. Adapter：实际调用外部 API（Infrastructure 层实现）
public interface IPaymentGatewayAdapter
{
    Task<ExternalPaymentResponse> CreatePaymentIntentAsync(ExternalChargeRequest req, CancellationToken ct);
}

// 3. Translator：把 External DTO → Domain VO
public interface IAclTranslator<TSource, TTarget>
{
    TTarget Translate(TSource source);
}

// ACL 门面实现
public class StripeAcl(
    IPaymentGatewayAdapter adapter,
    IAclTranslator<ExternalPaymentResponse, PaymentReceipt> translator,
    ILogger<StripeAcl> logger) : IPaymentAcl
{
    public async Task<Result<PaymentReceipt>> ChargeAsync(ChargeRequest request, CancellationToken ct)
    {
        try
        {
            var externalReq = new ExternalChargeRequest(
                AmountInCents: (long)(request.Amount.Amount * 100),
                Currency: request.Amount.Currency.ToLowerInvariant(),
                CustomerId: request.CustomerId.Value,
                Metadata: new() { ["orderId"] = request.OrderId.ToString() });

            var raw = await adapter.CreatePaymentIntentAsync(externalReq, ct);
            var receipt = translator.Translate(raw);

            return receipt.Status == PaymentStatus.Completed
                ? Result.Success(receipt)
                : Error.Conflict("payment.failed", receipt.FailureReason);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Stripe ACL 调用失败");
            return Error.Conflict("payment.unavailable", "支付服务暂时不可用");
        }
    }
}

// Translator 示例
public class StripeResponseTranslator : IAclTranslator<ExternalPaymentResponse, PaymentReceipt>
{
    public PaymentReceipt Translate(ExternalPaymentResponse src) => new(
        ExternalId: src.Id,
        Status: src.Status switch
        {
            "succeeded" => PaymentStatus.Completed,
            "requires_payment_method" or "processing" => PaymentStatus.Pending,
            "canceled" => PaymentStatus.Cancelled,
            _ => PaymentStatus.Failed
        },
        FailureReason: src.LastPaymentError?.Message);
}
```

**示例：领域层定义 Facade 接口，Infrastructure 层实现，Application 层只用 Facade**

```csharp
// DDDJNet.Domain/Ordering/Payments/IPaymentAcl.cs
public interface IPaymentAcl
{
    Task<Result<PaymentReceipt>> ChargeAsync(ChargeRequest request, CancellationToken ct);
}

// DDDJNet.Infrastructure/Integration/Stripe/StripeAcl.cs
public class StripeAcl : IPaymentAcl { ... }
```

---

## 10. 限界上下文（Bounded Context）

### 10.1 最佳实践

**Eric Evans 的定义**：
> *"A bounded context is an operational definition of where a particular model is well-defined and applicable. Typically a sub-system, or the work owned by a particular team."*

**核心要点**：
- **每个 BC 拥有自己的 Ubiquitous Language**（同一词汇在不同 BC 含义可能不同）
- **BC 是模型边界 + 团队边界 + 技术边界的统一**
- **"Customer" 在 Sales BC ≠ Customer 在 Billing BC**
- **DDD 不要求一个 BC = 一个服务**，但**一个微服务通常对应一个 BC**（也有 Shared Kernel 跨 BC）

**Context Mapping 7 种关系**（Eric Evans）：

| 关系 | 上游 / 下游 | 典型场景 |
|------|------------|----------|
| **Partnership（合作）** | 双向 | 团队成功或失败绑定；高度同步 |
| **Shared Kernel（共享内核）** | 双向 | 两个 BC 共享一部分模型（谨慎） |
| **Customer-Supplier（客户-供应商）** | 上游有动力支持下游 | 上游把下游当甲方 |
| **Conformist（跟随者）** | 上游无动力支持 | 下游完全跟随上游模型 |
| **Anti-Corruption Layer（防腐层）** | 上游不可控 | 下游通过 ACL 保护自己 |
| **Open Host Service（开放主机）** | 上游是公用服务 | 暴露稳定协议 |
| **Published Language（发布语言）** | 通常配合 OHS | 用 Schema 定义交换格式 |
| **Separate Ways（分离之路）** | 无关联 | 不集成 |

### 10.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **大泥团 BC** | 一个 BC 包含 Sales + Billing + Shipping | 模型语义混乱；团队协作障碍 |
| **按技术层划分 BC** | UI-Service / Business-Service / Data-Service | 背离 DDD 本意；类似 3-tier 翻版 |
| **BC 之间直接共享 Entity** | 订单 BC 引用 Customer BC 的 `Customer` 实体 | 跨 BC 引用应当是 ID + ACL |
| **过早拆分 BC** | 只有 3 个团队就拆 6 个服务 | 分布式单体 |
| **缺少 Context Map** | 团队不知道 BC 间怎么协作 | 集成靠"问老员工" |
| **Ubiquitous Language 缺失** | 业务说"商品"，开发叫"SKU"，运营叫"SPU" | 沟通成本暴涨 |

### 10.3 DDDJNet 当前实现评估

✅ **已做到**：
- 项目结构按 BC 划分：`Ordering/` `Coupons/` `Inventory/`
- 每个 BC 内部有自己的 Domain Model（`Order`/`Coupon`/`InventoryItem`）
- 跨 BC 引用用 ID（`Order` 持 `CustomerId`、InventoryItem 持裸 `Guid ProductId`）
- 集成事件命名清晰（`OrderPlacedIntegrationEvent` 等）
- 有 Shared 部分（`DDDJNet.Shared/`）放 `Result`/`Specification`/`Money`——但应警惕 Shared Kernel 过度膨胀

⚠️ **可改进**：

1. **没有显式的 Context Map 文档**  
   `docs/` 里有 `ARCHITECTURE.md` / `MICROSERVICES.md` 但没看到 Context Map 章节。

2. **BC 间的集成关系靠事件名猜测**  
   建议加 `docs/context-map.md` 显式画出：
   - Ordering → Inventory：`OrderPlacedIntegrationEvent` → 库存预占
   - Ordering → Coupons：`OrderPlacedIntegrationEvent` → 优惠券核销
   - etc.

3. **`InventoryItem.ProductId` 是裸 `Guid`**  
   而 `Order` 里的 `ProductId` 是强类型 ID。Shared Kernel 不一致。

4. **`DDDJNet.Shared` 已成 Shared Kernel**  
   警惕膨胀：`Result`、`Maybe`、`Guard` 这些是工具，应放 `DDDJNet.SharedKernel/BuildingBlocks/`；业务相关的（如 `OrderStatus`）不要放共享层。

5. **没有 Bounded Context 入口**  
   没有 `IDomainModule` / `IDDDJNetModule` 类似 ABP 的模块契约。

### 10.4 改进建议 + 代码示例

**示例：显式 Context Map 文档（`docs/context-map.md`）**

```markdown
# DDDJNet Context Map

| 上游 | 下游 | 关系 | 集成方式 |
|------|------|------|----------|
| Ordering | Inventory | Customer-Supplier | OrderPlacedIntegrationEvent → 库存预占 |
| Ordering | Coupons | Customer-Supplier | OrderCompletedIntegrationEvent → 优惠券核销 |
| Inventory | Ordering | Open Host Service | GET /api/inventory/{sku} (OHS + Published Language) |
| Coupons | (无外部集成) | Separate Ways | 暂未发现跨 BC 协作需求 |
```

**示例：BC 模块接口**

```csharp
public interface IDDDJNetModule
{
    string Name { get; }
    void Register(IServiceCollection services, IConfiguration config);
    void Configure(IApplicationBuilder app, IHostEnvironment env);
}

public class OrderingModule : IDDDJNetModule
{
    public string Name => "Ordering";
    public void Register(IServiceCollection s, IConfiguration c)
    {
        s.AddScoped<IOrderRepository, OrderRepository>();
        // ...
    }
    public void Configure(IApplicationBuilder a, IHostEnvironment e) { }
}
```

**示例：`ProductId` 强类型化（替换裸 Guid）**

```csharp
// 跨 BC 共享的 ProductId 应在 Shared Kernel
[StronglyTypedId(Template.Guid)]
public partial struct ProductId { }
```

---

## 11. Event Storming（事件风暴）

### 11.1 最佳实践

**Alberto Brandolini 2012 年提出**。是一种"以领域事件为核心的协作建模工作坊"。

**颜色便签约定**（Brandolini 原始）：

| 颜色 | 代表 | 示例 |
|------|------|------|
| 🟠 橙色 | 领域事件（Domain Event） | "Order Placed"、"Payment Received" |
| 🔵 蓝色 | 命令（Command） | "Place Order"、"Capture Payment" |
| 🟡 黄色 | 角色/参与者（Actor） | "Customer"、"System" |
| 🟨 浅黄 | 聚合（Aggregate） | "Order"、"Inventory" |
| 🟪 淡紫 | 策略/反应（Policy） | "When X then Y" |
| 🟢 绿色 | 读模型（Read Model） | "Available Stock" |
| 🩷 粉色 | 热点/风险（Hotspot） | "争议点"、"未知" |
| 🟥 大红 | 外部系统（External System） | "Payment Gateway" |

**三种粒度**（Brandolini 区分）：

| 粒度 | 时长 | 目标 | 参与者 |
|------|------|------|--------|
| **Big Picture** | 2-4 小时 | 整体业务全景 + 限界上下文 | 6-10 人，全员 |
| **Process Modeling** | 1-2 小时 | 单一端到端流程 | 3-5 人 |
| **Design Level / Software Design** | 1-3 小时 | 单 BC 内部聚合、命令、策略 | 3-6 人，技术为主 |

**Big Picture 标准流程**（IBM / 社区共识）：

1. **混沌探索（30 min）**：所有人同时把"过去时"事件写在橙色便签贴墙上
2. **强制时间线（20 min）**：从左到右排序、合并重复、暴露空缺
3. **识别热点（15 min）**：粉色便签标出"不清楚 / 争议 / 风险"区
4. **加命令与角色（20 min）**：每个事件前贴蓝色"什么触发了它"+ 黄色"谁发起的"
5. **识别聚合（20 min）**：浅黄便签把相关事件+命令圈在一起
6. **识别限界上下文（15 min）**：在聚合群周围画边界
7. **Insight Storming（30 min）**：针对热点进一步提问

### 11.2 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **只有开发参加** | 缺少业务/产品/QA | 错过真实业务知识 |
| **上来就讨论"系统怎么做"** | 跳过事件发现直接谈 API | 偏离目的 |
| **事件命名不"过去时"** | "Place Order" 而不是 "Order Placed" | 失去时间锚点 |
| **会议室太小** | 便签贴不下 | 限制思路 |
| **追求"完美流程"** | 第一遍就要无错 | 失去"先广后深"的价值 |
| **没有 Follow-up** | 工作坊结束无产物 | 知识流失 |
| **过度使用 Design Level** | 一上来就做 Design Level | 错失战略视角 |

### 11.3 DDDJNet 当前实现评估

❌ **当前没有 Event Storming 工作坊产物**：
- `docs/` 目录有 `TUTORIAL.md` `GETTING-STARTED.md`，但未见 `event-storming-output.md` 或 `domain-story.md`

⚠️ **可改进**：

DDDJNet 作为一个"基于 DDD 的参考项目"，应该把"如何从零发现领域"展示出来。建议在 `docs/` 加：

1. **`docs/event-storming/ordering.md`**：Ordering BC 的 Big Picture 产出
2. **`docs/event-storming/inventory.md`**：Inventory BC 的产出
3. **`docs/context-map.md`**：从 ES 工作坊直接衍生的 Context Map
4. **`docs/bounded-contexts.md`**：每个 BC 的战略描述

### 11.4 改进建议 + 代码示例

**示例：Ordering BC 的 Event Storming 产出文档（Markdown 模板）**

```markdown
# Ordering BC — Event Storming 产出

## 1. Big Picture 事件时间线

🟠 OrderPlaced → 🟠 OrderPaid → 🟠 OrderShipped → 🟠 OrderCompleted
                                 ↓ (任意阶段)
                              🟠 OrderCancelled

## 2. 命令与角色

- 🟠 OrderPlaced ← 🔵 PlaceOrder ← 🟡 Customer
- 🟠 OrderPaid ← 🔵 CapturePayment ← 🟡 PaymentGateway
- 🟠 OrderShipped ← 🔵 ShipOrder ← 🟡 WarehouseSystem
- 🟠 OrderCompleted ← 🔵 ConfirmDelivery ← 🟡 Customer
- 🟠 OrderCancelled ← 🔵 CancelOrder ← 🟡 Customer (or System timeout)

## 3. 策略（Policy）

- 🟪 When OrderPlaced then ReserveStock
- 🟪 When PaymentFailed then CancelOrder
- 🟪 When StockLow then NotifyOperations

## 4. 聚合

- 🟨 Order 聚合：{Place, Pay, Ship, Complete, Cancel}
- 🟨 OrderLine 实体：{Sku, Qty, UnitPrice}
- 🟨 Money 值对象
- 🟨 Address 值对象

## 5. 限界上下文

`Ordering` BC = 订单生命周期管理

## 6. 跨 BC 集成点

- 🟥 Inventory BC：OrderPlaced → 库存预占
- 🟥 Coupons BC：OrderPlaced → 优惠券锁单
```

**示例：反向 Event Storming（用 AI Agent 分析遗留代码）**

> 这是新兴实践：让 LLM Agent 读 Git 历史 / 代码，反向产出 Event Storming 风格的"事件列表"。

```
Prompt 模板（伪代码）：
1. 扫描 src/ 下所有 *.cs，找出所有 RaiseDomainEvent / AddDomainEvent 调用
2. 把每个事件归类为"过去时"命名
3. 按时间顺序排成 timeline
4. 找出热点（事件数量 > 5 的方法 = 复杂业务）
5. 输出 Markdown 格式的事件风暴图
```

---

## 12. Domain / Application / Infrastructure Service

### 12.1 最佳实践

这是 DDD 里最常被搞混的概念。三个 Service 看似都叫"服务"，但职责完全不同：

### 12.1.1 Domain Service（领域服务）

> "When a significant process or transformation in the domain is not a natural responsibility of an Entity or Value Object, add an operation to the model as a standalone interface declared as a Service."  
> —— Eric Evans

**特征**：
- **操作领域对象**（输入输出都是领域概念）
- **不属于任何 Entity / Value Object**（单一实体做不到 / 跨实体协调）
- **无状态**
- **承载**Ubiquitous Language** 中的动词**：`TransferService.Transfer(from, to, amount)`

**示例**：`OrderPricingService`（计算折扣 + 税费的领域服务，因为涉及 Order/Discount/TaxRule 三个聚合）

**DDD 提醒**：领域服务是"必要之恶"。DDD 推崇 Rich Domain Model——大多数业务逻辑应放进聚合根业务方法。领域服务只用于：
1. 跨聚合协调
2. 涉及外部资源（仍然通过接口注入）

### 12.1.2 Application Service（应用服务）

**特征**：
- **用例编排**（orchestration）：组合领域对象完成 UseCase
- **不包含业务规则**（只编排，不决策）
- **管事务**：`@Transactional` / `IUnitOfWork.SaveChangesAsync()`
- **管安全**：`@PreAuthorize` / ClaimsPrincipal 检查
- **管集成事件发布**（保存后触发）
- **输入通常是 DTO / Command**，**输出是 DTO / Result<T>**

**示例**：`CreateOrderHandler`（DDDJNet 的当前实现）
- 输入：`CreateOrderCommand`
- 编排：查产品 → 扣库存 → 创建订单 → 保存
- 输出：`Result<OrderDto>`

### 12.1.3 Infrastructure Service（基础设施服务）

**特征**：
- **技术关注点**：发邮件、写文件、调用 HTTP / MQ、读 DB
- **不包含业务逻辑**（只是技术实现）
- **通常在 Infrastructure 层**
- **跨切关注点**：日志、缓存、配置中心、Telemetry

**示例**：
- `SmtpEmailSender`（实现 `IEmailSender` 接口）
- `StripePaymentGateway`（实现 `IPaymentGateway` 接口）
- `RabbitMqMessageBus`（实现 `IMessageBus` 接口）

### 12.2 三者对比表

| 维度 | Domain Service | Application Service | Infrastructure Service |
|------|----------------|---------------------|------------------------|
| **位置** | Domain 层 | Application 层 | Infrastructure 层 |
| **输入** | 领域对象 | Command / DTO | 技术参数（string URL 等） |
| **输出** | 领域对象 / 领域事件 | DTO / Result | 技术结果 / void |
| **业务规则** | ✅ 是 | ❌ 否 | ❌ 否 |
| **事务管理** | ❌ 否 | ✅ 是 | ❌ 否 |
| **依赖** | Repository 接口 | Repository、DomainService、ACL | 所有外部 IO |
| **典型命名** | `OrderPricingService` | `CreateOrderHandler` | `SmtpEmailSender` |

### 12.3 常见反模式

| 反模式 | 症状 | 危害 |
|--------|------|------|
| **贫血模型 + God Service** | Domain Service 2000 行 | 业务逻辑全部外移到 Service，Entity 沦为 DTO |
| **Application Service 写业务规则** | "if order.Total > 1000 then discount" 在 Handler | 跨 UseCase 难以复用 |
| **Domain Service 调 HTTP** | `OrderPricingService` 里 `await _http.GetAsync()` | Domain 层依赖外部 IO |
| **Infrastructure Service 调 Domain** | `SmtpEmailSender` 引用 `Order` | 依赖倒置反向 |
| **Application Service = Controller** | Application Service 直接读 Request.QueryString | 越层；测试困难 |
| **Domain Service 当工具类** | `DateTimeProvider` 当 Domain Service | Domain Service 应只承载业务逻辑 |

### 12.4 DDDJNet 当前实现评估

✅ **已做到**：
- Application 层全是 MediatR Handler（典型的 Application Service）
- Domain 层没有 Service 类——所有业务逻辑在 Aggregate 内
- Infrastructure 层有 `OutboxProcessor` / `IIntegrationEventPublisher` 等

⚠️ **可改进**：

1. **没有任何 Domain Service**  
   报告 `DDDJNet-Framework-Research-Report` 也指出这点。如果业务复杂度增加，需要有 `OrderPricingService` 等领域服务时，应明确"放在 Domain 层"。

2. **Application Service 缺少"安全 / 权限" 层**  
   `CreateOrderHandler` 没有检查 `request.CustomerId == currentUser.Id`——这是安全漏洞。

3. **Infrastructure Service 缺少显式接口定义**  
   `IIntegrationEventPublisher` 有了，但 `IEmailSender` / `ISmsSender` 等没看到（应该有模板，方便业务方注入）。

4. **Application Service 跨层引用了 Entity**  
   `_customerRepository.GetByIdAsync(CustomerId.From(...))`——这里 `Customer` 实体被传到了 Application 层。应用层应只接收/返回 DTO。

5. **缺少"Application Service 模板"**  
   业务方写 Handler 时不知道标准是什么，建议在 `docs/` 加 "Writing Application Services" 指南。

### 12.5 改进建议 + 代码示例

**示例：Domain Service 模板（DDDJNet 新增）**

```csharp
// DDDJNet.Domain/Ordering/Services/IOrderPricingService.cs
public interface IOrderPricingService
{
    Money CalculateOrderTotal(Order order, Discount? discount = null);
    Money CalculateTax(Money subtotal, Address shippingAddress);
}

// DDDJNet.Domain/Ordering/Services/OrderPricingService.cs
public class OrderPricingService(
    ITaxPolicy taxPolicy,
    IDiscountRepository discounts) : IOrderPricingService
{
    public Money CalculateOrderTotal(Order order, Discount? discount = null)
    {
        // 这是 Domain 业务逻辑（涉及 Order、Discount、TaxPolicy 三个聚合）
        var subtotal = order.TotalAmount;
        var discountAmount = discount?.ApplyTo(subtotal) ?? Money.Zero(subtotal.Currency);
        var afterDiscount = subtotal.Subtract(discountAmount);
        var tax = CalculateTax(afterDiscount, order.ShippingAddress);
        return afterDiscount.Add(tax);
    }

    public Money CalculateTax(Money subtotal, Address address) =>
        taxPolicy.Calculate(subtotal, address.Region);
}
```

**示例：Application Service 加安全检查 + 显式事务**

```csharp
public sealed class CreateOrderHandler(
    IOrderRepository orders,
    ICustomerRepository customers,
    IProductRepository products,
    ICurrentUser currentUser,            // 新增：当前用户
    IUnitOfWork uow) : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(CreateOrderCommand cmd, CancellationToken ct)
    {
        // 1. 安全：只能给自己下单
        if (cmd.CustomerId != currentUser.CustomerId)
            return Error.Forbidden("order.not_own_customer", "只能为自己下单");

        // 2. 编排：加载 → 校验 → 扣库存 → 创建
        // ... 业务编排 ...

        // 3. 显式事务
        await using var tx = await uow.BeginTransactionAsync(ct);
        try
        {
            await orders.AddAsync(order, ct);
            await uow.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }

        return order.Adapt<OrderDto>();
    }
}
```

**示例：Infrastructure Service 模板**

```csharp
// DDDJNet.Infrastructure/Notifications/SmtpEmailSender.cs
public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
}

public class SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger) : IEmailSender
{
    public async Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        using var client = new SmtpClient(options.Value.Host, options.Value.Port);
        await client.SendMailAsync(options.Value.From, to, subject, body, ct);
        logger.LogInformation("📧 邮件已发送：{To} {Subject}", to, subject);
    }
}
```

---

## 13. DDDJNet 综合改造清单

> 按优先级排列，每项给出"做什么 / 为什么 / 风险"。

### P0（高优先级 - 安全/正确性）

| # | 改造项 | 当前 | 目标 | 风险 |
|---|--------|------|------|------|
| 1 | **Outbox 加 `FOR UPDATE SKIP LOCKED`** | `ToListAsync()` 多实例可能重复拉 | 数据库层抢占锁 | 中（需测试并发） |
| 2 | **OutboxMessage 加 `CorrelationId`/`CausationId`** | 缺字段 | 分布式追踪不断链 | 低 |
| 3 | **聚合根加 `Version` 乐观并发令牌** | 未实现 | 防止并发覆盖 | 中（需 EF Core 配置） |
| 4 | **Application Service 加安全检查** | 缺 | 防止越权 | 低 |
| 5 | **集成事件加 `SourceService`/`Version`** | 缺 | 跨服务升级兼容 | 低 |

### P1（中优先级 - 工程质量）

| # | 改造项 | 当前 | 目标 |
|---|--------|------|------|
| 6 | **ID 改 UUID v7** | 用 `Guid.NewGuid()` (v4) | `Guid.CreateVersion7()` 享时间序 |
| 7 | **值对象改 `readonly record struct`** | `class Money` | struct 栈分配 |
| 8 | **Specification 接口统一** | `ISpecification` 与 `Specification` 分离 | 都用 `ISpecification<T>` |
| 9 | **EfSpecificationEvaluator 补 Include 评估器** | 缺 | 支持 `Include(o => o.Lines)` |
| 10 | **`OrderQueries` 改用 Specification** | 走专属方法 `GetByCustomerAsync` | 走 `OrderByCustomerSpec` |
| 11 | **规约组合改 ExpressionVisitor 优化** | `Expression.Invoke` | 内联 lambda |
| 12 | **死信表实现** | 仅注释"移到死信表" | 真实 DeadLetterOutboxMessage 表 |
| 13 | **Domain → Integration 显式映射** | 靠 `OfType<IIntegrationEvent>` | `IIntegrationEventMapper<TDomain, TIntegration>` |
| 14 | **`IOrderRepository` 移除专属方法** | 有 `GetByCustomerAsync` | 用 Specification 替代 |

### P2（低优先级 - 战略层）

| # | 改造项 | 当前 | 目标 |
|---|--------|------|------|
| 15 | **加 `docs/context-map.md`** | 缺 | 显式画 BC 关系 |
| 16 | **加 Event Storming 产出文档** | 缺 | 把"如何发现领域"展示给读者 |
| 17 | **加 `IDDDJNetModule` 模块契约** | 缺 | 显式 BC 入口 |
| 18 | **加 ACL 基类模板** | 缺 | 第三方集成参考 |
| 19 | **加 Domain Service 模板与示例** | 缺 | 跨聚合业务落地 |
| 20 | **`ProductId` 强类型化（跨 BC 共享）** | Inventory 持裸 Guid | 强类型 `ProductId` 在 SharedKernel |
| 21 | **MediatR 评估迁移到 Wolverine** | MediatR v12 | Wolverine（MIT、~70× 性能、内建 Outbox） |
| 22 | **加 `PagedResult` 到 `IRepository` 接口** | 当前是扩展方法 | 仓储契约完整 |
| 23 | **加 `IEmailSender` / `ISmsSender` 等 Infrastructure 模板** | 缺 | 业务方注入 |
| 24 | **加"Writing Application Services" 开发指南** | 缺 | 团队规范 |

### P3（远期 - 架构演进）

| # | 改造项 | 当前 | 目标 |
|---|--------|------|------|
| 25 | **Event Sourcing 调研** | 当前 state-based | 引入 Marten 做 ES（按聚合分） |
| 26 | **CQRS 读模型分离** | 读写同库 | 引入 ReadDbContext 走只读副本 |
| 27 | **Saga 状态机抽象** | 无 | 业务方继承 `Saga<TState>` |
| 28 | **Saga 状态可视化** | 无 | 集成 Temporal UI 或自研 Dashboard |

---

## 14. 参考资料

### 经典著作

- Eric Evans《Domain-Driven Design: Tackling Complexity in the Heart of Software》(2003)
- Vaughn Vernon《Implementing Domain-Driven Design》(2013)
- Vaughn Vernon《Domain-Driven Design Distilled》(2016)
- Vladimir Khorikov《Functional C#》(2019)
- 张逸《解构领域驱动设计》(人民邮电出版社, 2021) — 国内最系统的 DDD 中文著作，提出"DDD 统一过程"（DDDUP）
- 汤雪灏、张逸 等《领域驱动设计实践》

### 官方文档

- [Microsoft Azure Architecture Center - Saga Pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/saga)
- [Microsoft .NET Architecture - EF Core Infrastructure](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implementation-entity-framework-core)
- [Microsoft .NET Architecture - Domain Events](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation)
- [AWS Prescriptive Guidance - Distributed Saga](https://docs.aws.amazon.com/prescriptive-guidance/latest/cloud-design-patterns/saga-pattern.html)
- [Google Cloud Architecture - Anti-Corruption Layer](https://cloud.google.com/architecture/devops/devops-tech-continuous-integration)

### 开源项目

- [ardalis/Specification](https://github.com/ardalis/Specification) — Specification 模式参考实现
- [ardalis/SmartEnum](https://github.com/ardalis/SmartEnum) — 智能枚举
- [Vogen](https://github.com/SteveDunn/Vogen) — 强类型 ID / 值对象
- [Marten](https://github.com/JasperFx/marten) — Event Store + Document DB
- [Wolverine](https://github.com/JasperFx/wolverine) — CQRS + Outbox + Saga
- [MassTransit](https://github.com/MassTransit/MassTransit) — 分布式消息 + Saga
- [ContextMapper](https://contextmapper.org/) — Context Map 建模工具
- [eShopOnContainers](https://github.com/dotnet-architecture/eShopOnContainers) — Microsoft 微服务参考
- [eShop](https://github.com/dotnet/eShop) — 基于 Aspire 的新版参考

### 关键博客与社区

- [archi-lab.io - Aggregate Design Rules (Vernon)](https://www.archi-lab.io/infopages/ddd/aggregate-design-rules-vernon.html)
- [Alberto Brandolini - Introducing Event Storming](http://ziobrando.blogspot.com/2013/11/introducing-event-storming.html)
- [IBM Cloud Architecture - Event Storming](https://ibm-cloud-architecture.github.io/refarch-eda/methodology/event-storming/)
- [Khalil Stemmler - Domain-Driven Design](https://khalilstemmler.com/articles/domain-driven-design-intro/)
- [DDD Practitioners - Anti-Corruption Layer](https://ddd-practitioners.com/home/glossary/bounded-context/bounded-context-relationship/anticorruption-layer/)
- [OpenGroup - DDD Strategic Patterns](https://digital-portfolio.opengroup.org/oaa-standard/latest/part2-building-blocks/DDD-strategic-patterns.html)
- 张逸 GitChat / 慕课网《领域驱动设计》系列课程
- 思特沃克（ThoughtWorks）"领域驱动设计中国峰会"历届演讲

### 张逸老师相关资料

- [《解构领域驱动设计》豆瓣页面](https://book.douban.com/subject/35434932/) — 系统化讲解 DDD + 菱形对称架构
- 张逸"领域驱动设计统一过程"（DDDUP）：全局分析 → 架构映射 → 领域建模 三阶段
- 张逸"服务驱动设计"：把 TDD 与 DDD 整合，让设计可推导验证

### DDDJNet 项目内已有报告

- `/workspace/docs/DDDJNet-Framework-Research-Report.md` — 框架选型调研
- `/workspace/dddjnet-tactical-patterns-report-2026.md` — 战术模式与 .NET 生态综述
- `/workspace/dotnet10-aspire-research-report.md` — Aspire 集成
- `/workspace/research_dotnet10.md` — .NET 10 新特性

---

**报告结束**。本报告综合 Eric Evans / Vaughn Vernon / 张逸 / Microsoft / ardalis / IBM 等权威资料，对 DDDJNet 当前实现的 12 个 DDD 主题进行了评估，并给出 P0-P3 优先级改造清单与可执行代码示例。DDDJNet 在聚合根、值对象、Outbox、Specification、Repository 等核心战术模式上已具备良好基础；下一阶段重点是**战略层补全**（Context Map 文档、Event Storming 产出、BC 模块化）+ **工程质量优化**（UUID v7、Specification 接口统一、并发令牌、追踪字段）。
