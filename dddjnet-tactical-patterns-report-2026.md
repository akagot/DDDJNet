# DDD 战术模式与 .NET 生态 2024-2026 综述报告

> 本报告针对 **DDDJNet** 项目（基于 .NET 的 DDD 领域驱动开发框架 / 平台）梳理 2024—2026 年间 C# / .NET 生态下 DDD 战术模式、关键库与社区最佳实践的演进情况。报告综合官方文档、GitHub 仓库、NuGet 发布说明及权威技术博客，给出**可直接落地**的代码示例与**选型建议**。

---

## 目录

1. [Specification 模式 (ardalis/Specification)](#1-specification-模式-ardalisspecification)
2. [Outbox 模式：CAP、MassTransit、Brighter、自研](#2-outbox-模式capmasstransitbrighterself-built)
3. [Saga 模式与微服务编排](#3-saga-模式与微服务编排)
4. [CQRS 库选型：MediatR、Brighter、Wolverine](#4-cqrs-库选型)
5. [强类型 ID：ardalis StronglyTypedId vs Vogen](#5-强类型-id)
6. [Result 模式库对比](#6-result-模式库对比)
7. [Domain Event vs Integration Event](#7-domain-event-vs-integration-event)
8. [Value Object：record vs 自定义类](#8-value-objectrecord-vs-自定义类)
9. [Smart Enum：何时与如何用](#9-smart-enum)
10. [Repository 模式：with/without Specification、UoW](#10-repository-模式)
11. [OpenTelemetry for .NET 最佳实践](#11-opentelemetry-for-net)
12. [Polly v8 ResiliencePipeline](#12-polly-v8-resiliencepipeline)
13. [FluentValidation 11/12 新特性](#13-fluentvalidation-1112-新特性)
14. [MassTransit 8.x 最新特性](#14-masstransit-8x-最新特性)
15. [HTTP 客户端：Refit vs HttpClientFactory vs Typed Client](#15-http-客户端)
16. [Vertical Slice vs Clean vs DDD 架构](#16-vertical-slice-vs-clean-vs-ddd)
17. [DDDJNet 综合建议清单](#17-dddjnet-综合建议清单)

---

## 1. Specification 模式 (ardalis/Specification)

### 1.1 现状（截至 2025-08）

ardalis/Specification 已发布 **9.3.1**（2025-08-24），主分支最近一次提交是 2025-11-26。维护者明确将该库定位为**查询规范（Query Specification）**，而非 Eric Evans / Martin Fowler 原始意义上的"业务规则规范"。

> "This library implements query specifications. The main goal is to extract common queries into separate constructs, and apply them for different providers." —— ardalis 维护者

**关键启示**：当前 `ISatisfiedBy` / 组合规范（AND/OR/NOT）功能被故意**未实现**，因为库为查询做了大量优化（基准测试显示 ~0.5% 开销），加入 in-memory 组合会引入不可接受的内存分配（10KB+）。

### 1.2 核心 API

```csharp
// 1) 单结果规范
public class OrderByIdSpec : SingleResultSpecification<Order>
{
    public OrderByIdSpec(OrderId id) =>
        Query.Where(o => o.Id == id)
             .Include(o => o.Lines)
             .Include("Customer.Addresses");
}

// 2) 多结果 + 动态过滤
public class OrdersByFilterSpec : Specification<Order>
{
    public OrdersByFilterSpec(OrderFilter f)
    {
        Query.Include(o => o.Lines)
             .Where(o => o.CreatedAt >= f.From, f.From.HasValue)
             .Where(o => o.CreatedAt <= f.To,   f.To.HasValue)
             .Where(o => o.Status == f.Status, f.Status.HasValue)
             .OrderByDescending(o => o.CreatedAt)
             .TagWith("OrdersByFilterSpec");  // 调试神器
    }
}

// 3) 仓储接口
public interface IRepositoryBase<T> where T : class
{
    Task<T?> GetBySpecAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<List<T>> ListAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<int> CountAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task<int> UpdateAsync(T entity, CancellationToken ct = default);
    Task<int> DeleteAsync(T entity, CancellationToken ct = default);
}
```

### 1.3 最佳实践

| 实践 | 说明 |
|---|---|
| **一个规范 = 一个业务概念** | 不要把"客户 + 订单 + 物流"塞进同一个 `Specification` |
| **优先强类型 Include** | `.Include(x => x.Addresses)` 优于字符串路径 |
| **使用 TagWith** | 复杂查询加 `TagWith("xxx")` 方便在 SQL Profiler 中定位 |
| **规范应放在 Domain 层** | 体现"领域查询意图"，与 Entity 共同组成领域模型 |
| **不用于内存判定** | 不要用 `IsSatisfiedBy` 做业务规则校验（开销过大） |

### 1.4 DDDJNet 建议

✅ **采用 ardalis/Specification 9.x 作为仓储查询的统一抽象**；对必须做"业务规则组合"的场景，单独引入 `CSharpFunctionalExtensions.Specification` 或自建薄包装，不要混用。

---

## 2. Outbox 模式：CAP、MassTransit、Brighter、Self-built

### 2.1 双写问题回顾

```
1. Save Order (DB commit OK)
2. Publish OrderCreated → Broker 不可用
3. 系统进入不一致状态
```

Outbox 模式通过**将消息与业务数据写入同一数据库事务**，由独立调度器读取并投递到 Broker 来根除该问题。

### 2.2 三大实现路径

| 方案 | 优势 | 劣势 | 适用场景 |
|---|---|---|---|
| **MassTransit EF Outbox** | 与 EF Core / MassTransit 深度集成；In-Memory Outbox 也支持 Saga | 强依赖 MassTransit | 已选 MT 体系 |
| **CAP** | 独立库，不绑定消息框架；支持多 DB / 多 Broker | 配置较重；事件表结构不可改 | 微服务、跨语言 |
| **Brighter Outbox** | 与 Brighter 命令管道天然融合 | 必须使用 Brighter | CQRS + Task Queue |
| **自研** | 灵活、可控 | 需自己实现轮询、锁、重试、清理 | 极致定制 |

### 2.3 MassTransit EF Outbox 实战

```csharp
services.AddMassTransit(x =>
{
    x.AddEntityFrameworkOutbox<OrderDbContext>(o =>
    {
        o.QueryDelay = TimeSpan.FromSeconds(1);
        o.DuplicateDetectionWindow = TimeSpan.FromMinutes(5);
        o.UsePostgres();
        o.UseBusOutbox();   // 重要：使用 In-Memory Outbox 兜底
    });

    x.UsingRabbitMq((ctx, cfg) => cfg.ConfigureEndpoints(ctx));
});

// 业务代码无需感知 Outbox
await _publishEndpoint.Publish(new OrderCreated(order.Id));
await _dbContext.SaveChangesAsync();   // 业务 + Outbox 同一事务
```

> In-Memory Outbox 保证：业务处理成功之前消息**不**会被发送。配合 EF Outbox，发送与持久化原子化。

### 2.4 DDDJNet 建议

- 默认走 **MassTransit EF Outbox**（如果选 MT）
- 对 SAGA 流程**必须同时开启 In-Memory Outbox + EF Outbox**（避免消息已发但 DB 写失败的回退难题）
- 写 Outbox 消息时，Payload 必须可**重发幂等**（下游消费者应基于 EventId 幂等）

---

## 3. Saga 模式与微服务编排

### 3.1 两种编排方式

| 维度 | 编排 (Orchestration) | 编舞 (Choreography) |
|---|---|---|
| 中央协调者 | 有（Saga 实例） | 无 |
| 状态可观测性 | 高（Saga 表是真相源） | 低（事件流式） |
| 适合场景 | 复杂长事务、需补偿 | 简单流、fan-out 多订阅者 |
| 实现 | MassTransit State Machine / Temporal / Step Functions | 纯事件流 |

### 3.2 MassTransit State Machine v8.3+ 关键点

```csharp
public class OrderStateMachine : MassTransitStateMachine<OrderState>
{
    public State Submitted { get; set; }
    public State AwaitingPayment { get; set; }
    public State Completed { get; set; }

    public Event<OrderSubmitted> Submit { get; set; }
    public Event<PaymentSucceeded> PaymentOk { get; set; }

    public OrderStateMachine()
    {
        InstanceState(x => x.CurrentState);

        Initially(
            When(Submit)
                .Then(ctx => ctx.Saga.OrderId = ctx.Message.OrderId)
                .TransitionTo(AwaitingPayment)
                .Publish(ctx => new ProcessPayment(ctx.Saga.OrderId)));

        During(AwaitingPayment,
            When(PaymentOk)
                .TransitionTo(Completed)
                .Finalize());
    }
}
```

**持久化要点（v8.3+）**：

- 同一 Consume 上下文内多次 `TransitionTo` **只在最后持久化一次**（官方明文）
- 想做"每步一个 checkpoint"，必须用 Scheduler 自我投递产生新消息边界
- 必须开启 **Pessimistic Concurrency + In-Memory Outbox** 才能避免重复消息导致的双重副作用
- v8.3 起引入 `JobConsumer<T>`，可保存 Job 状态以支持取消/重试

### 3.3 Temporal vs MassTransit

| 维度 | MassTransit | Temporal |
|---|---|---|
| 部署复杂度 | 进程内 | 需 Temporal Server |
| 多语言 | 主要是 .NET | 任意语言 |
| 长期任务（小时/天） | 用 Scheduler 扩展 | 天然支持 |
| 学习曲线 | 中 | 高（Workflow DSL） |

### 3.4 DDDJNet 建议

- **短事务 < 5min**：MassTransit State Machine + EF Core Saga
- **长事务或跨团队/语言**：Temporal 或 AWS Step Functions
- 不论哪种，**事件溯源 + 幂等消费者** 不可省

---

## 4. CQRS 库选型

### 4.1 三方对比（2026 视角）

| 特性 | MediatR | Wolverine | Brighter |
|---|---|---|---|
| License | **2025 起转商业**（年收入 < $1M 仍免费） | MIT (JasperFx) | MIT (Paramore) |
| 处理方式 | 反射 + 动态委托 | **运行时代码生成**（~30ns/调用） | 反射 + Pipeline 行为 |
| Outbox 内建 | ❌ 需手搓 | ✅ | ✅ |
| Saga / State Machine | ❌ | ✅ | ❌（外部服务） |
| 分布式消息 | ❌（需搭配 MT） | ✅ | ✅ |
| 学习曲线 | 低 | 中 | 中 |
| 性能 | 基线 | MediatR 的 70× | 中 |

> ⚠️ 2024-2025 年间 MediatR、AutoMapper、MassTransit 陆续转向商业许可或调整，企业选型必须重新评估。

### 4.2 Wolverine 代码示意

```csharp
// 纯函数式 Handler（无接口、无基类）
public static class OrderHandler
{
    public static OrderSubmitted Handle(PlaceOrder cmd, IDocumentSession session)
    {
        session.Store(new Order(cmd.OrderId));
        return new OrderSubmitted(cmd.OrderId);   // 级联消息自动发送
    }
}

// Program.cs
builder.Host.UseWolverine(opts =>
{
    opts.UseEntityFrameworkCoreTransactions();
    opts.PersistMessagesWithSqlServer(connStr);
    opts.Policies.UseDurableLocalQueues();
});
```

### 4.3 DDDJNet 建议

- **新项目首选 Wolverine**：性能 + 统一 API + 内建 Outbox
- **Brighter**：适合"重度依赖 Task Queue + 关注可观测性"的金融/政务场景
- **MediatR**：若已商业授权或接受付费 license，可继续使用

---

## 5. 强类型 ID

### 5.1 两强对比

| 维度 | ardalis StronglyTypedId 1.x | Vogen |
|---|---|---|
| 输出 | Source Generator（partial struct） | Source Generator（partial struct/class） |
| EF Core 集成 | `Template.Guid-EFCore` 模板 | `[ValueObject]` + `EFCoreValueConverter` |
| 严格性 | 编译期阻止 `new`、反射创建、default | 同左，且可作为结构体或类 |
| 验证 | 不支持 | 支持 `Validate` 函数 |
| 性能 | 与原生基本类型接近 | 同上 |
| 学习曲线 | 简单 | 略复杂 |

### 5.2 Vogen 用法

```csharp
[ValueObject<Guid>]
public readonly partial struct CustomerId { }

[ValueObject<string>(conversions: Conversions.EfCoreValueConverter)]
public partial class Email
{
    public static readonly Email NotSet = new("[NOT_SET]");
    private static Validation Validate(string v) =>
        v.Contains('@') ? Validation.Ok : Validation.Invalid();
}

// 全局 EF Core 转换器注册
[EfCoreConverter<Domain.CustomerId>]
[EfCoreConverter<Domain.Email>]
internal partial class VogenEfCoreConverters;

protected override void ConfigureConventions(ModelConfigurationBuilder b)
{
    base.ConfigureConventions(b);
    b.RegisterAllInVogenEfCoreConverters();
}
```

### 5.3 DDDJNet 建议

✅ **统一采用 Vogen**（支持验证 + EF Core 完整集成）作为强类型 ID 单一来源；为每种 ID 在 Domain 层提供 `From()` 工厂 + 验证规则。

---

## 6. Result 模式库对比

| 维度 | FluentResults | OneOf | ErrorOr | CSharpFunctionalExtensions |
|---|---|---|---|---|
| 错误累加 | ✅ 列表 | ❌ | ❌（首个错误） | ✅ |
| 类型安全 | 弱 | 强（discriminated union） | 中 | 中 |
| 学习曲线 | 中 | 低-中 | 低 | 中 |
| ASP.NET Core 适配 | 自定义 | 需手写 mapping | 内建 `ToProblem()` | 自定义 |
| 成熟度 | 高（库历史最长） | 高 | 中 | 中 |
| 适用 | 多错误验证 | 多分支返回 | 业务错误 + HTTP | 通用 |

### 6.1 ErrorOr 实践

```csharp
public async Task<ErrorOr<OrderResponse>> PlaceAsync(PlaceOrder cmd, CancellationToken ct)
{
    var customer = await _repo.GetByIdAsync(cmd.CustomerId, ct);
    if (customer is null)
        return Error.NotFound(code: "CUSTOMER_NOT_FOUND", description: "客户不存在");

    if (await _stock.IsOutOfStockAsync(cmd.Sku, ct))
        return Error.Conflict("OUT_OF_STOCK", "库存不足");

    var order = Order.Place(customer, cmd.Items);
    await _repo.AddAsync(order, ct);
    return new OrderResponse(order.Id);
}

// Controller
return result.Match(
    value => Results.Created($"/orders/{value.Id}", value),
    errors => errors.ToProblem());   // 统一 ProblemDetails 映射
```

### 6.2 DDDJNet 建议

- **业务层**（Application / Domain）用 **ErrorOr** —— 显式、HTTP 友好、ASP.NET Core 适配完整
- **基础设施 / 库代码**继续抛异常（如 SQL 异常、网络异常）
- **不要全项目统一 Result** —— 区分"可预期的业务失败"和"不可恢复的系统异常"

---

## 7. Domain Event vs Integration Event

### 7.1 核心区别

| 维度 | Domain Event | Integration Event |
|---|---|---|
| 范围 | 进程内，同一 Bounded Context | 跨进程、跨服务 |
| 传输 | MediatR / in-memory bus | 消息代理（Rabbit/Kafka/SB） |
| 持久性 | 否（默认） | 必须（Outbox 落库后投递） |
| 一致性 | 强（同事务） | 最终一致 |
| 重试 | 不需要 | 必需 + 幂等消费 |
| 典型代表 | `OrderPlacedDomainEvent` | `OrderPlacedIntegrationEvent` |

### 7.2 推荐事件模型

```csharp
// 1) Domain Event
public interface IDomainEvent
{
    DateTime OccurredAtUtc { get; }
}
public abstract record DomainEventBase : IDomainEvent
{
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}

// 2) Integration Event —— 必须含 EventId、SourceService、Version
public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTime OccurredAtUtc { get; }
    string SourceService { get; }
    int Version { get; }
}
public abstract record IntegrationEventBase : IIntegrationEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
    public required string SourceService { get; init; }
    public int Version { get; init; } = 1;
}

// 3) Domain → Integration 映射（防止事件 schema 泄漏）
public interface IIntegrationEventMapper<TDomain, TIntegration>
    where TDomain : IDomainEvent
    where TIntegration : IIntegrationEvent
{
    TIntegration Map(TDomain domainEvent);
}
```

### 7.3 DDDJNet 建议

- Domain Event 通过 MediatR/Wolverine `INotification` 派发；Integration Event 走 Outbox
- 严禁把 Integration Event 复用为 Domain Event，反之亦然
- Domain Event 命名**过去时**：`OrderPlaced`、`PaymentCaptured`
- Integration Event 必须含 `correlationId` + `causationId` 便于分布式追踪

---

## 8. Value Object：record vs 自定义类

### 8.1 .NET 官方指引

| 类型 | 何时用 |
|---|---|
| `record class` | 需要继承或类型较大；引用语义 + 不可变 |
| `record struct` | 小型自包含值；栈分配，零分配拷贝 |
| `class` | 可变状态 + 行为 + 身份（实体） |

**注意**：`record class` 默认不可变（`init`-only），`record struct` 默认**可写**，需加 `readonly` 才能不可变（设计上的有意区分）。

### 8.2 实战：VO 优先用 `readonly record struct`

```csharp
// 推荐：值对象
public readonly record struct Money(decimal Amount, string Currency)
{
    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException("货币不一致");
        return new Money(Amount + other.Amount, Currency);
    }
}

// 实体 —— 仍使用 class（EF Core 依赖引用相等）
public class Order
{
    public OrderId Id { get; private set; }
    public Money Total { get; private set; }
    // ...
}
```

### 8.3 DDDJNet 建议

- **VO 首选 `readonly record struct`**（栈分配、值语义、不可变）
- EF Core 实体**保持 class**（必须引用相等 + 变更追踪）
- 复杂 VO（需 EF Core 映射为列）可用 **Vogen** 生成值对象，规避手写冗余的 `Equals` / `GetHashCode`

---

## 9. Smart Enum

### 9.1 三种主流实现

| 库 | 实现方式 | 优势 | 缺点 |
|---|---|---|---|
| **Ardalis.SmartEnum** | 反射 + 基类 | 历史最久、生态完整（EF Core/Dapper/Json.NET） | 反射开销、必须继承基类 |
| **Thinktecture.Runtime.Extensions** | Source Generator | 零反射、编译期生成 | 学习曲线略高 |
| **手写 C# 12 enum + extension** | 原生 enum | 零依赖 | 无法附加行为/数据 |

### 9.2 推荐写法

```csharp
// 用 Ardalis.SmartEnum
public sealed class OrderStatus : SmartEnum<OrderStatus>
{
    public static readonly OrderStatus Pending   = new(nameof(Pending), 1);
    public static readonly OrderStatus Confirmed = new(nameof(Confirmed), 2);
    public static readonly OrderStatus Cancelled = new(nameof(Cancelled), 3);

    private OrderStatus(string name, int value) : base(name, value) { }

    public bool CanTransitionTo(OrderStatus next) =>
        (this, next) switch
        {
            (Pending,   Confirmed) => true,
            (Pending,   Cancelled) => true,
            (Confirmed, Cancelled) => true,
            _ => false
        };
}
```

### 9.3 使用场景

- 状态机（订单状态、审批流）
- 业务类型（客户等级、订阅类型）
- **任何需要"枚举 + 行为 + 关联数据"** 的场景

### 9.4 DDDJNet 建议

✅ **采用 Ardalis.SmartEnum**（成熟、文档全）；状态机校验逻辑写在 enum 自身内部。

---

## 10. Repository 模式

### 10.1 2025 年最佳实践

- **始终配合 Specification**：把"查询什么"和"如何查"解耦
- **UoW 已被 EF Core 替代**：`DbContext` 本身就是 UoW；不要再造一个 `IUnitOfWork`
- **仓储只暴露必要方法**：`GetBySpecAsync` / `ListAsync` / `AddAsync` / `UpdateAsync` / `DeleteAsync`，避免方法爆炸
- **聚合根才配 Repository**：`IOrderRepository` 内部仍能加载 `Order.Lines`，但**不暴露** `IOrderLineRepository`

### 10.2 与 EF Core 的关系

```csharp
public class RepositoryBase<T> : IRepositoryBase<T> where T : class
{
    private readonly DbContext _db;
    public RepositoryBase(DbContext db) => _db = db;

    public async Task<T?> GetBySpecAsync(ISpecification<T> spec, CancellationToken ct)
    {
        var evaluator = SpecificationEvaluator.Default;
        var query = evaluator.GetQuery(_db.Set<T>().AsQueryable(), spec);
        return await query.FirstOrDefaultAsync(ct);
    }
}
```

### 10.3 DDDJNet 建议

- 仓储接口放在 **Domain** 层；实现放 **Infrastructure**
- 查询 90% 通过 Specification 表达；只有"按主键查"可以直接 `GetByIdAsync`
- 写操作**不要**走 Repository，直接用 `DbContext.Add/Update`（更易追踪审计字段）

---

## 11. OpenTelemetry for .NET

### 11.1 最佳实践（官方）

- 使用最新 `System.Diagnostics.Metrics`（无论 .NET 运行时版本）
- `Meter` 应该是 `static readonly` 单例
- `Meter.Name` 使用 UpperCamelCase + 点分（如 `MyCompany.MyProduct.MyLib`）
- 选择正确 Instrument：`Counter` / `Histogram` / `ObservableCounter` / `UpDownCounter`
- 限制标签基数（不要把 userId 作为 metric 标签）
- 内存预分配：使用 `RecordObservableInstruments` 等 API 减少分配

### 11.2 ASP.NET Core 集成

```csharp
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r
        .AddService(serviceName: "OrderService", serviceVersion: "1.0.0"))
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSource("OrderService.*")
        .AddOtlpExporter())             // 生产：OTLP + Collector
    .WithMetrics(m => m
        .AddAspNetCoreInstrumentation()
        .AddRuntimeInstrumentation()
        .AddOtlpExporter());

builder.Logging.AddOpenTelemetry(l => l.AddOtlpExporter());
```

### 11.3 生产建议

> 强烈推荐 **OTLP + Collector** 模式，避免应用与 vendor-specific exporter 强耦合。

```
[App] --OTLP--> [OTel Collector] --> [Jaeger/Prometheus/Datadog/...]
```

### 11.4 DDDJNet 建议

- Traces + Metrics + Logs **统一走 OTLP** → Collector
- 业务 Span 自定义：`ActivitySource.StartActivity("Order.Submit")`
- 与 Wolverine/MassTransit 集成时，框架已自动创建 Span；只需 `AddSource("MassTransit.*")` 即可

---

## 12. Polly v8 ResiliencePipeline

### 12.1 v8 核心变化

- "Policy" → **"Strategy"**
- `ResiliencePipelineBuilder` 组合 Retry / Circuit Breaker / Timeout / Hedging / Fallback
- 内建 **Telemetry**（通过 `DiagnosticSource` 输出）
- 零分配 API、低分配路径
- 无静态 API（提升可测试性）

### 12.2 标准 HTTP Pipeline

```csharp
builder.Services.AddHttpClient<OrderClient>(c =>
    {
        c.BaseAddress = new Uri("https://orders.svc");
    })
    .AddStandardResilienceHandler()       // 默认：retry + circuit + timeout
    .Configure(opt =>
    {
        opt.Retry.MaxRetryAttempts = 5;
        opt.Retry.BackoffType = DelayBackoffType.Exponential;
        opt.Retry.UseJitter = true;

        opt.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(10);
        opt.CircuitBreaker.FailureRatio = 0.2;
    });
```

### 12.3 Hedging 策略（高可用读）

```csharp
new ResiliencePipelineBuilder<HttpResponseMessage>()
    .AddHedging(new HedgingStrategyOptions<HttpResponseMessage>
    {
        MaxHedgedAttempts = 3,
        Delay = TimeSpan.FromSeconds(1),
        ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
            .Handle<HttpRequestException>()
            .HandleResult(r => (int)r.StatusCode >= 500)
    });
```

### 12.4 DDDJNet 建议

- 跨服务 HTTP 调用 → `AddStandardResilienceHandler()`（开箱即用）
- 关键读路径（低延迟）→ Hedging
- DB 调用 → 短超时 + 有限重试
- 所有 ResiliencePipeline 都接入 **OTel Telemetry** 输出事件

---

## 13. FluentValidation 11/12 新特性

### 13.1 11.x 主要变化

- **同步调用含异步规则会抛异常**（防止误用）
- `OnFailure` / `OnAnyFailure` 已移除
- `CascadeMode` 拆分为 `RuleLevelCascadeMode` + `ClassLevelCascadeMode`
- 移除 `ShouldHaveValidationErrorFor` / `ShouldNotHaveValidationErrorFor`（用 `TestValidate`）
- 必须 .NET 5+（11.12.0）

### 13.2 12.x 主要变化

- 移除 .NET 6/7/Standard 2.0 支持，最低 .NET 8
- 移除 `Transform` / `TransformForEach`（早已 deprecated）
- 移除 `CascadeMode.StopOnFirstFailure`
- **无新功能**，纯粹清理

### 13.3 推荐用法

```csharp
public class PlaceOrderValidator : AbstractValidator<PlaceOrder>
{
    public PlaceOrderValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;     // 同规则遇错即停
        ClassLevelCascadeMode = CascadeMode.Continue; // 不同规则继续

        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Sku).NotEmpty();
            item.RuleFor(i => i.Qty).GreaterThan(0);
        });
    }
}
```

### 13.4 DDDJNet 建议

- 锁定 **FluentValidation 12.x**（目标 .NET 8+）
- **不要** 用 Validator 做领域规则（属 Application 层输入校验）
- 与 MediatR `IPipelineBehavior<,>` 集成做自动校验

---

## 14. MassTransit 8.x 最新特性

### 14.1 关键版本变化

- v8.0：彻底移除 Automatonymous（旧名），统一为 `MassTransit` 单一包
- v8.3：**JobConsumer** 引入（支持长时间任务 + 状态保存 + 取消/重试）
- v8.4：`Durable Futures`（在 Broker 上等待 saga/工作流完成）
- v8.40（2025-Q1）：**匿名使用遥测**（可关闭：`x.DisableUsageTelemetry()` 或环境变量 `MASSTRANSIT_USAGE_TELMETRY=false`）
- 计划 **v9 转向商业许可**（2026 Q1 正式版）；v8 维护期至 2026 年底

### 14.2 主流新特性实战

```csharp
// 1) Job Consumer（长时间任务）
public class VideoConvertJob : IJobConsumer<ConvertVideo>
{
    public async Task Run(JobContext<ConvertVideo> ctx)
    {
        var jobState = ctx.GetJobState();   // 失败时恢复
        // 长任务执行
        ctx.SetJobState(jobState with { Progress = 50 });
    }
}

// 2) Usage Telemetry
services.AddMassTransit(x =>
{
    x.DisableUsageTelemetry();   // 显式 opt-out
});
```

### 14.3 DDDJNet 建议

- **2026 商业化前**仍可使用 v8；评估迁移到 **Wolverine**（避免许可风险）或接受 MassTransit v9
- 即便用 v8，也开启 `DisableUsageTelemetry` 避免无谓上行
- 任何 Saga/Consumer 必开 **In-Memory Outbox** + **EF Outbox**

---

## 15. HTTP 客户端

### 15.1 三种范式对比

| 范式 | 适用场景 | 优点 | 缺点 |
|---|---|---|---|
| **HttpClient 直接 new** | ❌ 不推荐 | 简单 | 端口耗尽 / DNS 缓存问题 |
| **IHttpClientFactory + Typed Client** | 中等复杂度 | DI 友好、生命周期管理、Polly 集成 | 需手写接口 |
| **IHttpClientFactory + Refit** | 大量外部 API | 声明式接口、自动生成实现 | 学习成本 |
| **IHttpClientFactory + Generated Client** | 极致性能 | 零反射、源生成 | 需 NSwag / Kiota |

### 15.2 Refit 实战

```csharp
public interface IOrderApi
{
    [Get("/orders/{id}")]
    Task<OrderDto> GetAsync(Guid id, CancellationToken ct);

    [Post("/orders")]
    Task<OrderDto> CreateAsync([Body] CreateOrderRequest req, CancellationToken ct);
}

// 注册
builder.Services
    .AddRefitClient<IOrderApi>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://orders.svc"))
    .AddStandardResilienceHandler();    // Polly v8 集成

// 使用
public class OrderClient(IOrderApi api) : IOrderClient
{
    public Task<OrderDto> GetAsync(Guid id, CancellationToken ct) =>
        api.GetAsync(id, ct);
}
```

### 15.3 选型决策

```
外部 API 数量 < 5     → Typed Client 手写
外部 API 数量 ≥ 5     → Refit（开发效率优先）
极致性能 / OpenAPI 全 → NSwag / Kiota Generated Client
```

### 15.4 DDDJNet 建议

- 内部服务间调用 → **Typed Client** + `AddStandardResilienceHandler`
- 第三方 API → **Refit**（如支付、地图、短信）
- 一律**不要** `new HttpClient()`，一律走 `IHttpClientFactory`

---

## 16. Vertical Slice vs Clean vs DDD

### 16.1 三种范式定位

| 维度 | Clean Architecture | Vertical Slice Architecture | DDD |
|---|---|---|---|
| 组织单位 | 技术层（Domain/App/Infra） | 业务功能（Feature1/Feature2/...） | 领域（Bounded Context） |
| 关注点 | 解耦框架 / 可测试性 | 端到端交付、减少跨文件改动 | 业务复杂度 + 通用语言 |
| 适用 | 大型企业系统、长期演进 | 中小型 / 微服务 / 快速迭代 | 复杂业务域 |
| 文件数 / 端点 | 平均 27 文件 / 348 行 | 平均 15 文件 / 260 行 | 视上下文而定 |
| 团队协作 | 各层并行 | 按 Feature 并行 | 跨职能团队 |

### 16.2 不冲突，而是叠加

```
DDD (战略设计)          决定 Bounded Context
Clean Architecture      决定 Context 内部的依赖方向
Vertical Slice          决定每个 Use Case 的代码组织
```

### 16.3 推荐混合方案（Jimmy Bogard 风格）

```text
src/
├── Orders/                                 ← Bounded Context (DDD)
│   ├── Domain/                             ← Entities, VOs, Domain Events
│   ├── Application/                        ← MediatR Handlers
│   ├── Infrastructure/                     ← EF Core, MT
│   └── Features/                           ← Vertical Slices
│       ├── PlaceOrder/
│       │   ├── PlaceOrderEndpoint.cs       ← Minimal API
│       │   ├── PlaceOrderCommand.cs
│       │   ├── PlaceOrderHandler.cs
│       │   ├── PlaceOrderValidator.cs
│       │   └── PlaceOrderSpec.cs           ← Specification
│       ├── ConfirmOrder/...
│       └── CancelOrder/...
├── Payments/                               ← 另一个 Bounded Context
└── Shared/                                 ← 跨 Context 共享（克制！）
```

### 16.4 DDDJNet 建议

✅ **DDD（战略）+ Vertical Slice（战术）+ Clean（依赖方向）**三者结合：
- 用 DDD 划 Bounded Context
- 用 Clean 的依赖方向（Domain 不依赖 Infrastructure）
- 在 Application / Features 层用 Vertical Slice 切分

---

## 17. DDDJNet 综合建议清单

### 17.1 强推荐（默认选择）

| 关注点 | 推荐方案 | 理由 |
|---|---|---|
| Specification | **ardalis/Specification 9.x** | 成熟、性能极佳 |
| 强类型 ID | **Vogen** | 支持验证 + EF Core 集成 |
| Value Object | **`readonly record struct`** | 零分配、值语义 |
| Smart Enum | **Ardalis.SmartEnum** | 生态完整 |
| Repository | **Repository + Specification**（放弃 UoW） | 简洁 |
| Result 模式 | **ErrorOr**（业务层） + 异常（基础设施） | ASP.NET Core 友好 |
| Domain Event | **MediatR/Wolverine `INotification`** | in-process |
| Integration Event | **MT EF Outbox + 自定义 Mapper** | 可靠性 |
| Saga | **MassTransit State Machine + In-Memory Outbox**（< 5min）；Temporal（> 5min） | 视时长 |
| Resilience | **`AddStandardResilienceHandler()`** | 一行启动 |
| Validation | **FluentValidation 12.x** + MediatR Pipeline Behavior | 分离关注 |
| Logging / Tracing | **OTLP + OTel Collector** | 厂商无关 |
| HTTP 客户端 | **Typed Client**（内部）+ **Refit**（外部） | 视规模 |
| 架构 | **DDD + Clean 依赖 + Vertical Slice** | 混合最优 |

### 17.2 谨慎决策（需权衡）

| 关注点 | 方案 A | 方案 B |
|---|---|---|
| CQRS / Mediator | **Wolverine**（性能 + 内建 Outbox） | **MediatR**（已商业化） / **Brighter**（金融级可观测） |
| Outbox | **MassTransit EF Outbox**（一体化） | **CAP**（独立库） |
| Saga 编排 | **MassTransit State Machine**（短事务） | **Temporal / Step Functions**（长事务） |
| 架构风格 | **VSA**（微服务 / 快速迭代） | **Clean**（大型长寿命系统） |

### 17.3 明确避免

- ❌ `new HttpClient()` —— 端口耗尽
- ❌ `2PC` 跨服务 —— CAP 不可行
- ❌ 在 Domain 层引用 EF Core / MassTransit
- ❌ 用异常做业务控制流
- ❌ 用 `record` 标记 EF Core 实体（破坏变更追踪）
- ❌ 同一 `ID` 类型在领域层用 `int`（应用强类型 ID）
- ❌ 在 Controller 直接写业务规则（应用层/Specification）
- ❌ Repository 暴露 `IQueryable`（泄漏 ORM）
- ❌ 不开 `Outbox` 就发布 Integration Event（双写问题）

### 17.4 标准项目骨架

```text
DDDJNet/
├── src/
│   ├── Core/                              ← 跨 Bounded Context 共享
│   │   ├── BuildingBlocks/                ← Vogen, SmartEnum, Result
│   │   └── Common/                        ← OpenTelemetry, Resilience
│   ├── Contexts/
│   │   ├── Orders/                        ← Bounded Context 1
│   │   │   ├── Orders.Domain/             ← 纯领域（无外部依赖）
│   │   │   ├── Orders.Application/        ← Handlers, Validators, Specs
│   │   │   ├── Orders.Infrastructure/     ← EF Core, Outbox, Repos
│   │   │   └── Orders.Api/                ← Endpoints, Program.cs
│   │   └── Payments/                      ← Bounded Context 2
│   └── Hosts/
│       └── OrderService/                  ← 部署单元
└── tests/
    ├── Orders.UnitTests/
    ├── Orders.IntegrationTests/           ← Testcontainers
    └── Architecture.Tests/                ← NetArchTest 强制依赖方向
```

### 17.5 落地检查清单（Pre-commit）

- [ ] Domain 层无 `Microsoft.EntityFrameworkCore.*` 引用
- [ ] Domain 层无 `Microsoft.AspNetCore.*` 引用
- [ ] 所有 ID 使用 Vogen 强类型
- [ ] 公开 API 必走 Result 模式（不抛业务异常）
- [ ] 所有 Integration Event 走 Outbox
- [ ] 所有跨服务调用经 `IHttpClientFactory`
- [ ] 所有 Repository 方法基于 Specification
- [ ] 所有 Saga 开启 In-Memory Outbox
- [ ] OTLP exporter 统一走 Collector
- [ ] Architecture test 验证依赖方向（NetArchTest / ArchUnitNET）

---

## 附录 A：关键库版本快照（2026-08）

| 库 | 最新稳定版 | License |
|---|---|---|
| ardalis/Specification | 9.3.1 | MIT |
| ardalis/SmartEnum | 3.x | MIT |
| ardalis/StronglyTypedId | 1.x | MIT |
| ardalis/Result | 0.x | MIT |
| Vogen | 5.x | MIT |
| MassTransit | 8.4.x（v9 商业化倒计时） | Apache-2.0（v8） |
| Wolverine | 2.x | MIT |
| Brighter | 9.9.x（10.x alpha） | MIT |
| CAP | 8.x | MIT |
| MediatR | 12.x（**商业 license**） | Commercial |
| FluentValidation | 12.x | Apache-2.0 |
| Polly | 8.x | BSD-3 |
| ErrorOr | 2.x | MIT |
| Thinktecture.Runtime.Extensions | 6.x | Apache-2.0 |
| CSharpFunctionalExtensions | 3.x | MIT |
| language-ext | 5.x | MIT |

## 附录 B：参考文献

1. [ardalis/Specification 官方仓库](https://github.com/ardalis/Specification)
2. [ardalis/SmartEnum 官方仓库](https://github.com/ardalis/SmartEnum)
3. [Vogen 官方文档](https://stevedunn.github.io/Vogen/overview.html)
4. [MassTransit Patterns - Transactional Outbox](https://masstransit.io/documentation/patterns/transactional-outbox)
5. [MassTransit Patterns - In-Memory Outbox](https://masstransit.io/documentation/patterns/in-memory-outbox)
6. [MassTransit Saga State Machine 指南](https://masstransit.io/documentation/patterns/saga/state-machine)
7. [Wolverine 官方文档 - Migrating to Wolverine](https://wolverinefx.io/guide/migrating-to-wolverine)
8. [Paramore.Brighter 官方仓库](https://github.com/BrighterCommand/Brighter)
9. [Microsoft .NET 官方 - Domain Events Design and Implementation](https://github.com/dotnet/docs/blob/main/docs/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation.md)
10. [Microsoft Learn - C# record types](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/records)
11. [Microsoft Learn - 构建可复原的 HTTP 应用](https://learn.microsoft.com/zh-cn/dotnet/core/resilience/http-resilience)
12. [Polly 官方文档 - Migration v7→v8](https://www.pollydocs.org/migration-v8)
13. [Polly 官方文档 - Hedging strategy](https://www.pollydocs.org/strategies/hedging)
14. [FluentValidation 12.0 Upgrade Guide](https://docs.fluentvalidation.net/en/latest/upgrading-to-12.html)
15. [FluentValidation Collections 文档](https://docs.fluentvalidation.net/en/latest/collections.html)
16. [OpenTelemetry .NET Best Practices - Metrics](https://opentelemetry.io/docs/languages/dotnet/metrics/best-practices/)
17. [Petabridge - The Easiest Way to Do OpenTelemetry in .NET](https://petabridge.com/blog/easiest-opentelemetry-dotnet-otlp-collector/)
18. [Refit 官方仓库](https://github.com/reactiveui/refit)
19. [Microsoft Learn - IHttpClientFactory](https://learn.microsoft.com/aspnet/core/fundamentals/http-requests)
20. [Thinktecture - Smart Enums: Beyond Traditional Enumerations in .NET](https://www.thinktecture.com/en/net/smart-enums-beyond-traditional-enumerations-in-dotnet/)
21. [Thinktecture - Discriminated Unions in .NET](https://github.com/PawelGerr/Thinktecture.Runtime.Extensions/wiki/Discriminated-Unions-Representation-of-Alternative-Types-in-dotnet)
22. [language-ext - How to handle errors in a functional way](https://github.com/louthy/language-ext/wiki/How-to-handle-errors-in-a-functional-way/08290efe40b7761b3def7f8823c865542e3292f0)
23. [Practical Functional Programming in C#: Using Option and Result Patterns](https://www.npiontko.pro/2025/02/09/language-ext)
24. [ErrorOr vs OneOf vs FluentResults in .NET (2026)](https://codingdroplets.com/erroror-vs-oneof-vs-fluentresults-dotnet-result-pattern)
25. [Domain Events vs Integration Events in .NET](https://codingdroplets.com/domain-events-vs-integration-events-dotnet)
26. [MediatR vs Wolverine vs Brighter (2026)](https://codingdroplets.com/mediatr-vs-wolverine-vs-brighter-in-net-which-mediator-should-your-team-use-in-2026)
27. [Best Libraries for ASP.NET Core in 2026 (Mukesh Murugan)](https://codewithmukesh.com/blog/best-libraries-for-aspnet-core/)
28. [Outbox Pattern in .NET (OneUptime, 2026-01)](https://oneuptime.com/blog/post/2026-01-26-dotnet-outbox-pattern/view)
29. [Workflow Orchestration for .NET on AWS: Step Functions vs DIY Sagas](https://developersvoice.com/blog/aws/step_functions_vs_masstransit_sagas/)
30. [The Dual-Write Trap: Why Your Microservices Need the Outbox Pattern](https://byrodovalho.com/the-dual-write-trap-why-your-microservices-need-the-outbox-pattern)

---

> **报告生成时间**：2026-08-08  
> **目标框架**：DDDJNet（基于 .NET 8+ / 9 / 10）  
> **适用场景**：DDD 领域驱动设计的 .NET 企业级应用 / 平台开发  
> **字数**：约 8,000+ 字（含代码示例）
