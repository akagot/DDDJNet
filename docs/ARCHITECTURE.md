<div align="center">

# 📐 DDDJNet 架构详解

> 读懂这篇，你就掌握了 DDDJNet 的全部设计哲学。
>
> 本文档面向中高级 .NET 架构师、DDD 实践者与微服务设计者。
> 内容覆盖设计哲学、洋葱分层、DDD 战术模式、CQRS、Outbox、Aspire 编排、Polly 韧性、可观测性以及现代 .NET 10 特性落地。

</div>

---

## 目录

1. [设计哲学](#一设计哲学)
2. [分层架构：洋葱模型](#二分层架构洋葱模型)
3. [DDD 战术模式全解](#三ddd-战术模式全解)
4. [CQRS 模式](#四cqrs-模式)
5. [Outbox 模式](#五outbox-模式)
6. [微服务编排：.NET Aspire + YARP + Saga](#六微服务编排net-aspire--yarp--saga)
7. [可观测性](#七可观测性)
8. [弹性与韧性：Polly v8](#八弹性与韧性polly-v8)
9. [测试策略](#九测试策略)
10. [现代 .NET 10 特性应用](#十现代-net-10-特性应用)
11. [最佳实践与陷阱规避](#十一最佳实践与陷阱规避)
12. [总结](#十二总结)

---

## 一、设计哲学

DDDJNet 不是把一堆热门库拼起来的脚手架，而是一套**有清晰设计哲学**的工程范式。
我们用五句话定义它的精神内核：

> **DDD 优先 · 显式优于隐式 · 依赖倒置 · 充血模型 · Result 模式**

### 1.1 DDD 优先（Domain-First）

业务代码不是 SQL、不是 DTO、不是 Controller。**业务代码是聚合根在保护自己的不变量。**
所有技术框架（EF Core、MediatR/Wolverine、Redis、Polly）都是为领域服务的"可替换实现"。

> **TODO**：在新增任何模块之前，先在 Domain 层画聚合边界图（`Aggregate.png`），再开始写代码。

### 1.2 显式优于隐式（Explicit over Implicit）

- 不要用 `public setter`，要写"表达意图"的方法（`Order.MarkAsPaid()` 而非 `order.Status = OrderStatus.Paid`）。
- 不要用"魔法字符串"，要用智能枚举（`OrderStatus.Pending` 而非 `"pending"`）。
- 不要吞异常，要返回 `Result<T>` 让调用者明确知道失败原因。
- 不要用 `Guid` 满天飞，要用强类型 Id（`OrderId`、`CustomerId`）。

> **Example**：下面的对比展示了为什么"显式"更安全。

```csharp
// 隐式写法：编译过，运行炸
public Guid CustomerId { get; set; }
public Guid OrderId { get; set; }

void CancelOrder(Guid orderId) {
    var customer = _db.Customers.Find(orderId);   // Bug：orderId 当 customerId 用了
}

// 显式写法：编译就报错
public readonly record struct CustomerId(Guid Value);
public readonly record struct OrderId(Guid Value);

void CancelOrder(OrderId orderId) {
    var customer = _db.Customers.Find(orderId);   // ❌ 编译错误：类型不匹配
}
```

### 1.3 依赖倒置（Dependency Inversion）

`Domain` 层不引用 `Infrastructure` 层；`Infrastructure` 层**实现** `Domain` 层定义的接口。
这是 SOLID 中的 D，也是 DDD 工程化的"铁律"。

> **Best Practice**：用 `NetArchTest` 在 CI 中**断言**"Domain 不引用 EF Core"——把规则写进自动化。

### 1.4 充血模型（Rich Domain Model）

实体不是"数据袋子"。聚合根拥有**业务行为 + 业务规则**。

```csharp
public sealed class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = [];

    public Result AddItem(Sku sku, int qty, Money unitPrice)
    {
        // 业务规则写在领域里，而不是散落在 Service / Controller
        if (Status is OrderStatus.Cancelled)
            return Error.Conflict("order.cancelled", "已取消的订单不能添加商品");

        if (qty <= 0)
            return Error.Validation("order.qty_invalid", "数量必须为正数");

        _items.Add(new OrderItem(sku, qty, unitPrice));
        RaiseDomainEvent(new OrderItemAddedEvent(Id, sku, qty));
        return Result.Success();
    }
}
```

> **TODO**：每个新写的方法，先问一句"这条规则归领域管还是归 Service 管？"

### 1.5 Result 模式（Railway-Oriented Programming）

业务失败**不是异常**。异常表示"程序员的错误"（如 NPE），而业务失败（如"库存不足"）应当作为一等公民显式传递。

> **Example**：

```csharp
// ❌ 用异常表达业务失败（昂贵、不可预测）
throw new InsufficientStockException(sku, requested, available);

// ✅ 用 Result 表达（编译器可见、可组合）
var result = product.Reserve(qty);
if (result.IsFailure) return result;

var paid = order.MarkAsPaid();
return paid.IsFailure ? paid : Result.Success(order);
```

### 1.6 五大原则的优先级

| 原则 | 优先级 | 违反代价 |
|------|--------|----------|
| DDD 优先 | ⭐⭐⭐⭐⭐ | 业务复杂化、技术债 |
| 显式优于隐式 | ⭐⭐⭐⭐⭐ | Bug 频发、可读性差 |
| 依赖倒置 | ⭐⭐⭐⭐ | 替换成本剧增 |
| 充血模型 | ⭐⭐⭐⭐ | 贫血模型、业务失语 |
| Result 模式 | ⭐⭐⭐ | 异常吞噬、可观测性差 |

---

## 二、分层架构：洋葱模型

DDDJNet 采用经典的**洋葱架构（Onion Architecture）**。核心原则只有一条：

> **依赖方向永远向内。内层不知道外层的存在。**

### 2.1 分层依赖图

```mermaid
flowchart TB
    subgraph Outer["外层（细节）"]
        API["Api\n（HTTP 端点 / 异常处理 / OpenAPI）"]
        Infra["Infrastructure\n（EF Core / 仓储实现 / 外部服务）"]
    end

    subgraph Middle["应用编排层"]
        App["Application\n（CQRS / 管道行为 / DTO）"]
    end

    subgraph Inner["内层（核心）"]
        Domain["Domain\n（聚合根 / 值对象 / 领域事件 / 仓储接口）"]
        Shared["Shared\n（Result / Error / 规约基类）"]
    end

    API -->|depends on| App
    API -->|depends on| Infra
    Infra -->|depends on| App
    Infra -->|depends on| Domain
    App -->|depends on| Domain
    Domain -->|depends on| Shared

    style Domain fill:#ffe4b5,stroke:#ff8c00,stroke-width:3px
    style Shared fill:#e0ffff,stroke:#008b8b,stroke-width:3px
    style App fill:#f0f8ff,stroke:#4682b4
    style Infra fill:#f5f5f5,stroke:#696969
    style API fill:#fff5ee,stroke:#a0522d
```

### 2.2 各层职责详解

#### 2.2.1 `DDDJNet.Shared`（共享内核）

**最内层，无任何业务依赖**，跨层提供通用原语。

| 包含 | 用途 |
|------|------|
| `Result<T>` / `Result` | 错误处理原语 |
| `Error` / `ErrorType` | 错误模型（NotFound/Conflict/Validation/...） |
| `Specification<T>` 基类 | 规约模式基础 |
| `IValueObject` 标记接口 | 值对象识别 |
| `IDateTime` / `IClock` | 时间抽象（便于测试） |
| `PaginationRequest/Result<T>` | 分页 DTO |

> **Example**：

```csharp
// Result.cs —— 链式组合
public readonly record struct Result<T>
{
    public T? Value { get; }
    public Error Error { get; }
    public bool IsSuccess => Error is null;
    public bool IsFailure => !IsSuccess;

    public static implicit operator Result<T>(T value) => new(value);
    public static implicit operator Result<T>(Error error) => new(error);
}
```

> **Best Practice**：所有跨层共享的类型必须在 `Shared` 中；否则会形成**循环依赖**。

#### 2.2.2 `DDDJNet.Domain`（领域层）

**业务核心，零框架依赖**——不能 `using Microsoft.EntityFrameworkCore;`，不能 `using MediatR;`。

| 元素 | 说明 |
|------|------|
| 实体（Entity） | 有唯一标识的可变对象 |
| 值对象（Value Object） | 不可变、按值相等 |
| 聚合根（Aggregate Root） | 一致性边界 |
| 领域事件（Domain Event） | 业务事实 |
| 仓储接口（IRepository） | 持久化抽象 |
| 领域服务（Domain Service） | 跨聚合业务逻辑 |
| 智能枚举（Enumeration） | 携带行为的枚举 |

> **TODO**：领域层只能引用 `Shared` 和标准库（`System.*`）。任何引入 EF Core / MediatR / 第三方包的提交都必须被 Code Review 拒绝。

#### 2.2.3 `DDDJNet.Application`（应用层）

**用例编排层**：把领域对象"编排"成完整业务流程。

| 元素 | 职责 |
|------|------|
| Commands | 改变状态（`CreateOrderCommand`） |
| Queries | 只读（`GetOrderByIdQuery`） |
| Handlers | 处理命令/查询 |
| DTOs | 数据传输对象（Mapperly 生成映射） |
| Validators | FluentValidation 校验 |
| Pipeline Behaviors | 异常兜底、日志、校验、缓存 |
| Event Handlers | 处理领域事件 / 集成事件 |

> **Example**：CQRS Handler 不直接调用 EF Core，而是通过**仓储接口**：

```csharp
public sealed class CreateOrderHandler(
    IOrderRepository orders,
    IUnitOfWork uow) : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(
        CreateOrderCommand cmd, CancellationToken ct)
    {
        var order = Order.Create(cmd.CustomerId, cmd.ShippingAddress);
        if (order.IsFailure) return order.Error;

        await orders.AddAsync(order.Value!, ct);
        await uow.SaveChangesAsync(ct);   // 自动触发 DomainEventDispatchInterceptor
        return order.Value!.Id.Value;
    }
}
```

#### 2.2.4 `DDDJNet.Infrastructure`（基础设施层）

**技术细节**：数据库、消息队列、缓存、文件系统、第三方 API 适配。

| 元素 | 说明 |
|------|------|
| `AppDbContext` | EF Core DbContext |
| Repository 实现 | `OrderRepository : IOrderRepository` |
| Interceptors | `DomainEventDispatchInterceptor`、`AuditableEntitySaveChangesInterceptor` |
| Configurations | EF Core `IEntityTypeConfiguration<T>` |
| External Services | 邮件、短信、支付、文件存储 |
| Caching | `HybridCache` 适配 |
| Migrations | EF Core 数据库迁移 |

> **Example**：仓储实现把领域语言转成 SQL：

```csharp
public sealed class OrderRepository(AppDbContext db) : IOrderRepository
{
    public async ValueTask<Order?> GetByIdAsync(OrderId id, CancellationToken ct) =>
        await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task AddAsync(Order order, CancellationToken ct) =>
        await db.Orders.AddAsync(order, ct);
}
```

#### 2.2.5 `DDDJNet.Api`（表示层）

**对外暴露 HTTP 端点**，薄薄一层：接收请求 → 转发到 Application → 返回响应。

| 元素 | 职责 |
|------|------|
| Minimal API / Controllers | 路由定义 |
| `IExceptionHandler` | 全局异常兜底 |
| Swagger / Scalar | API 文档 |
| `ProblemDetails` | 错误响应标准化 |
| CORS / Rate Limiting | 边缘策略 |

> **Example**：Minimal API 极简：

```csharp
app.MapPost("/orders", async (
    CreateOrderRequest req,
    IMediator mediator,
    CancellationToken ct) =>
{
    var result = await mediator.Send(new CreateOrderCommand(...), ct);
    return result.IsSuccess
        ? Results.Created($"/orders/{result.Value}", new { id = result.Value })
        : result.Error.ToProblem();   // Error → ProblemDetails 自动映射
});
```

#### 2.2.6 `DDDJNet.ServiceDefaults`（服务默认值）

**横切关注点的默认配置**，由 Aspire 模板生成：

- OpenTelemetry（Trace / Metrics / Logs）
- 健康检查（`/health`、`/alive`）
- Resilience（Polly 默认管道）
- Service Discovery 客户端

```csharp
// ServiceDefaults/Extensions.cs
public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder)
    where TBuilder : IHostApplicationBuilder
{
    builder.AddOpenTelemetryDefaults();   // OTel 三件套
    builder.AddDefaultHealthChecks();      // /health
    builder.Services.AddServiceDiscovery();// Aspire ServiceDiscovery
    builder.Services.ConfigureHttpClientDefaults(http =>
    {
        http.AddResiliencePipeline("default");  // Polly v8
        http.AddServiceDiscovery();
    });
    return builder;
}
```

> **Best Practice**：每个微服务都引用 `ServiceDefaults`，避免横切代码重复——这就是"按约定配置"。

### 2.3 为什么这样划分？

| 问题 | 答案 |
|------|------|
| 业务改了，数据库要重写吗？ | 不需要，领域层不变。 |
| 想从 EF Core 换 Dapper？ | 只需重写 `Infrastructure` 持久化，业务层零改动。 |
| 想从 REST 换 gRPC？ | 只改 `Api` 层，应用层通过 `IRequestHandler` 抽象。 |
| 想加缓存？ | 加 Pipeline Behavior，业务代码零改动。 |

> **结论**：分层不是"仪式感"，是**可维护性 / 可替换性 / 可测试性**的工程保障。

---

## 三、DDD 战术模式全解

### 3.1 实体（Entity）

> **TODO**：判断"两个对象是否相等"——看标识还是看字段？看标识 = 实体，看字段 = 值对象。

```csharp
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    public TId Id { get; protected set; } = default!;

    public bool Equals(Entity<TId>? other) => other is not null && EqualityComparer<TId>.Default.Equals(Id, other.Id);
    public override bool Equals(object? obj) => obj is Entity<TId> e && Equals(e);
    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

> **Example**：两个 `Order` 即使 `_items` 不同，只要 `Id` 相同就是同一个订单。

### 3.2 强类型 Id（Strongly-Typed Id）

> **Best Practice**：永远不要在领域代码里出现裸 `Guid`。

```csharp
public readonly record struct OrderId(Guid Value)
{
    public static OrderId New() => new(Guid.CreateVersion7());  // .NET 9+ UUIDv7
    public static OrderId Empty => new(Guid.Empty);

    public override string ToString() => Value.ToString();
}

// 编译期类型安全
void Process(OrderId id) { /* ... */ }

Process(Guid.NewGuid());        // ❌ 编译错误
Process(OrderId.New());         // ✅
```

### 3.3 值对象（Value Object）

> **Example**：`Money` —— 让"金额"和"币种"绑定，告别 `decimal price + string currency` 的脆弱组合。

```csharp
public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Result<Money> Create(decimal amount, string currency)
    {
        if (amount < 0)
            return Error.Validation("money.negative", "金额不能为负");
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            return Error.Validation("money.currency_invalid", "币种必须为 ISO 4217 三字符代码");
        return new Money(amount, currency.ToUpperInvariant());
    }

    public static Money Zero(string currency) => new(0, currency);

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException($"币种不一致：{Currency} vs {other.Currency}");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }
}
```

> **Best Practice**：值对象一旦创建就不应被修改；所有"修改"都返回**新实例**。

### 3.4 聚合根（Aggregate Root）

聚合根 = 一致性边界的**门神**。外部只能通过它操作聚合内部。

```mermaid
classDiagram
    class AggregateRoot~TId~ {
        +TId Id
        +IReadOnlyList~IDomainEvent~ DomainEvents
        +RaiseDomainEvent(IDomainEvent)
        +ClearDomainEvents()
    }

    class Order {
        -List~OrderItem~ _items
        +IReadOnlyCollection~OrderItem~ Items
        +OrderStatus Status
        +Money Total
        +AddItem(Sku, int, Money) Result
        +MarkAsPaid() Result
        +Cancel(string reason) Result
    }

    class OrderItem {
        +Sku Sku
        +int Quantity
        +Money UnitPrice
    }

    class OrderStatus {
        <<Enumeration>>
        Pending
        Paid
        Shipped
        Cancelled
    }

    AggregateRoot <|-- Order
    Order "1" *-- "many" OrderItem : contains
    Order --> OrderStatus
```

```csharp
public sealed class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = [];

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public Money Total => _items.Aggregate(Money.Zero("CNY"), (acc, i) => acc.Add(i.Subtotal));

    public static Result<Order> Create(CustomerId customerId, Address shipping)
    {
        var order = new Order(new OrderId(Guid.CreateVersion7()), customerId, shipping);
        order.RaiseDomainEvent(new OrderCreatedEvent(order.Id, customerId));
        return order;
    }

    public Result AddItem(Sku sku, int qty, Money unitPrice)
    {
        if (Status != OrderStatus.Pending)
            return Error.Conflict("order.not_pending", "只有待支付订单可以添加商品");

        _items.Add(new OrderItem(sku, qty, unitPrice));
        RaiseDomainEvent(new OrderItemAddedEvent(Id, sku, qty));
        return Result.Success();
    }

    public Result MarkAsPaid()
    {
        if (!Status.CanTransitionTo(OrderStatus.Paid))
            return Error.Conflict("order.invalid_transition",
                $"订单状态 {Status} 不能转为 Paid");

        Status = OrderStatus.Paid;
        RaiseDomainEvent(new OrderPaidEvent(Id, Total, DateTime.UtcNow));
        return Result.Success();
    }
}
```

> **TODO**：每次新加方法，问自己"这条规则能由聚合根自己守护吗？"能 → 写到聚合根里；不能 → 放到领域服务。

### 3.5 领域事件（Domain Event）

> **Example**：

```csharp
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredOn { get; }
}

public sealed record OrderPaidEvent(
    OrderId OrderId,
    Money Amount,
    DateTimeOffset PaidAt) : IDomainEvent
{
    public Guid EventId { get; } = Guid.CreateVersion7();
    public DateTimeOffset OccurredOn { get; } = DateTimeOffset.UtcNow;
}
```

**领域事件的发布流程**：

```mermaid
sequenceDiagram
    autonumber
    participant Cmd as Command Handler
    participant Agg as Aggregate
    participant Repo as Repository
    participant Db as DbContext
    participant Int as DispatchInterceptor
    participant Med as Mediator
    participant H as EventHandler

    Cmd->>Agg: order.MarkAsPaid()
    Agg->>Agg: RaiseDomainEvent(OrderPaidEvent)
    Cmd->>Repo: orders.AddAsync(order)
    Cmd->>Db: SaveChangesAsync()
    Db->>Int: SaveChanges 拦截
    Int->>Agg: DomainEvents.ToList()
    Int->>Med: Publish each event
    Med->>H: Handle(OrderPaidEvent)
    Int->>Agg: ClearDomainEvents()
    Db-->>Cmd: ✓
```

> **Best Practice**：领域事件 = **过去时**命名（`OrderPaid` 而非 `PayOrder`），因为它表示"已经发生"。

### 3.6 集成事件（Integration Event）

跨服务/跨进程通信的事件，序列化到消息总线。

```csharp
public sealed record OrderPaidIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    decimal Amount,
    string Currency) : IIntegrationEvent
{
    public Guid EventId { get; } = Guid.CreateVersion7();
    public DateTimeOffset OccurredOn { get; } = DateTimeOffset.UtcNow;
}
```

| 维度 | 领域事件 | 集成事件 |
|------|----------|----------|
| 范围 | 单进程（聚合内） | 跨服务 |
| 序列化 | ❌ 不需要 | ✅ JSON/Protobuf |
| 契约 | 强类型 + 私有 | 版本化 + 公共 |
| 失败策略 | 必须成功（事务内） | 至少一次（Outbox 兜底） |

### 3.7 仓储（Repository）

```csharp
// Domain 层：纯接口
public interface IRepository<T, TId> where T : Entity<TId>
{
    ValueTask<T?> GetByIdAsync(TId id, CancellationToken ct);
    Task AddAsync(T entity, CancellationToken ct);
    void Remove(T entity);
    Task<bool> ExistsAsync(TId id, CancellationToken ct);
}

public interface IOrderRepository : IRepository<Order, OrderId>
{
    Task<IReadOnlyList<Order>> FindByCustomerAsync(CustomerId customerId, CancellationToken ct);
    Task<Order?> GetWithItemsAsync(OrderId id, CancellationToken ct);
}
```

> **Best Practice**：仓储接口**只针对聚合根**，不针对实体——这是 DDD 的硬约束（聚合是检索单元）。

### 3.8 规约模式（Specification）

> **Example**：把"查询条件"封装成可组合对象。

```csharp
public abstract class Specification<T>
{
    public abstract Expression<Func<T, bool>> ToExpression();
    public bool IsSatisfiedBy(T entity) => ToExpression().Compile()(entity);

    public Specification<T> And(Specification<T> other) =>
        new AndSpecification<T>(this, other);

    public Specification<T> Or(Specification<T> other) =>
        new OrSpecification<T>(this, other);

    public static Specification<T> For<T>(Expression<Func<T, bool>> expr) =>
        new ExpressionSpecification<T>(expr);
}

// 使用
var pendingLargeOrders = Specification.For<Order>(o =>
        o.Status == OrderStatus.Pending)
    .And(Specification.For<Order>(o => o.Total.Amount > 1000));

var orders = await _orderRepository.FindAsync(pendingLargeOrders, ct);
```

### 3.9 智能枚举（Smart Enum）

> **Example**：把状态机收口到枚举里，告别散落的 `if/else` 状态判断。

```csharp
public abstract class Enumeration : IComparable
{
    public string Name { get; }
    public int Value { get; }

    protected Enumeration(int value, string name) { Value = value; Name = name; }

    public static IEnumerable<T> GetAll<T>() where T : Enumeration =>
        typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                 .Select(f => f.GetValue(null)!).Cast<T>();
}

public sealed class OrderStatus : Enumeration
{
    public static readonly OrderStatus Pending   = new(1, "Pending",   canCancel: true);
    public static readonly OrderStatus Paid      = new(2, "Paid",      canCancel: false);
    public static readonly OrderStatus Shipped   = new(3, "Shipped",   canCancel: false);
    public static readonly OrderStatus Cancelled = new(4, "Cancelled", canCancel: false);

    public bool CanBeCancelled { get; }

    private OrderStatus(int value, string name, bool canCancel) : base(value, name)
        => CanBeCancelled = canCancel;

    public bool CanTransitionTo(OrderStatus target) => (Value, target.Value) switch
    {
        (1, 2) => true,   // Pending → Paid
        (1, 4) => true,   // Pending → Cancelled
        (2, 3) => true,   // Paid → Shipped
        _ => false
    };
}
```

### 3.10 Result 与 Error 模式

```csharp
public enum ErrorType { Validation, NotFound, Conflict, Unauthorized, Forbidden, Internal }

public sealed record Error(string Code, string Message, ErrorType Type)
{
    public static Error Validation(string code, string msg) => new(code, msg, ErrorType.Validation);
    public static Error NotFound(string code, string msg) => new(code, msg, ErrorType.NotFound);
    public static Error Conflict(string code, string msg) => new(code, msg, ErrorType.Conflict);
}

// Result 链式组合
public static class ResultExtensions
{
    public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> r, Func<TIn, Result<TOut>> f) =>
        r.IsSuccess ? f(r.Value!) : r.Error;

    public static async ValueTask<Result<TOut>> BindAsync<TIn, TOut>(
        this Result<TIn> r, Func<TIn, ValueTask<Result<TOut>>> f) =>
        r.IsSuccess ? await f(r.Value!) : r.Error;
}
```

> **Best Practice**：`Error` 通过 HTTP Middleware 自动映射为 `ProblemDetails`：
> NotFound → 404 · Conflict → 409 · Validation → 400 · Unauthorized → 401

### 3.11 战术模式优劣对比

| 模式 | 适用 | 过度使用陷阱 |
|------|------|--------------|
| 实体 | 有标识、生命周期可变 | 全部都用实体（应该用值对象） |
| 值对象 | 不可变、按值相等 | 写成可变的（破坏不变性） |
| 聚合根 | 一致性边界 | 聚合过大（> 10 个实体） |
| 领域事件 | 副作用解耦 | 当成集成事件（破坏事务） |
| 仓储 | 聚合持久化 | 暴露 `IQueryable`（泄漏细节） |
| 规约 | 复杂查询组合 | 简单查询也硬上规约 |
| 智能枚举 | 状态机、有限值 | 用 Dictionary 替代 |

---

## 四、CQRS 模式

### 4.1 什么是 CQRS？

**Command Query Responsibility Segregation** —— 命令与查询职责分离。
读写用同一套模型（贫血 CRUD）会让复杂业务难以扩展，CQRS 给出**结构化分解**。

```mermaid
flowchart LR
    Client[HTTP Client] -->|POST/PUT/DELETE| Cmd[Command]
    Client -->|GET| Qry[Query]

    Cmd --> CmdBus[Mediator/Wolverine]
    Qry --> QryBus[Mediator/Wolverine]

    CmdBus -->|Validation| V[FluentValidation]
    V -->|Logging| L[Logger]
    L -->|Exception| E[ExceptionHandler]
    E -->|Handler| CmdH[CommandHandler]
    CmdH --> Domain[Domain]
    Domain -->|SaveChanges| DB[(Database)]

    QryBus --> QryH[QueryHandler]
    QryH --> ReadDB[(Read DB / Cache)]
    QryBus -->|Response| Client
```

### 4.2 Command 与 Query

```csharp
// Command：改变状态
public sealed record CreateOrderCommand(
    Guid CustomerId,
    string Street,
    string City,
    string Country,
    IReadOnlyList<OrderItemDto> Items) : IRequest<Result<Guid>>;

// Query：只读
public sealed record GetOrderByIdQuery(Guid OrderId) : IRequest<Result<OrderDto>>;
```

### 4.3 Handler 示例

```csharp
public sealed class CreateOrderHandler(
    IOrderRepository orders,
    ICustomerRepository customers,
    IUnitOfWork uow,
    ILogger<CreateOrderHandler> logger) : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(
        CreateOrderCommand cmd, CancellationToken ct)
    {
        logger.LogInformation("Creating order for customer {CustomerId}", cmd.CustomerId);

        var customer = await customers.GetByIdAsync(new CustomerId(cmd.CustomerId), ct);
        if (customer is null)
            return Error.NotFound("customer.not_found", "客户不存在");

        var addressResult = Address.Create(cmd.Street, cmd.City, cmd.Country);
        if (addressResult.IsFailure) return addressResult.Error;

        var orderResult = Order.Create(customer.Id, addressResult.Value!);
        if (orderResult.IsFailure) return orderResult.Error;

        foreach (var item in cmd.Items)
        {
            var money = Money.Create(item.UnitPrice, item.Currency);
            if (money.IsFailure) return money.Error;

            var addResult = orderResult.Value!.AddItem(
                Sku.Create(item.Sku).Value!, item.Quantity, money.Value!);
            if (addResult.IsFailure) return addResult.Error;
        }

        await orders.AddAsync(orderResult.Value!, ct);
        await uow.SaveChangesAsync(ct);
        return orderResult.Value!.Id.Value;
    }
}
```

### 4.4 管道行为（Pipeline Behaviors）

```mermaid
flowchart LR
    Req[Request] --> B1[ExceptionBehavior]
    B1 --> B2[LoggingBehavior]
    B2 --> B3[ValidationBehavior]
    B3 --> B4[PerformanceBehavior]
    B4 --> H[Handler]
    H -->|Result| B4
    B4 --> B3
    B3 --> B2
    B2 --> B1
    B1 --> Resp[Response]
```

#### 4.4.1 LoggingBehavior

```csharp
public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async ValueTask<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var name = typeof(TRequest).Name;
        logger.LogInformation("Handling {Request} {@Request}", name, request);

        var sw = Stopwatch.StartNew();
        try
        {
            var response = await next();
            sw.Stop();
            logger.LogInformation("Handled {Request} in {Elapsed}ms", name, sw.ElapsedMilliseconds);
            return response;
        }
        catch (Exception ex)
        {
            sw.Stop();
            logger.LogError(ex, "Failed {Request} in {Elapsed}ms", name, sw.ElapsedMilliseconds);
            throw;
        }
    }
}
```

#### 4.4.2 ValidationBehavior

```csharp
public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async ValueTask<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (!validators.Any()) return await next();

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, ct)));

        var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();
        if (failures.Count == 0) return await next();

        var errors = failures
            .Select(f => Error.Validation(f.PropertyName, f.ErrorMessage))
            .ToList();

        return (TResponse)Result.Failure(errors);
    }
}
```

#### 4.4.3 异常兜底

```csharp
public sealed class UnhandledExceptionBehavior<TRequest, TResponse>(
    ILogger<UnhandledExceptionBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async ValueTask<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        try { return await next(); }
        catch (DomainException dex)
        {
            logger.LogWarning(dex, "Domain exception");
            return (TResponse)(object)Result.Failure(Error.Conflict(dex.Code, dex.Message));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            throw;   // 留给全局 IExceptionHandler
        }
    }
}
```

### 4.5 CQRS 优劣对比

| 优势 | 代价 |
|------|------|
| 读写职责清晰 | 类数量翻倍 |
| 可独立扩展读 / 写 | 心智模型更复杂 |
| 易接入缓存 / 投影 | 跨表事务更复杂 |
| 天然支持事件溯源 | 简单 CRUD 显得"重" |

> **Best Practice**：CQRS 不是必须。**简单 CRUD 用 Service + Repository 即可**；只有当读写复杂度差异巨大时（搜索视图、统计报表）才用 CQRS。

---

## 五、Outbox 模式

### 5.1 为什么需要 Outbox？

**经典分布式事务问题**：

> "保存订单"和"发送通知到下游"是**两个独立的事务**。
> 如果订单保存成功但消息发送失败 → 数据不一致。
> 如果先发消息后保存 → 可能发了"幽灵订单"。

**Outbox 模式的解法**：**同一个数据库事务**同时写业务表和 Outbox 表，然后由后台 Worker 读取 Outbox 并发布。

### 5.2 Outbox 工作流

```mermaid
sequenceDiagram
    autonumber
    participant H as CommandHandler
    participant Agg as Aggregate
    participant DB as Database
    participant OB as Outbox Table
    participant W as Outbox Worker
    participant Bus as Message Bus
    participant Sub as Subscriber

    H->>Agg: 业务操作 + RaiseDomainEvent
    H->>DB: BEGIN TRANSACTION
    H->>DB: INSERT Order
    H->>OB: INSERT OutboxMessage(...)
    H->>DB: COMMIT
    DB-->>H: ✓
    H-->>Client: 201 Created

    loop 每 N 秒
        W->>OB: SELECT * FROM Outbox WHERE ProcessedAt IS NULL
        W->>Bus: Publish(IntegrationEvent)
        Bus->>Sub: Deliver
        Sub-->>Bus: ACK
        W->>OB: UPDATE ProcessedAt = NOW()
    end
```

### 5.3 Outbox 表结构

```sql
CREATE TABLE OutboxMessages (
    Id            UNIQUEIDENTIFIER PRIMARY KEY,
    OccurredOn    DATETIMEOFFSET NOT NULL,
    Type          NVARCHAR(500)  NOT NULL,    -- 完整类型名
    Payload       NVARCHAR(MAX)  NOT NULL,    -- JSON 序列化
    CorrelationId UNIQUEIDENTIFIER NULL,
    RetryCount    INT NOT NULL DEFAULT 0,
    ProcessedAt   DATETIMEOFFSET NULL,
    Error         NVARCHAR(MAX)  NULL,
    INDEX IX_Outbox_Unprocessed (ProcessedAt, OccurredOn)
        WHERE ProcessedAt IS NULL
);
```

### 5.4 实现示例（基于 EF Core）

```csharp
// 1) OutboxMessage 实体
public sealed class OutboxMessage
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public DateTimeOffset OccurredOn { get; private set; } = DateTimeOffset.UtcNow;
    public string Type { get; private set; } = default!;
    public string Payload { get; private set; } = default!;
    public DateTimeOffset? ProcessedAt { get; private set; }
    public int RetryCount { get; private set; }
    public string? Error { get; private set; }

    public static OutboxMessage From(IIntegrationEvent evt) => new()
    {
        Id = evt.EventId,
        Type = evt.GetType().FullName!,
        Payload = JsonSerializer.Serialize(evt, evt.GetType())
    };

    public void MarkProcessed() => ProcessedAt = DateTimeOffset.UtcNow;
    public void RecordFailure(string error) { RetryCount++; Error = error; }
}

// 2) 在 SaveChangesInterceptor 中自动写入
public sealed class OutboxSaveChangesInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        var db = eventData.Context;
        if (db is null) return result;

        var outboxMessages = db.ChangeTracker
            .Entries<AggregateRoot<...>>()
            .SelectMany(e => e.Entity.DomainEvents)
            .OfType<IIntegrationEvent>()
            .Select(OutboxMessage.From)
            .ToList();

        await db.Set<OutboxMessage>().AddRangeAsync(outboxMessages, ct);
        return result;
    }
}

// 3) 后台 Worker 分发
public sealed class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    IMessageBus bus,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var messages = await db.OutboxMessages
                .Where(m => m.ProcessedAt == null && m.RetryCount < 5)
                .OrderBy(m => m.OccurredOn)
                .Take(100)
                .ToListAsync(ct);

            foreach (var msg in messages)
            {
                try
                {
                    var type = Type.GetType(msg.Type)!;
                    var evt = JsonSerializer.Deserialize(msg.Payload, type)!;
                    await bus.PublishAsync(evt, ct);
                    msg.MarkProcessed();
                }
                catch (Exception ex)
                {
                    msg.RecordFailure(ex.Message);
                    logger.LogError(ex, "Outbox publish failed: {Type}", msg.Type);
                }
            }

            await db.SaveChangesAsync(ct);
            await Task.Delay(TimeSpan.FromSeconds(5), ct);
        }
    }
}
```

### 5.5 Outbox 优劣

| 优势 | 代价 |
|------|------|
| 强一致性（与业务同事务） | 至少一次投递（需要消费端幂等） |
| 简单可靠 | 引入后台轮询 |
| 兼容任何消息总线 | 需自行实现 Outbox 表与 Worker |
| 失败可重试 | 消息延迟（轮询周期） |

> **Best Practice**：消费端必须**幂等**——用 `EventId` 去重。
> 例：使用 `ProcessedEvents` 表记录已处理 EventId。

---

## 六、微服务编排：.NET Aspire + YARP + Saga

### 6.1 .NET Aspire 13

**Aspire = 本地云原生编排栈**。一站式：服务发现、可观测性、健康检查、依赖注入。

```csharp
// DDDJNet.AppHost/Program.cs
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin();

var orderDb = postgres.AddDatabase("orders");
var catalogDb = postgres.AddDatabase("catalog");

var rabbit = builder.AddRabbitMQ("messaging")
    .WithManagementPlugin();

var orders = builder.AddProject<Projects.DDDJNet_Orders_Api>("orders")
    .WithReference(orderDb)
    .WithReference(rabbit)
    .WithExternalHttpEndpoints();

var catalog = builder.AddProject<Projects.DDDJNet_Catalog_Api>("catalog")
    .WithReference(catalogDb)
    .WithExternalHttpEndpoints();

var gateway = builder.AddProject<Projects.DDDJNet_Gateway>("gateway")
    .WithReference(orders)
    .WithReference(catalog);

builder.Build().Run();
```

> **Example**：`aspire run` 启动后，Dashboard 自动展示所有服务、Trace、日志。

### 6.2 ServiceDiscovery

```csharp
// 在 Order API 中调用 Catalog API
builder.Services.AddHttpClient<ICatalogClient>(c =>
{
    c.BaseAddress = new Uri("https+http://catalog");   // 服务名直接当 host
})
.AddServiceDiscovery()       // 自动解析
.AddResiliencePipeline("default");

// 注入调用
public sealed class CatalogClient(HttpClient http) : ICatalogClient
{
    public async Task<ProductDto?> GetProduct(Guid id, CancellationToken ct)
    {
        return await http.GetFromJsonAsync<ProductDto>($"/products/{id}", ct);
    }
}
```

### 6.3 API Gateway（YARP）

```csharp
// Gateway/Program.cs
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscovery();   // 与 Aspire 集成

var app = builder.Build();
app.MapReverseProxy();
app.MapGet("/", () => "DDDJNet Gateway");
app.Run();

// appsettings.json
{
  "ReverseProxy": {
    "Routes": {
      "orders": {
        "ClusterId": "orders",
        "Match": { "Path": "/orders/{**catch-all}" }
      },
      "catalog": {
        "ClusterId": "catalog",
        "Match": { "Path": "/products/{**catch-all}" }
      }
    },
    "Clusters": {
      "orders": { "Destinations": { "d1": { "Address": "https+http://orders" } } },
      "catalog": { "Destinations": { "d1": { "Address": "https+http://catalog" } } }
    }
  }
}
```

### 6.4 Saga 状态机

```csharp
// 创建订单的跨服务 Saga
public sealed record CreateOrderSagaState
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public string Status { get; set; } = "Started";  // Started → Reserved → Paid → Completed
    public int RetryCount { get; set; }
}

public sealed class CreateOrderSaga : Saga
{
    public Guid OrderId { get; set; }   // Correlate by OrderId

    public static void Configure(SagaConventions conventions)
    {
        conventions.For<CreateOrderSaga>()
            .StartsOn<OrderCreatedEvent>()
            .Then<InventoryReservedEvent>(s => s.MarkInventoryReserved())
            .Then<PaymentCompletedEvent>(s => s.CompleteOrder())
            .CompensateOn<InventoryReservationFailedEvent>(s => s.CancelOrder())
            .CompensateOn<PaymentFailedEvent>(s => s.ReleaseInventoryAndCancel());
    }

    public void MarkInventoryReserved() { Status = "Reserved"; }
    public void CompleteOrder() { Status = "Completed"; }
    public void CancelOrder() { Status = "Cancelled"; }
}
```

```mermaid
stateDiagram-v2
    [*] --> Started: OrderCreatedEvent
    Started --> Reserved: InventoryReservedEvent
    Reserved --> Completed: PaymentCompletedEvent
    Started --> Cancelled: InventoryReservationFailedEvent
    Reserved --> Cancelled: PaymentFailedEvent
    Completed --> [*]
    Cancelled --> [*]
```

> **Best Practice**：Saga 不是"分布式事务"。它是**最终一致性**的有序补偿链。补偿动作必须**幂等**。

---

## 七、可观测性

### 7.1 OpenTelemetry 三件套

| 信号 | 用途 | 例子 |
|------|------|------|
| **Trace** | 请求链路追踪 | HTTP → Handler → DB → 消息 |
| **Metrics** | 数值指标 | QPS / P99 / 错误率 |
| **Logs** | 结构化日志 | 每条操作的可检索记录 |

### 7.2 配置

```csharp
builder.AddOpenTelemetry()   // ServiceDefaults 默认配置
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddEntityFrameworkCoreInstrumentation()
        .AddSource("DDDJNet.*")
        .AddOtlpExporter())   // 推送到 Tempo / Jaeger / Aspire Dashboard
    .WithMetrics(m => m
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddMeter("DDDJNet.*")
        .AddOtlpExporter())
    .WithLogging(l => l
        .AddOpenTelemetry(opt => opt.AddOtlpExporter()));
```

### 7.3 健康检查

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("db")
    .AddRabbitMQ(rabbitConnectionString: builder.Configuration["Rabbit:Connection"])
    .AddCheck<OutboxHealthCheck>("outbox", tags: ["ready"]);

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
```

### 7.4 Prometheus 集成

```csharp
builder.Services.AddOpenTelemetry()
    .WithMetrics(m => m.AddPrometheusExporter());

app.MapPrometheusScrapingEndpoint();
```

> **Best Practice**：Metrics 命名遵循 `<namespace>_<entity>_<action>_<unit>`：
> `http_server_request_duration_seconds`、`order_created_total`。

---

## 八、弹性与韧性：Polly v8

.NET 8+ 引入 **ResiliencePipeline**，统一重试/熔断/限流/超时。

### 8.1 韧性维度

| 维度 | 解决问题 | 策略 |
|------|----------|------|
| **重试（Retry）** | 瞬时故障 | 指数退避 |
| **熔断（Circuit Breaker）** | 下游持续不可用 | 失败阈值 → 打开 → 探活 |
| **限流（Rate Limit）** | 流量过载 | 滑动窗口 |
| **超时（Timeout）** | 慢调用拖垮系统 | 强制截止 |

### 8.2 默认管道

```csharp
builder.Services.ConfigureHttpClientDefaults(http =>
{
    http.AddResiliencePipeline("default", b =>
    {
        b.AddTimeout(new HttpTimeoutStrategyOptions
        {
            Timeout = TimeSpan.FromSeconds(10)
        });

        b.AddRetry(new HttpRetryStrategyOptions
        {
            MaxRetryAttempts = 3,
            Delay = TimeSpan.FromMilliseconds(200),
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true
        });

        b.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
        {
            FailureRatio = 0.5,
            MinimumThroughput = 10,
            SamplingDuration = TimeSpan.FromSeconds(30),
            BreakDuration = TimeSpan.FromSeconds(15)
        });

        b.AddRateLimiter(new HttpRateLimiterStrategyOptions
        {
            RateLimiter = new SlidingWindowRateLimiter(new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 6
            })
        });
    });
});
```

### 8.3 专用管道

```csharp
// 支付专用：更激进的重试，更保守的熔断
http.AddResiliencePipeline("payment", b => b
    .AddRetry(new HttpRetryStrategyOptions
    {
        MaxRetryAttempts = 5,
        Delay = TimeSpan.FromSeconds(1),
        BackoffType = DelayBackoffType.Exponential
    })
    .AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
    {
        FailureRatio = 0.2,
        MinimumThroughput = 5,
        BreakDuration = TimeSpan.FromSeconds(30)
    }));

// 使用
builder.Services.AddHttpClient<IPaymentClient>(c => c.BaseAddress = new Uri("https+http://payment"))
    .AddResiliencePipeline("payment");
```

> **Best Practice**：每个外部依赖的**韧性策略都应独立配置**——支付网关、邮件、短信都有不同的故障特征。

---

## 九、测试策略

### 9.1 测试金字塔

```
        ╱╲
       ╱  ╲         E2E（少量）
      ╱────╲        关键业务链路
     ╱      ╲
    ╱────────╲      集成测试（适量）
   ╱          ╲     API / DB / 消息
  ╱────────────╲
 ╱              ╲   单元测试（大量）
╱────────────────╲  领域逻辑 / Handlers
```

### 9.2 单元测试（领域层）

```csharp
public sealed class OrderTests
{
    [Fact]
    public void AddItem_WhenOrderIsPending_ShouldAddAndRaiseEvent()
    {
        // Arrange
        var order = Order.Create(CustomerId.New(), FakeAddress.Valid).Value!;
        var sku = Sku.Create("SKU-001").Value!;
        var price = Money.Create(99.99m, "CNY").Value!;

        // Act
        var result = order.AddItem(sku, 2, price);

        // Assert
        result.IsSuccess.Should().BeTrue();
        order.Items.Should().HaveCount(1);
        order.Total.Amount.Should().Be(199.98m);
        order.DomainEvents.Should().ContainSingle(e => e is OrderItemAddedEvent);
    }

    [Fact]
    public void AddItem_WhenOrderCancelled_ShouldReturnConflict()
    {
        var order = Order.Create(CustomerId.New(), FakeAddress.Valid).Value!;
        order.MarkAsPaid();
        order.Cancel("测试").IsSuccess.Should().BeTrue();

        var result = order.AddItem(Sku.Create("SKU-001").Value!, 1, Money.Create(10m, "CNY").Value!);

        result.IsFailure.Should().BeTrue();
        result.Error.Type.Should().Be(ErrorType.Conflict);
    }
}
```

### 9.3 架构测试（NetArchTest）

```csharp
public sealed class ArchitectureTests
{
    [Fact]
    public void Domain_ShouldNotDependOnInfrastructure()
    {
        var result = Types.InAssembly(typeof(Order).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "DDDJNet.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotDependOnApplication()
    {
        var result = Types.InAssembly(typeof(Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn("DDDJNet.Application")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
```

### 9.4 集成测试

```csharp
public sealed class CreateOrderEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CreateOrderEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(b =>
        {
            b.ConfigureTestServices(s => s.ReplaceWithInMemoryDatabase());
        });
    }

    [Fact]
    public async Task POST_Orders_WithValidData_ShouldReturn201()
    {
        var client = _factory.CreateClient();
        var cmd = new CreateOrderRequest(Guid.CreateVersion7(), "Street", "City", "CN", []);

        var response = await client.PostAsJsonAsync("/orders", cmd);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
```

> **TODO**：测试覆盖率目标 — 领域层 ≥ 90%，应用层 ≥ 80%，基础设施层不强求。

---

## 十、现代 .NET 10 特性应用

### 10.1 字段关键字（`field` keyword）

> **Example**：

```csharp
public sealed class Sku : ValueObject
{
    public string Value { get; }

    private Sku(string value) => Value = value;

    public static Result<Sku> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Error.Validation("sku.empty", "SKU 不能为空");
        if (value.Length > 50)
            return Error.Validation("sku.too_long", "SKU 过长");

        return new Sku(value.ToUpperInvariant());
    }
}

// .NET 10 field 关键字 —— 简化属性校验
public sealed class Email
{
    public string Value { get; init; } = field.Trim().ToLowerInvariant();
}
```

### 10.2 UUID v7（.NET 9+ 内置）

```csharp
public readonly record struct OrderId(Guid Value)
{
    public static OrderId New() => new(Guid.CreateVersion7());
}

// 对比 v4 vs v7 的索引友好度
// v4: 0x9F4D2A... 0x1A3F8E... 0x2B9C1D...  → 索引页频繁分裂
// v7: 0x018E79C2... 0x018E79C3... 0x018E79C4...  → 顺序写入，索引紧凑
```

> **Best Practice**：DDDJNet 的 `AggregateRoot<TId>` 基类默认用 v7。

### 10.3 `record struct` 与 `required`

```csharp
public readonly record struct Address(string Street, string City, string Country);

public sealed class Customer
{
    public required string Name { get; init; }    // 编译期强制
    public required Email Email { get; init; }    // 无 nullability 后顾之忧
}
```

### 10.4 `System.Threading.Lock`

```csharp
public sealed class InventoryCache
{
    private readonly Dictionary<Sku, int> _stock = [];
    private readonly Lock _lock = new();   // .NET 9 引入的专用类型

    public void AddStock(Sku sku, int qty)
    {
        lock (_lock)   // 比 object 更高效、可分析
        {
            _stock[sku] = _stock.GetValueOrDefault(sku) + qty;
        }
    }
}
```

### 10.5 `Lock` 静态类型（`System.Threading.Lock`）

```csharp
public static class GlobalCache
{
    private static readonly Lock _sync = new();

    public static T Get<T>(string key) where T : class
    {
        lock (_sync) { /* ... */ }
        // .NET 10 的 Lock 静态分析可被 Roslyn 静态检查
    }
}
```

### 10.6 `Channel<T>`（生产者-消费者）

```csharp
public sealed class OrderEventChannel
{
    private readonly Channel<OrderCreatedEvent> _channel =
        Channel.CreateBounded<OrderCreatedEvent>(new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.Wait
        });

    public ChannelReader<OrderCreatedEvent> Reader => _channel.Reader;
    public ValueTask WriteAsync(OrderCreatedEvent evt, CancellationToken ct) =>
        _channel.Writer.WriteAsync(evt, ct);
}

public sealed class OutboxDispatcher(OrderEventChannel channel) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        await foreach (var evt in channel.Reader.ReadAllAsync(ct))
        {
            // 推送到 Outbox 表
        }
    }
}
```

### 10.7 `ComplexProperty`（EF Core 10 复杂属性）

```csharp
// Money 持久化为 amount + currency 两列
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("Orders");
        b.HasKey(o => o.Id);
        b.Property(o => o.Id).HasConversion(id => id.Value, v => new OrderId(v));

        b.ComplexProperty(o => o.Total, money =>
        {
            money.Property(m => m.Amount).HasColumnName("TotalAmount");
            money.Property(m => m.Currency).HasColumnName("TotalCurrency").HasMaxLength(3);
        });

        b.OwnsMany(o => o.Items, item =>
        {
            item.WithOwner().HasForeignKey("OrderId");
            item.Property(i => i.Sku).HasConversion(s => s.Value, v => Sku.Create(v).Value!);
        });
    }
}
```

### 10.8 `ExecuteUpdate` / `ExecuteDelete`（EF Core 7+）

```csharp
// 批量更新，避免全量加载
public async Task<int> MarkExpiredOrdersAsync(CancellationToken ct)
{
    return await db.Orders
        .Where(o => o.ExpiresAt < DateTimeOffset.Utcnow && o.Status == OrderStatus.Pending)
        .ExecuteUpdateAsync(u => u
            .SetProperty(o => o.Status, OrderStatus.Cancelled)
            .SetProperty(o => o.CancelledAt, DateTimeOffset.UtcNow), ct);
}
```

### 10.9 `HybridCache`（.NET 9+）

```csharp
public sealed class GetProductHandler(HybridCache cache, IProductRepository repo)
    : IRequestHandler<GetProductQuery, Result<ProductDto>>
{
    public async ValueTask<Result<ProductDto>> Handle(GetProductQuery q, CancellationToken ct)
    {
        var dto = await cache.GetOrCreateAsync<ProductDto>(
            key: $"product:{q.Id}",
            factory: async _ =>
            {
                var product = await repo.GetByIdAsync(q.Id, ct);
                return product?.ToDto();
            },
            options: new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(5),
                LocalCacheExpiration = TimeSpan.FromMinutes(1)
            },
            ct);

        return dto is null
            ? Error.NotFound("product.not_found", "商品不存在")
            : Result.Success(dto);
    }
}
```

> **Best Practice**：HybridCache = L1（进程内）+ L2（分布式 Redis）。对 stampede 防护默认开启。

### 10.10 现代特性速查

| 特性 | 用途 | 注意点 |
|------|------|--------|
| `field` keyword | 简化属性校验 | 仅 setter 上下文中可用 |
| UUIDv7 | 时间序 ID | 已用 v4 的项目可平滑迁移 |
| `record struct` | 不可变 DTO | 不要用作聚合根基类 |
| `required` | 编译期强制 | 与 init 一起用最佳 |
| `System.Threading.Lock` | 高效锁 | 替代 `object` 锁 |
| `Channel<T>` | 异步队列 | 注意 bounded 的容量 |
| `ComplexProperty` | 值对象映射 | EF Core 10+ 支持 |
| `ExecuteUpdate` | 批量 DML | 不走 ChangeTracker |
| `HybridCache` | 二级缓存 | 默认防 stampede |

---

## 十一、最佳实践与陷阱规避

### 11.1 常见陷阱

| 陷阱 | 反例 | 正解 |
|------|------|------|
| 贫血模型 | `Order.SetStatus(s)` | `order.MarkAsPaid()` |
| 公开 setter | `public string Name { get; set; }` | `init` + 工厂方法 |
| 用异常表达业务失败 | `throw new Exception("库存不足")` | `return Error.Conflict(...)` |
| 聚合根暴露集合 | `public List<Item> Items { get; set; }` | `IReadOnlyCollection<Item>` |
| 仓储暴露 `IQueryable` | `IQueryable<Order> Query()` | 仓储方法 + 规约 |
| 跨聚合事务 | 一次性保存 Order + Inventory | 领域事件 + 最终一致性 |
| 领域层引入 EF Core | `using Microsoft.EntityFrameworkCore;` | 只在 Infrastructure |
| 强类型 Id 用 string | `public string OrderId` | `OrderId` record struct |
| 业务逻辑散落 Service | `OrderService.AddItem()` | 聚合根方法 |
| 全部用领域事件 | CRUD 也用事件 | 仅副作用才用事件 |

### 11.2 黄金法则

1. **领域层纯净**：不依赖任何 NuGet 包（除 `Shared`）。
2. **聚合根是门神**：绕过它改内部实体 = Bug。
3. **状态转换要显式**：用 `MarkAsPaid()` 而非 `Status = Paid`。
4. **值对象不可变**：修改返回新实例。
5. **错误用 `Result` 链**：让编译器和 IDE 帮你追踪失败路径。
6. **CQRS 不是银弹**：简单 CRUD 用 Service 即可。
7. **Outbox 兜底**："同库事务"是分布式一致性的最简方案。
8. **幂等是一等公民**：消息、HTTP 重试、Saga 补偿都依赖幂等。
9. **可观测性先行**：Trace / Metrics / Logs 必须在第一行代码就接入。
10. **韧性策略独立**：每个外部依赖一套 ResiliencePipeline。

### 11.3 性能优化清单

- ✅ 用 `Mapperly`（Source Generator）替代 `AutoMapper`
- ✅ 用 `record struct` 作为 DTO（避免堆分配）
- ✅ 用 `ValueTask` 而非 `Task`（避免状态机分配）
- ✅ 用 `Span<T>` / `ReadOnlySpan<T>` 处理字符串
- ✅ 用 `Channel<T>` 替代 `Queue<T>`（背压）
- ✅ 用 `HybridCache`（防 stampede）
- ✅ 用 `ExecuteUpdate` 做批量更新
- ✅ 用 `AsNoTracking()` 做只读查询
- ✅ 用 UUIDv7（索引友好）
- ✅ 开启 AOT 编译（如适用）

---

## 十二、总结

> **DDDJNet 的设计哲学可以浓缩为一句话：**
>
> **"以领域为核心，以显式为准则，以倒置为约束，以结果为表达，以可观测为护栏，构建可演进的 .NET 微服务架构。"**

它不是"又一个 DDD 框架"，而是把 DDD 的精神（CQRS、Outbox、Saga、Event Sourcing、Aspire 编排、Polly 韧性、OpenTelemetry 可观测性）与 **.NET 10 的现代特性**（UUIDv7、HybridCache、Channel<T>、Lock、field、record struct、ComplexProperty）**深度融合**的工程范式。

读懂这篇，你应当能：
- 一眼看出"哪个层该依赖哪个层"
- 立刻识别"哪个写法违反 DDD 纪律"
- 自信地选型"用 MediatR 还是 Wolverine"
- 优雅地设计"跨服务 Saga"
- 在生产环境实现"可观测 + 可恢复 + 可演进"

**Happy hacking! 🚀**

---

<div align="center">

⬅️ [返回 README](../README.md) · 🏃 [快速上手](./GETTING-STARTED.md) · 📖 [调研报告](./DDDJNet-Framework-Research-Report.md)

</div>
