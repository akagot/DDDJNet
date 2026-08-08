<div align="center">

# ❓ DDDJNet 常见问题解答

### 100+ 问答，覆盖从入门到进阶的全部坑点

[⬅️ 返回 README](../README.md) · [📘 架构文档](./ARCHITECTURE.md) · [🛠️ 实战教程](./TUTORIAL.md)

</div>

---

## 📑 目录

- [1. 入门问题](#1-入门问题)
- [2. 安装与配置](#2-安装与配置)
- [3. 领域层](#3-领域层)
- [4. 应用层](#4-应用层)
- [5. 基础设施层](#5-基础设施层)
- [6. API 层](#6-api-层)
- [7. 错误处理](#7-错误处理)
- [8. 性能](#8-性能)
- [9. 测试](#9-测试)
- [10. 微服务](#10-微服务)
- [11. 可观测性](#11-可观测性)
- [12. 部署](#12-部署)
- [13. 故障排查](#13-故障排查)
- [14. 贡献](#14-贡献)
- [15. 社区](#15-社区)
- [16. 未来规划](#16-未来规划)
- [17. 新版特性 FAQ（v0.3+）](#17-新版特性-faqv03)

> **图例**：❓ 概念 · 🔧 操作 · 🐛 问题 · 💡 技巧

---

## 1. 入门问题

### Q1：什么是 DDDJNet？❓

DDDJNet 是一个**面向 .NET 10 的领域驱动设计（DDD）+ 微服务开发框架**，遵循严格的 Clean Architecture 分层（Domain / Application / Infrastructure / API），以"教学 + 现代 + 永远 MIT"为核心理念。它不是另一个 ABP 复刻，而是**为想学 DDD、想用 .NET 最新栈、又不想被商业授权绑架**的团队量身打造的脚手架。框架内置 3 个示范 Bounded Context（Ordering / Inventory / Coupon），并提供 50+ 单元测试和 15+ 篇文档。

### Q2：DDDJNet 和 ABP 有什么区别？❓

ABP 是一个**商业化、生态完整、面向企业 SaaS**的重量级框架；DDDJNet 是一个**MIT、面向教学、永远跟最新 .NET**的轻量级框架。具体差异：

| 维度 | DDDJNet | ABP |
|------|---------|-----|
| 许可证 | 永久 MIT | 社区版 MIT / 商业版付费 |
| DDD 纯度 | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐ |
| 多租户 / SaaS | 不内置 | 商业版内置 |
| 模板代码量 | 极少 | 较多 |
| 学习曲线 | 平缓 | 较陡 |
| .NET 版本 | 永远最新（当前 .NET 10） | 滞后 1-2 个版本 |

详见 [COMPARISON.md](./COMPARISON.md)。

### Q3：DDDJNet 和 Furion 有什么区别？❓

Furion 是国内知名的"约定大于配置"框架，以"开箱即用"著称。DDDJNet 的差异：

- **风格**：DDDJNet 是 Clean Arch + DDD；Furion 是约定优先。
- **微服务**：DDDJNet 内置 .NET Aspire 编排；Furion 需自己组装。
- **DDD 纯度**：DDDJNet ⭐⭐⭐⭐⭐；Furion ⭐⭐（更多像传统三层 + 一些 DDD 元素）。
- **目标用户**：DDDJNet 偏架构师/进阶；Furion 偏快速交付。

### Q4：DDDJNet 能用来做什么？❓

- 🏢 **企业业务中后台**：订单、库存、CRM、ERP 等长期演进的复杂系统
- 🛰️ **微服务拆分**：从单体起步，逐步拆分成多个 Bounded Context
- 🎓 **DDD 教学**：每行代码都带"为什么"的注释，注释密度极高
- 🚀 **现代化重写**：把老 MVC/WebForm 项目按 DDD 模式重写
- 🧪 **新项目脚手架**：30 分钟跑起来一个分层清晰、测试友好的项目

### Q5：DDDJNet 的学习曲线如何？💡

如果你：

- ✅ 熟悉 C# 和 ASP.NET Core 基础 → **1-2 天** 跑通示例
- ✅ 了解 DDD 基本概念 → **3-5 天** 理解全部设计
- ✅ 是 DDD 老兵 → **半天** 就能上手，按团队规范裁剪

推荐阅读顺序：[GETTING-STARTED.md](./GETTING-STARTED.md) → [PHILOSOPHY.md](./PHILOSOPHY.md) → [ARCHITECTURE.md](./ARCHITECTURE.md) → [PATTERNS.md](./PATTERNS.md)。

### Q6：使用 DDDJNet 必须懂 DDD 吗？❓

不是强制的，但你需要懂**基本概念**（Entity / Aggregate / Value Object / Repository），否则可能写出"伪 DDD"——比如把领域层写成贫血模型。DDDJNet 提供了 [TUTORIAL.md](./TUTORIAL.md) 从零讲解，推荐先用半天时间把"为什么要 DDD"想清楚再上手。

### Q7：DDDJNet 名字的由来？❓

**D**omain **D**riven **D**esign + **J**ust **Net** = DDDJNet。也谐音"滴滴答答网络"，寓意框架"持续、可靠、连通"。

### Q8：DDDJNet 的核心设计理念是什么？❓

三大原则：

1. **分层纪律**：领域层零外部依赖（除 Microsoft.Extensions.Logging.Abstractions），EF Core 绝不能渗透到 Domain。
2. **约定优于配置**：Result 模式、错误码、API 路由、模块划分都有默认约定，团队不需要反复争论。
3. **教学友好**：每个文件、每个方法、每个公开 API 都有 XML 注释和"为什么这么写"的内部注释。

### Q9：DDDJNet 包含哪些模块？🔧

按 NuGet 分包发布：

- `DDDJNet.Domain`：聚合根、实体、值对象、领域事件、规约
- `DDDJNet.Application`：CQRS、MediatR Handler、Pipeline、FluentValidation
- `DDDJNet.Infrastructure`：EF Core、Redis、Outbox、健康检查
- `DDDJNet.ServiceDefaults`：Aspire 编排、OpenTelemetry、Resilience
- `DDDJNet.Shared`：Result、Error、ProblemDetails、通用工具

### Q10：DDDJNet 是开源的吗？商业项目能用吗？❓

**永久 MIT 协议**，可以无限制商用、修改、私有化、重新分发，无任何附加条款。如果你需要：

- 🎓 **企业内训** → 联系 hello@dddjnet.com
- 🚀 **商业支持** → 联系 hello@dddjnet.com
- 🛠️ **二次定制** → 联系 hello@dddjnet.com

---

## 2. 安装与配置

### Q11：DDDJNet 支持哪些 .NET 版本？🔧

DDDJNet v0.2.x 要求 **.NET 10 (LTS)**，未来 v1.0 将同时支持 .NET 10 / 11。下表为兼容性矩阵：

| DDDJNet | .NET 最低版本 | .NET 推荐版本 |
|---------|--------------|--------------|
| 0.1.x   | .NET 8       | .NET 8       |
| 0.2.x   | .NET 9       | .NET 10      |
| 1.0.x（计划） | .NET 10  | .NET 11  |

详见 [GETTING-STARTED.md § 环境要求](./GETTING-STARTED.md#-环境要求)。

### Q12：推荐什么 IDE？🔧

- 🥇 **Visual Studio 2022 17.10+** 或 **Visual Studio 2026 Insiders**
- 🥈 **JetBrains Rider 2024.3+**
- 🥉 **VS Code + C# Dev Kit**

所有 IDE 都能享受 DDDJNet 的 XML 注释智能提示。

### Q13：怎么从模板创建一个新项目？🔧

```bash
# 方式 1：从 GitHub 模板仓库（推荐）
gh repo create my-project --template DDDJNet/DDDJNet --private

# 方式 2：手动克隆
git clone https://github.com/DDDJNet/DDDJNet.git my-project
cd my-project
rm -rf .git
git init

# 方式 3：使用 dotnet new（v1.0 后提供）
dotnet new dddjnet -n MyProject
```

### Q14：必须用 Docker 吗？🔧

不是。DDDJNet 设计上"基础设施可替换"，你可以：

- 🐳 **Docker Compose**（推荐，零配置）
- 🐘 **本机 PostgreSQL / SQL Server / MySQL**（改连接串）
- 📁 **SQLite**（演示用，开箱即用）

详见 [GETTING-STARTED.md Q5](./GETTING-STARTED.md#-环境要求)。

### Q15：怎么配置数据库连接串？🔧

在 `appsettings.json` 中：

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Database=dddjnet;Username=postgres;Password=postgres"
  }
}
```

或在 `appsettings.Development.json` 覆盖。在代码中通过 `IOptions<DatabaseOptions>` 注入。

### Q16：怎么使用环境变量？🔧

DDDJNet 默认加载顺序：

1. `appsettings.json`
2. `appsettings.{ASPNETCORE_ENVIRONMENT}.json`
3. 环境变量（前缀 `ASPNETCORE_` 或自定义）
4. 命令行参数

```bash
export ConnectionStrings__Default="Host=prod-db;Database=myapp;Username=app;Password=xxx"
dotnet run
```

### Q17：怎么管理敏感配置（密码、密钥）？🔧

推荐组合方案：

- 🏠 **本地开发**：用 .NET User Secrets
  ```bash
  dotnet user-secrets set "ConnectionStrings:Default" "..."
  ```
- 🐳 **Docker**：用环境变量或 Docker Secrets
- ☁️ **生产**：用 K8s Secret / Vault / AWS Secrets Manager

**永远不要**把密码提交到 Git。DDDJNet 仓库自带 `.gitignore` 已排除 `appsettings.*.Local.json`。

### Q18：多环境怎么管理？🔧

```bash
# 设置环境
export ASPNETCORE_ENVIRONMENT=Production

# 配置文件会按以下顺序合并
appsettings.json                       # 公共
appsettings.Production.json            # 生产
appsettings.Production.Local.json      # 个人覆盖（git 忽略）
```

也可以在 K8s 中用 `ConfigMap` 挂载。

### Q19：怎么配置 HTTPS / 证书？🔧

```csharp
// Program.cs
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddHttpsDefaults();  // 开发用 ASP.NET Core dev cert
});

// 生产用真实证书
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(443, listenOptions =>
    {
        listenOptions.UseHttps("/etc/ssl/certs/myapp.pfx", "password");
    });
});
```

详见 [BEST-PRACTICES.md § 安全配置](./BEST-PRACTICES.md#-安全配置)。

### Q20：端口冲突怎么办？🐛

修改 `Properties/launchSettings.json` 或 Kestrel 配置：

```csharp
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5001);  // 改用 5001
});
```

或用环境变量：`ASPNETCORE_URLS=http://localhost:5001`。

### Q21：怎么配置健康检查端点？🔧

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database")
    .AddRedis("redis")
    .AddCheck<CustomHealthCheck>("custom");

app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready", new() { Predicate = check => check.Tags.Contains("ready") });
app.MapHealthChecks("/health/live", new() { Predicate = _ => false });
```

详见 [MICROSERVICES.md § 健康检查](./MICROSERVICES.md#健康检查)。

### Q22：怎么配置优雅停机？💡

```csharp
builder.Services.Configure<HostOptions>(options =>
{
    options.ShutdownTimeout = TimeSpan.FromSeconds(30);
});
```

DDDJNet 默认开启 K8s 优雅停机（SIGTERM 触发），等待 30 秒处理完存量请求。

### Q23：日志怎么初始化？🔧

```csharp
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.OpenTelemetry();
});
```

详见 [BEST-PRACTICES.md § 日志规范](./BEST-PRACTICES.md#-日志规范)。

### Q24：怎么启用配置热更新？💡

```json
{
  "Database": {
    "CommandTimeout": 30
  }
}
```

```csharp
builder.Services.Configure<DatabaseOptions>(
    builder.Configuration.GetSection("Database"));
```

`IOptionsSnapshot<T>`（Scoped）支持热更新；`IOptions<T>`（Singleton）不支持。

---

## 3. 领域层

### Q25：什么是聚合根（Aggregate Root）？❓

聚合根是 DDD 中**最强的边界**——一组相关对象的"根"，外部只能通过它访问内部对象。聚合根负责**守护不变量**（Invariant），即无论外部怎么调用，业务规则都不会被破坏。

```csharp
public class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public void AddItem(ProductId productId, int quantity, Money price)
    {
        if (Status != OrderStatus.Draft)
            throw new DomainException("只有草稿状态可以加商品");
        if (quantity <= 0)
            throw new DomainException("数量必须大于 0");

        _items.Add(new OrderItem(productId, quantity, price));
    }
}
```

### Q26：实体（Entity）和值对象（Value Object）有什么区别？❓

| 维度 | 实体 | 值对象 |
|------|------|--------|
| 标识 | 有 Id | 无 Id |
| 可变性 | 可变 | 不可变 |
| 相等性 | 按 Id | 按字段值 |
| 例子 | Order, Customer | Money, Email, Address |

口诀：**有 Id 看业务，无 Id 看属性。**

```csharp
// 值对象：不可变
public record Money(decimal Amount, string Currency)
{
    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException("币种不一致");
        return new Money(Amount + other.Amount, Currency);
    }
}
```

### Q27：领域事件（Domain Event）什么时候用？❓

当业务上发生"过去时态"的重要事实时，比如：

- 订单已创建（`OrderCreatedEvent`）
- 库存已预占（`StockReservedEvent`）
- 支付已完成（`PaymentCompletedEvent`）

```csharp
public class Order : AggregateRoot<OrderId>
{
    public static Result<Order> Place(/* ... */)
    {
        var order = new Order(/* ... */);
        order.RaiseDomainEvent(new OrderPlacedEvent(order.Id, order.Total));
        return order;
    }
}
```

详见 [PATTERNS.md § 领域事件](./PATTERNS.md#领域事件)。

### Q28：仓储（Repository）应该写在哪里？❓

**接口**写在 Domain 层（让领域层不依赖 ORM），**实现**写在 Infrastructure 层。

```csharp
// Domain 层
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct);
    Task AddAsync(Order order, CancellationToken ct);
}

// Infrastructure 层
public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;
    public OrderRepository(AppDbContext db) => _db = db;
    // ...
}
```

### Q29：规约模式（Specification）怎么用？❓

规约把"查询条件"封装成可组合的对象：

```csharp
public class OrdersForCustomerSpec : Specification<Order>
{
    private readonly CustomerId _customerId;
    public OrdersForCustomerSpec(CustomerId customerId) => _customerId = customerId;

    public override Expression<Func<Order, bool>> ToExpression()
        => o => o.CustomerId == _customerId;
}

// 用法
var orders = await _repo.FindAsync(new OrdersForCustomerSpec(customerId), ct);
```

详见 [PATTERNS.md § 规约模式](./PATTERNS.md#规约模式)。

### Q30：聚合根的 ID 用 `Guid` 还是 `long`？💡

DDDJNet **默认推荐强类型 ID + Guid**：

```csharp
public record OrderId(Guid Value);
public record CustomerId(Guid Value);
```

理由：

- 🛡️ **强类型**：编译期防错（不会把 `CustomerId` 误传成 `OrderId`）
- 🌍 **分布式友好**：Guid 可以在客户端生成，避免单点
- 🔀 **合并友好**：多数据源合并时不会冲突

如果一定要 `long` 雪花 ID，可以用框架提供的 `SnowflakeIdGenerator`。

### Q31：充血模型 vs 贫血模型？💡

**充血模型**（推荐）：领域对象既有数据又有行为。

```csharp
// ✅ 充血：业务逻辑在 Order 内
order.AddItem(productId, qty, price);
order.Submit();
```

**贫血模型**（反模式）：领域对象只是数据袋，所有逻辑在 Service 里。

```csharp
// ❌ 贫血：业务逻辑泄露到 Service
public class OrderService
{
    public void AddItem(Order order, /* ... */) { /* 直接改 order.Items */ }
}
```

DDDJNet 强制充血模型，PR 中若发现"纯 getter/setter"会被打回。

### Q32：领域层能引用 EF Core 吗？🐛

**绝对不能**。这是 DDDJNet 的"宪法"——违反的 PR 会被直接打回。理由：

- 领域层要可独立测试（不连 DB 就能跑）
- 领域层要跨项目复用（换 ORM 不动业务）
- 领域层要无 DB 验证业务

如果你的领域代码里出现了 `using Microsoft.EntityFrameworkCore;`，请重新设计。

### Q33：领域异常（DomainException）怎么用？❓

```csharp
public class DomainException : Exception
{
    public string Code { get; }
    public DomainException(string code, string message) : base(message)
        => Code = code;
}
```

应用层捕获后转为 `Result.Failure(Error.Domain(...))`，不要让领域异常穿透到 Controller。

### Q34：审计字段（CreatedAt、UpdatedAt）放哪里？💡

DDDJNet 提供了 `IAuditableEntity` 接口 + EF Core 自动填充：

```csharp
public class Order : AggregateRoot<OrderId>, IAuditableEntity
{
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
```

通过 `SaveChangesInterceptor` 自动写入，无需手动 `SetCreatedAt(...)`。

### Q35：软删除（Soft Delete）怎么实现？💡

```csharp
public interface ISoftDelete
{
    bool IsDeleted { get; }
    DateTime? DeletedAt { get; }
    string? DeletedBy { get; }
}
```

EF Core 全局查询过滤器：

```csharp
modelBuilder.Entity<Order>().HasQueryFilter(o => !o.IsDeleted);
```

需要查询已删除数据时用 `IgnoreQueryFilters()`。

### Q36：多租户（Multi-Tenancy）怎么实现？💡

DDDJNet v1.0 内置多租户支持：

```csharp
public class Order : AggregateRoot<OrderId>, IMultiTenant
{
    public TenantId TenantId { get; private set; }
}
```

通过 `TenantInterceptor` 自动注入 `TenantId` 到查询条件。详见 [BEST-PRACTICES.md § 多租户](./BEST-PRACTICES.md#-多租户)。

### Q37：领域事件总线（Domain Event Bus）是什么？❓

DDDJNet 提供了**进程内事件总线**（`IDomainEventDispatcher`）+ **分布式事件总线**（`IIntegrationEventDispatcher`）两层：

- **进程内**：在 `SaveChanges` 同一事务中触发，用于本 BC 内的副作用
- **分布式**：通过 Outbox 模式发布到 MQ，用于跨 BC 通信

详见 [MICROSERVICES.md § 事件总线](./MICROSERVICES.md#-事件总线)。

### Q38：领域服务（Domain Service）什么时候用？❓

当业务逻辑**不属于任何聚合根**时（比如跨聚合根的规则），用领域服务：

```csharp
public class PricingService
{
    public Money CalculateDiscount(Order order, Customer customer, Coupon coupon)
    {
        // 跨 Order / Customer / Coupon 的计算
    }
}
```

应用层注入 `PricingService`，调用它做计算。

### Q39：工厂方法（Factory Method）怎么写？❓

```csharp
public class Order : AggregateRoot<OrderId>
{
    // 私有构造
    private Order() { }

    // 公开工厂
    public static Result<Order> Place(CustomerId customerId, /* ... */)
    {
        // 验证 + 构造
        var order = new Order { CustomerId = customerId, /* ... */ };
        order.RaiseDomainEvent(new OrderPlacedEvent(order.Id));
        return Result.Success(order);
    }
}
```

避免 `new Order() { ... }` 直接构造，强制走工厂方法做验证。

### Q40：智能枚举（Smart Enum）怎么写？💡

```csharp
public class OrderStatus : SmartEnum<OrderStatus>
{
    public static readonly OrderStatus Draft = new(1, "Draft");
    public static readonly OrderStatus Placed = new(2, "Placed");
    public static readonly OrderStatus Paid = new(3, "Paid");
    public static readonly OrderStatus Cancelled = new(4, "Cancelled");

    public bool CanTransitionTo(OrderStatus next) => (Value, next.Value) switch
    {
        (1, 2) => true,  // Draft → Placed
        (2, 3) => true,  // Placed → Paid
        (2, 4) => true,  // Placed → Cancelled
        _ => false
    };

    private OrderStatus(int value, string name) : base(value, name) { }
}
```

详见 [PATTERNS.md § 智能枚举](./PATTERNS.md#智能枚举)。

---

## 4. 应用层

### Q41：什么是 CQRS？DDDJNet 怎么实现？❓

CQRS（Command Query Responsibility Segregation）即**读写分离**：

- **Command**：改变状态，返回 `Result`（成功/失败）
- **Query**：读取数据，返回 DTO

DDDJNet 用 **MediatR** 实现：

```csharp
// Command
public record CreateOrderCommand(CustomerId Customer, List<OrderItemDto> Items) : ICommand<Result<OrderId>>;

// Handler
public class CreateOrderHandler : ICommandHandler<CreateOrderCommand, Result<OrderId>>
{
    public async Task<Result<OrderId>> Handle(CreateOrderCommand cmd, CancellationToken ct)
    {
        // 业务编排
    }
}
```

详见 [PATTERNS.md § CQRS](./PATTERNS.md#cqrs)。

### Q42：MediatR 在 DDDJNet 里怎么用？🔧

```csharp
// 发送
await _mediator.Send(new CreateOrderCommand(...), ct);

// 通知（事件）
await _mediator.Publish(new OrderPlacedEvent(...), ct);

// 注入
public class MyService(IMediator mediator) { /* ... */ }
```

DDDJNet 自动注册所有 `IRequestHandler<,>` 和 `INotificationHandler<>`，无需手动 Add。

### Q43：Pipeline Behavior 是什么？怎么用？💡

Pipeline Behavior 是 MediatR 的"中间件"，可以拦截所有请求/通知，做横切关注点：

```csharp
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        _logger.LogInformation("Handling {Request}", typeof(TRequest).Name);
        var response = await next();
        _logger.LogInformation("Handled {Request}", typeof(TRequest).Name);
        return response;
    }
}

// 注册
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
```

DDDJNet 内置了 5 个 Behavior：Logging / Validation / Performance / Transaction / Idempotency。

### Q44：FluentValidation 怎么集成？🔧

```csharp
public class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.Customer).NotEmpty();
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).SetValidator(new OrderItemValidator());
    }
}

// 启动自动注册
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderValidator>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
```

校验失败会自动转为 `Result.Failure(Error.Validation(...))`。

### Q45：DTO 映射用什么？AutoMapper 还是 Mapster？💡

DDDJNet **默认推荐 Mapster**（性能更好，配置更少）：

```csharp
public class OrderMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Order, OrderDto>()
            .Map(d => d.Total, s => s.Items.Sum(i => i.Subtotal));
    }
}
```

如果你更熟悉 AutoMapper 也可以用，框架两者都支持。

### Q46：应用服务（Application Service）什么时候用？❓

DDDJNet **优先用 CQRS Handler** 而非 Application Service。两者关系：

- **Application Service**：传统 Service 类，方法粒度粗
- **CQRS Handler**：每个用例一个 Handler，粒度细

推荐：**Handler 优先**，Service 仅在 Handler 编排复杂时使用。

### Q47：事务边界（Transaction Boundary）放哪？💡

DDDJNet 提供了 `IUnitOfWork`，由 MediatR 的 `TransactionBehavior` 自动管理：

```csharp
public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(TRequest req, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        using var tx = await _uow.BeginAsync(ct);
        var response = await next();
        await _uow.CommitAsync(ct);
        return response;
    }
}
```

**Query** 不开事务（自动识别），**Command** 默认开启。

### Q48：幂等性（Idempotency）怎么保证？💡

```csharp
public record CreateOrderCommand(
    [property: IdempotencyKey] string IdempotencyKey,  // 客户端生成的 UUID
    CustomerId Customer
) : ICommand<Result<OrderId>>;
```

`IdempotencyBehavior` 会：

1. 收到请求时查 Redis 是否有相同 Key
2. 有则直接返回之前的结果
3. 没有则正常处理，缓存结果到 Redis（TTL 24h）

详见 [PATTERNS.md § 幂等性](./PATTERNS.md#幂等性)。

### Q49：应用层可以做鉴权吗？🔧

可以。DDDJNet 提供了 `[Authorize]` Attribute + Policy：

```csharp
[Authorize(Policy = "CanCreateOrder")]
public class CreateOrderHandler : ICommandHandler<...> { /* ... */ }
```

或更细粒度：

```csharp
public async Task<Result<OrderId>> Handle(CreateOrderCommand cmd, CancellationToken ct)
{
    var authResult = await _authorizationService.AuthorizeAsync(User, "CanCreateOrder");
    if (!authResult.Succeeded) return Result.Failure(Error.Forbidden());
}
```

### Q50：用户上下文（User Context）怎么传递？💡

```csharp
public interface ICurrentUser
{
    Guid? Id { get; }
    string? UserName { get; }
    IEnumerable<string> Roles { get; }
    bool IsAuthenticated { get; }
}
```

在 Handler 中注入 `ICurrentUser` 即可获取当前用户信息。

### Q51：多租户上下文怎么传递？💡

```csharp
public interface ICurrentTenant
{
    Guid? Id { get; }
    string? Name { get; }
    Task<bool> ChangeAsync(Guid tenantId);  // 切换租户
}
```

`TenantInterceptor` 自动把 `ICurrentTenant.Id` 注入 EF Core 查询。

### Q52：日志上下文（Log Context）怎么贯穿？💡

```csharp
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(...)
    {
        using (LogContext.PushProperty("Request", typeof(TRequest).Name))
        using (LogContext.PushProperty("UserId", _currentUser.Id))
        using (LogContext.PushProperty("TraceId", Activity.Current?.TraceId))
        {
            return await next();
        }
    }
}
```

这样所有日志都自动带上上下文。

### Q53：TraceId 怎么在应用层传递？💡

通过 `Activity.Current` 自动传递。如果需要显式：

```csharp
public interface ICorrelationIdAccessor
{
    string? CorrelationId { get; }
}
```

`CorrelationIdMiddleware` 读取 HTTP Header `X-Correlation-Id` 写入 HttpContext。

### Q54：应用层的依赖怎么管理？💡

应用层可以引用：

- ✅ DDDJNet.Domain
- ✅ DDDJNet.Shared
- ✅ MediatR / FluentValidation / Mapster
- ✅ Microsoft.Extensions.Logging.Abstractions
- ❌ EF Core / Redis / 任何基础设施
- ❌ ASP.NET Core

详见 [ARCHITECTURE.md § 依赖矩阵](./ARCHITECTURE.md#-依赖矩阵)。

### Q55：应用层能直接调用另一个 Handler 吗？❓

**可以但不推荐**。更优雅的方式是通过领域事件解耦：

```csharp
// A Handler
await _mediator.Publish(new OrderPlacedEvent(order.Id), ct);

// B Handler 自动收到
public class OrderPlacedHandler : INotificationHandler<OrderPlacedEvent>
{
    // 库存预占
}
```

如果确实需要直接调用，注入 `ISender` 即可。

### Q56：Handler 单元测试怎么写？🧪

```csharp
public class CreateOrderHandlerTests
{
    [Fact]
    public async Task CreateOrder_WithValidInput_ReturnsSuccess()
    {
        // Arrange
        var uow = Substitute.For<IUnitOfWork>();
        var repo = Substitute.For<IOrderRepository>();
        var handler = new CreateOrderHandler(uow, repo);
        var cmd = new CreateOrderCommand(/* ... */);

        // Act
        var result = await handler.Handle(cmd, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await repo.Received(1).AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
    }
}
```

详见 [TUTORIAL.md § Handler 测试](./TUTORIAL.md#-handler-测试)。

---

## 5. 基础设施层

### Q57：EF Core 怎么集成？🔧

```csharp
// Infrastructure 层
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("Default")));

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
```

详见 [ARCHITECTURE.md § Infrastructure](./ARCHITECTURE.md#5-infrastructure-层)。

### Q58：迁移（Migration）怎么生成和执行？🔧

```bash
# 添加迁移
dotnet ef migrations add InitialCreate --project src/DDDJNet.Infrastructure

# 应用迁移
dotnet ef database update --project src/DDDJNet.Infrastructure

# 生成 SQL 脚本
dotnet ef migrations script --idempotent -o migration.sql

# 在启动时自动迁移（推荐生产关闭）
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}
```

### Q59：Outbox 模式是什么？怎么用？❓

Outbox 把"业务写入"和"消息发送"合并到同一事务，解决分布式事务难题：

```csharp
// 1. 业务操作 + 写 Outbox
await _uow.BeginAsync(ct);
order.Place(...);  // 触发 OrderPlacedEvent
await _outbox.AddAsync(new OutboxMessage("OrderPlaced", payload), ct);
await _uow.CommitAsync(ct);

// 2. 后台轮询 Outbox 表发布到 MQ
public class OutboxProcessor : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var messages = await _outbox.GetUnpublishedAsync(100, ct);
            foreach (var msg in messages)
            {
                await _bus.PublishAsync(msg, ct);
                await _outbox.MarkAsPublishedAsync(msg.Id, ct);
            }
            await Task.Delay(TimeSpan.FromSeconds(5), ct);
        }
    }
}
```

详见 [MICROSERVICES.md § Outbox](./MICROSERVICES.md#-outbox-模式)。

### Q60：雪花 ID（Snowflake）怎么用？🔧

```csharp
public class OrderId : StronglyTypedId<Guid>
{
    public OrderId(Guid value) : base(value) { }
}

// 或用雪花
public class OrderId : StronglyTypedId<long>
{
    public static OrderId New() => new(SnowflakeIdGenerator.Next());
}
```

DDDJNet 内置 `SnowflakeIdGenerator`，需要配置 WorkerId：

```json
{
  "Snowflake": {
    "WorkerId": 1,
    "DataCenterId": 1
  }
}
```

### Q61：健康检查（Health Check）怎么写？🔧

```csharp
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly AppDbContext _db;
    public DatabaseHealthCheck(AppDbContext db) => _db = db;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct)
    {
        try
        {
            await _db.Database.CanConnectAsync(ct);
            return HealthCheckResult.Healthy("Database is OK");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Database error", ex);
        }
    }
}
```

详见 [MICROSERVICES.md § 健康检查](./MICROSERVICES.md#健康检查)。

### Q62：Redis 怎么用？💡

```csharp
// 注入
public class OrderService(IDistributedCache cache)
{
    public async Task<Order?> GetAsync(OrderId id, CancellationToken ct)
    {
        var key = $"order:{id}";
        var cached = await cache.GetStringAsync(key, ct);
        if (cached is not null) return JsonSerializer.Deserialize<Order>(cached);

        var order = await _repo.GetByIdAsync(id, ct);
        if (order is not null)
            await cache.SetStringAsync(key, JsonSerializer.Serialize(order),
                new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromMinutes(5) }, ct);
        return order;
    }
}
```

### Q63：拦截器（Interceptor）怎么写？💡

```csharp
public class AuditInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateAuditFields(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(...)
    {
        UpdateAuditFields(eventData.Context);
        return base.SavingChangesAsync(eventData, result, ct);
    }

    private void UpdateAuditFields(DbContext? context)
    {
        if (context is null) return;
        var entries = context.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);
        foreach (var entry in entries)
        {
            // 设置 CreatedAt / UpdatedAt / CreatedBy / UpdatedBy
        }
    }
}
```

### Q64：怎么切换数据库（PG → MySQL）？🔧

```csharp
// 1. 换包
// <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" />
<PackageReference Include="Pomelo.EntityFrameworkCore.MySql" />

// 2. 改一行
options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

// 领域层 / 应用层 / API 层**一行都不用动**。
```

### Q65：读写分离怎么配？💡

```csharp
// 配置多个连接串
"ConnectionStrings": {
  "Write": "Host=db-master;Database=app;...",
  "Read": "Host=db-replica;Database=app;..."
}

// 注入时区分
services.AddDbContext<WriteDbContext>(opt => opt.UseNpgsql(connStrings.Write));
services.AddDbContext<ReadDbContext>(opt => opt.UseNpgsql(connStrings.Read)
    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
```

### Q66：批量操作怎么写？💡

DDDJNet 推荐 [EFCore.BulkExtensions](https://github.com/borisdj/EFCore.BulkExtensions)：

```csharp
// 批量插入
await _db.BulkInsertAsync(orders, cancellationToken: ct);

// 批量更新
await _db.BulkUpdateAsync(orders, cancellationToken: ct);

// 批量删除
await _db.BulkDeleteAsync(orders, cancellationToken: ct);
```

详见 [BEST-PRACTICES.md § 批量操作](./BEST-PRACTICES.md#-批量操作)。

### Q67：值转换器（Value Converter）怎么写？💡

```csharp
// Money 存为 decimal + string
modelBuilder.Entity<Order>()
    .Property(o => o.Total)
    .HasConversion(
        v => v.Amount,
        v => new Money(v, "CNY"));

// 强类型 ID
modelBuilder.Entity<Order>()
    .Property(o => o.Id)
    .HasConversion(v => v.Value, v => new OrderId(v));
```

### Q68：全局查询过滤怎么配？💡

```csharp
// 软删除
modelBuilder.Entity<Order>().HasQueryFilter(o => !o.IsDeleted);

// 多租户
modelBuilder.Entity<Order>().HasQueryFilter(o => o.TenantId == _currentTenant.Id);

// 组合
modelBuilder.Entity<Order>().HasQueryFilter(o =>
    !o.IsDeleted && o.TenantId == _currentTenant.Id);
```

需要绕过时用 `.IgnoreQueryFilters()`。

---

## 6. API 层

### Q69：为什么用 Minimal API 而不是 MVC Controller？❓

DDDJNet **默认推荐 Minimal API**：

- 🚀 性能更好（~30% 提升）
- 🧹 代码更少（一个文件搞定）
- 🛣️ 路由更直观
- 🧪 测试更简单（直接调 lambda）

MVC Controller 也支持，按团队习惯。

### Q70：路由怎么命名？💡

DDDJNet 路由规范：

```
/api/{version}/{resource}/{action?}
```

示例：

```
POST   /api/v1/orders             创建订单
GET    /api/v1/orders/{id}        查询订单
PUT    /api/v1/orders/{id}        更新订单
DELETE /api/v1/orders/{id}        删除订单
GET    /api/v1/orders/{id}/items  查询订单明细
```

```csharp
app.MapPost("/api/v1/orders", async (CreateOrderCommand cmd, ISender sender, CancellationToken ct) =>
{
    var result = await sender.Send(cmd, ct);
    return result.IsSuccess ? Results.Created(...) : Results.BadRequest(result.Error);
});
```

### Q71：API 版本控制怎么实现？🔧

```csharp
// 1. 安装 Asp.Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1.0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

// 2. 路由携带版本
app.MapPost("/api/v{version:apiVersion}/orders", /* ... */);

// 3. Header 携带版本
// X-Api-Version: 1.0
```

详见 [BEST-PRACTICES.md § API 版本](./BEST-PRACTICES.md#-api-版本控制)。

### Q72：JWT 认证怎么配？🔧

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
```

### Q73：OAuth2 / OIDC 怎么集成？💡

```csharp
builder.Services.AddAuthentication()
    .AddOpenIdConnect(options =>
    {
        options.Authority = "https://your-idp.com";
        options.ClientId = "your-client-id";
        options.ClientSecret = "your-client-secret";
        options.ResponseType = "code";
    });
```

DDDJNet 推荐用 Duende IdentityServer / Keycloak / Auth0 作为 IdP。

### Q74：OpenAPI / Swagger 文档怎么生成？🔧

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "DDDJNet API", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "DDDJNet.Api.xml"));
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

### Q75：Scalar 替代 Swagger UI 怎么用？💡

```csharp
// Scalar 更现代
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();  // 访问 /scalar
}
```

详见 [BEST-PRACTICES.md § API 文档](./BEST-PRACTICES.md#-api-文档)。

### Q76：跨域（CORS）怎么配？🔧

```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("https://your-frontend.com")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

app.UseCors();
```

### Q77：限流（Rate Limiting）怎么配？🔧

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    {
        var userId = httpContext.User.Identity?.Name ?? "anonymous";
        return RateLimitPartition.GetFixedWindowLimiter(userId, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 100,
            Window = TimeSpan.FromMinutes(1)
        });
    });
});

app.UseRateLimiter();
```

### Q78：分页响应（Pagination）怎么返回？💡

```csharp
public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(Total / (double)PageSize);
    public bool HasNext => Page < TotalPages;
    public bool HasPrevious => Page > 1;
}

// Controller
app.MapGet("/api/v1/orders", async (int page, int pageSize, ISender sender, CancellationToken ct) =>
{
    var result = await sender.Send(new GetOrdersQuery(page, pageSize), ct);
    return Results.Ok(result);
});
```

### Q79：文件上传怎么处理？🔧

```csharp
app.MapPost("/api/v1/files", async (HttpRequest request, IFileStorage storage, CancellationToken ct) =>
{
    if (!request.HasFormContentType) return Results.BadRequest();
    var form = await request.ReadFormAsync(ct);
    var file = form.Files[0];

    var url = await storage.UploadAsync(file.OpenReadStream(), file.FileName, file.ContentType, ct);
    return Results.Ok(new { Url = url });
});
```

DDDJNet 内置 `IFileStorage` 支持本地 / S3 / OSS / MinIO。

### Q80：响应压缩怎么开？💡

```csharp
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});

app.UseResponseCompression();
```

### Q81：幂等性 Key 怎么传给 API？💡

```csharp
// 客户端
POST /api/v1/orders
Headers: { Idempotency-Key: 8c1f9a2e-... }
Body: { ... }

// 服务端
app.MapPost("/api/v1/orders", async (HttpContext ctx, CreateOrderCommand cmd, ISender sender, CancellationToken ct) =>
{
    ctx.Request.Headers.TryGetValue("Idempotency-Key", out var key);
    var cmdWithKey = cmd with { IdempotencyKey = key };
    // ...
});
```

`IdempotencyBehavior` 自动处理。

### Q82：WebSocket / SignalR 怎么用？💡

```csharp
builder.Services.AddSignalR();

app.MapHub<OrderHub>("/hubs/orders");

// 客户端连接
var connection = new HubConnectionBuilder()
    .WithUrl("/hubs/orders")
    .Build();
```

详见 [BEST-PRACTICES.md § 实时通信](./BEST-PRACTICES.md#-实时通信)。

---

## 7. 错误处理

### Q83：Result 模式怎么用？❓

`Result<T>` 是 DDDJNet 的核心约定，**禁止直接抛异常**穿透到 Controller：

```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public Error? Error { get; }

    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Failure(Error error) => new(false, default, error);
}

// 用法
public Result<OrderId> CreateOrder(CreateOrderCommand cmd)
{
    if (/* 校验失败 */)
        return Result.Failure<OrderId>(Error.Validation("Customer is required"));

    var order = Order.Place(...);
    return Result.Success(order.Id);
}
```

### Q84：Error 类型有哪些？❓

DDDJNet 内置 7 种 Error：

```csharp
Error.Validation("字段验证失败")
Error.NotFound("资源不存在")
Error.Conflict("冲突")
Error.Forbidden("禁止访问")
Error.Unauthorized("未认证")
Error.Domain("业务规则违反")
Error.Unexpected("未知错误")
```

可以自定义：

```csharp
public record CustomError(string Code, string Message) : Error(Code, Message, ErrorType.Failure);
```

### Q85：错误码 → HTTP 状态码怎么映射？🔧

```csharp
// ErrorType → HTTP StatusCode
Validation   → 400
NotFound     → 404
Conflict     → 409
Forbidden    → 403
Unauthorized → 401
Domain       → 422
Unexpected   → 500
```

映射在 `ExceptionHandlingMiddleware` 中自动处理。详见 [BEST-PRACTICES.md § 错误处理](./BEST-PRACTICES.md#-错误处理)。

### Q86：全局异常处理怎么写？🔧

```csharp
public class ExceptionHandlingMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        try
        {
            await next(context);
        }
        catch (DomainException ex)
        {
            await WriteProblemAsync(context, StatusCodes.Status422UnprocessableEntity, ex.Code, ex.Message);
        }
        catch (ValidationException ex)
        {
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Validation", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "Internal", "An error occurred");
        }
    }
}
```

### Q87：ProblemDetails 怎么用？❓

RFC 7807 标准的错误响应：

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Validation Error",
  "status": 400,
  "detail": "Customer is required",
  "instance": "/api/v1/orders",
  "traceId": "0HMQ5L2E5P3F4",
  "errors": {
    "Customer": ["The Customer field is required."]
  }
}
```

DDDJNet 默认输出 ProblemDetails 格式。

### Q88：业务异常和系统异常怎么区分？❓

| 类型 | 例子 | 处理方式 |
|------|------|----------|
| **业务异常** | 余额不足、库存不够、订单已取消 | `Result.Failure(Error.Domain(...))` |
| **校验异常** | 必填字段缺失、格式错误 | `Result.Failure(Error.Validation(...))` |
| **系统异常** | DB 断连、MQ 发送失败 | 直接抛异常，全局中间件捕获 |

业务异常**预期会发生**，返回给用户；系统异常**意外发生**，记录日志+告警。

### Q89：404 怎么统一处理？🔧

```csharp
app.UseStatusCodePages(async context =>
{
    if (context.HttpContext.Response.StatusCode == 404)
    {
        context.HttpContext.Response.ContentType = "application/problem+json";
        await context.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = 404,
            Title = "Not Found",
            Detail = $"Resource {context.HttpContext.Request.Path} not found"
        });
    }
});
```

### Q90：401 / 403 怎么处理？🔧

```csharp
// 401 - 未认证
app.UseStatusCodePages(async context =>
{
    if (context.HttpContext.Response.StatusCode == 401)
    {
        await context.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = 401,
            Title = "Unauthorized",
            Detail = "Authentication required"
        });
    }
});

// 403 - 已认证但无权限
// 在 Handler 中返回 Result.Failure(Error.Forbidden())
```

### Q91：500 错误怎么避免泄露敏感信息？💡

```csharp
catch (Exception ex)
{
    // 不要把 ex.Message 直接返回给客户端
    logger.LogError(ex, "Unhandled exception");

    var problem = new ProblemDetails
    {
        Status = 500,
        Title = "Internal Server Error",
        Detail = app.Environment.IsDevelopment() ? ex.Message : "An error occurred"
        // 生产环境不要返回 ex.Message！
    };
}
```

详见 [BEST-PRACTICES.md § 安全错误响应](./BEST-PRACTICES.md#-安全错误响应)。

### Q92：客户端怎么解析错误？💡

```typescript
// 客户端 SDK
async function callApi() {
  try {
    const response = await fetch('/api/v1/orders', { /* ... */ });
    if (!response.ok) {
      const problem = await response.json();
      switch (problem.status) {
        case 400: showValidationErrors(problem.errors); break;
        case 401: redirectToLogin(); break;
        case 404: showNotFound(); break;
        case 422: showBusinessError(problem.detail); break;
        default: showGenericError();
      }
      return;
    }
    return await response.json();
  } catch (e) { /* 网络错误 */ }
}
```

### Q93：错误重试（Retry）怎么配？💡

```csharp
builder.Services.AddResiliencePipeline("default", pipeline =>
{
    pipeline.AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        Delay = TimeSpan.FromSeconds(1),
        BackoffType = DelayBackoffType.Exponential
    });

    pipeline.AddCircuitBreaker(new CircuitBreakerStrategyOptions
    {
        FailureRatio = 0.5,
        SamplingDuration = TimeSpan.FromSeconds(10),
        MinimumThroughput = 5
    });
});
```

详见 [BEST-PRACTICES.md § 弹性](./BEST-PRACTICES.md#-弹性设计)。

### Q94：熔断降级（Circuit Breaker）怎么配？🔧

参考 Q93 的 CircuitBreaker 配置。当下游服务故障率超过 50%，自动熔断 10 秒，避免雪崩。

### Q95：多语言错误怎么实现？💡

```csharp
public class LocalizedError : Error
{
    public string ResourceKey { get; }
    public LocalizedError(string resourceKey) : base("Localized", "")
        => ResourceKey = resourceKey;
}

// 中间件根据 Accept-Language 翻译
if (error is LocalizedError le)
{
    var localized = _localizer[le.ResourceKey];
    problem.Detail = localized;
}
```

详见 [BEST-PRACTICES.md § 国际化](./BEST-PRACTICES.md#-国际化)。

### Q96：错误监控怎么接 Sentry？🔧

```csharp
builder.WebHost.UseSentry(options =>
{
    options.Dsn = builder.Configuration["Sentry:Dsn"];
    options.TracesSampleRate = 0.1;
    options.Environment = builder.Environment.EnvironmentName;
});
```

详见 [BEST-PRACTICES.md § 错误监控](./BEST-PRACTICES.md#-错误监控)。

---

## 8. 性能

### Q97：什么时候用 AsNoTracking？💡

```csharp
// 读场景（Query）：默认 AsNoTracking
var orders = await _db.Orders.AsNoTracking().ToListAsync(ct);

// 写场景（Command）：需要 Tracking 以便 EF 检测变更
var order = await _db.Orders.FirstAsync(o => o.Id == id, ct);
order.Cancel();  // EF 自动检测变更
await _db.SaveChangesAsync(ct);
```

DDDJNet 默认 Repository 读方法 `AsNoTracking()`，写方法不带。

### Q98：缓存策略有哪些？❓

| 策略 | 适用场景 | TTL |
|------|----------|-----|
| **Absolute（绝对过期）** | 数据每天定时刷新 | 24h |
| **Sliding（滑动过期）** | 长尾热点数据 | 5min |
| **Read-Through** | 缓存自动加载 | 1h |
| **Write-Through** | 写入同时更新缓存 | - |
| **Cache-Aside** | 手动维护缓存 | 灵活 |

DDDJNet 默认 **Cache-Aside**：

```csharp
public async Task<Order?> GetAsync(OrderId id, CancellationToken ct)
{
    var cached = await _cache.GetAsync<Order>($"order:{id}", ct);
    if (cached is not null) return cached;

    var order = await _repo.GetByIdAsync(id, ct);
    if (order is not null)
        await _cache.SetAsync($"order:{id}", order, TimeSpan.FromMinutes(5), ct);
    return order;
}
```

### Q99：异步编程要注意什么？💡

- ✅ **始终传 `CancellationToken`**：所有异步方法都加 `CancellationToken ct` 参数
- ✅ **配置超时**：每个外部调用配超时
- ✅ **避免 `async void`**：除了 Event Handler
- ✅ **ValueTask 优化**：高频调用用 `ValueTask<T>`

```csharp
public async Task<Result<OrderId>> Handle(CreateOrderCommand cmd, CancellationToken ct)
{
    using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
    cts.CancelAfter(TimeSpan.FromSeconds(5));  // 5 秒超时
    // ...
}
```

### Q100：批量操作怎么优化？🔧

```csharp
// ❌ N+1 查询
foreach (var id in orderIds)
{
    var order = await _repo.GetByIdAsync(id, ct);
    // ...
}

// ✅ 批量查询
var orders = await _repo.GetByIdsAsync(orderIds, ct);

// ✅ 批量更新
await _db.Orders
    .Where(o => orderIds.Contains(o.Id))
    .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, OrderStatus.Paid), ct);

// ✅ Bulk Insert
await _db.BulkInsertAsync(newOrders, cancellationToken: ct);
```

### Q101：什么时候用 `Include` 预加载？💡

```csharp
// 已知需要关联数据：用 Include
var order = await _db.Orders
    .Include(o => o.Items)
    .FirstAsync(o => o.Id == id, ct);

// 列表场景：用投影避免 Include
var orders = await _db.Orders
    .Select(o => new OrderDto(o.Id, o.CustomerName, o.Total))
    .ToListAsync(ct);
```

详见 [BEST-PRACTICES.md § EF Core 性能](./BEST-PRACTICES.md#-ef-core-性能)。

### Q102：怎么监控慢查询？💡

```csharp
// EF Core 拦截器
public class SlowQueryInterceptor : DbCommandInterceptor
{
    public override async ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command, CommandExecutedEventData eventData, DbDataReader result, CancellationToken ct = default)
    {
        if (eventData.Duration.TotalMilliseconds > 200)  // 慢查询阈值
            _logger.LogWarning("Slow query ({Duration}ms): {Sql}",
                eventData.Duration.TotalMilliseconds, command.CommandText);
        return await base.ReaderExecutedAsync(command, eventData, result, ct);
    }
}
```

### Q103：怎么用 MiniProfiler 调试？🔧

```csharp
builder.Services.AddMiniProfiler(options =>
{
    options.RouteBasePath = "/profiler";
    options.PopupRenderPosition = RenderPosition.BottomLeft;
}).AddEntityFramework();

app.UseMiniProfiler();
```

访问 `/profiler` 查看 SQL 详情。

### Q104：怎么用 BenchmarkDotNet 做基准测试？🔧

```csharp
[MemoryDiagnoser]
public class OrderQueryBenchmark
{
    [Benchmark]
    public async Task<Order?> QueryWithInclude()
    {
        return await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync();
    }

    [Benchmark]
    public async Task<OrderDto?> QueryWithProjection()
    {
        return await _db.Orders
            .Select(o => new OrderDto(o.Id, o.CustomerName, o.Total))
            .FirstOrDefaultAsync();
    }
}
```

### Q105：内存优化有什么技巧？💡

- 用 `Span<T>` / `Memory<T>` 处理大字符串/字节数组
- 用 `ArrayPool<T>` / `MemoryPool<T>` 复用缓冲区
- 用 `ValueTask<T>` 避免堆分配
- 避免 LINQ ToList() 后再 Count() —— 直接用 Count()
- 用 `StringBuilder` 拼接大字符串

### Q106：GC 调优怎么配？💡

```json
{
  "runtimeOptions": {
    "configProperties": {
      "System.GC.Server": true,
      "System.GC.Concurrent": true,
      "System.GC.HeapHardLimit": 536870912
    }
  }
}
```

或环境变量：`DOTNET_gcServer=1`

### Q107：连接池怎么调？💡

```json
{
  "ConnectionStrings": {
    "Default": "Host=...;Maximum Pool Size=100;Minimum Pool Size=10;Connection Idle Lifetime=300"
  }
}
```

`Maximum Pool Size` 默认 100，高并发可调到 200-500。

---

## 9. 测试

### Q108：DDDJNet 推荐的测试框架是？🔧

- 🥇 **xUnit**（首选）—— 简洁、并行、社区主流
- 🥈 **NUnit**（备选）—— 老牌、特性丰富
- 🥉 **MSTest**（备选）—— Visual Studio 内置

详见 [TUTORIAL.md § 测试](./TUTORIAL.md#-测试)。

### Q109：测试金字塔怎么理解？❓

```
        /\
       /  \         E2E Test (少量)
      /    \        - 覆盖关键用户旅程
     /------\
    /        \      Integration Test (适量)
   /          \     - 测试组件协作
  /------------\
 /              \  Unit Test (大量)
/________________\  - 业务逻辑、纯函数
```

DDDJNet 推荐比例：70% 单元 / 20% 集成 / 10% E2E。

### Q110：单元测试怎么写？🧪

```csharp
public class OrderTests
{
    [Fact]
    public void Place_WithEmptyItems_ReturnsFailure()
    {
        // Arrange
        var customerId = new CustomerId(Guid.NewGuid());

        // Act
        var result = Order.Place(customerId, items: Array.Empty<OrderItem>());

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("Order.EmptyItems");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_WithInvalidQuantity_ThrowsDomainException(int qty)
    {
        var order = /* 准备订单 */;
        Should.Throw<DomainException>(() => order.AddItem(productId, qty, price));
    }
}
```

### Q111：集成测试怎么写？🧪

```csharp
public class OrderApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    public OrderApiTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task Post_ReturnsCreated()
    {
        // Arrange
        var client = _factory.CreateClient();
        var cmd = new CreateOrderCommand(/* ... */);

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/orders", cmd);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }
}
```

### Q112：E2E 测试用什么工具？🔧

DDDJNet 推荐 [Playwright for .NET](https://playwright.dev/dotnet/)：

```csharp
await using var browser = await Playwright.CreateAsync().Chromium.LaunchAsync();
var page = await browser.NewPageAsync();
await page.GotoAsync("https://localhost:5001");
await page.ClickAsync("text=Sign In");
// ...
```

### Q113：测试覆盖率要求多少？❓

- 领域层：**100%**（必须）
- 应用层：**≥ 80%**
- 基础设施层：**≥ 60%**（主要测映射和拦截器）
- API 层：**端到端冒烟**就够了

```bash
# 生成覆盖率
dotnet test --collect:"XPlat Code Coverage"
reportgenerator -reports:coverage.xml -targetdir:coverage
```

### Q114：Testcontainers 怎么用？🔧

```csharp
public class DatabaseFixture : IAsyncLifetime
{
    public PostgresContainer Postgres { get; private set; } = default!;

    public async Task InitializeAsync()
    {
        Postgres = new PostgreSqlBuilder()
            .WithImage("postgres:16")
            .Build();
        await Postgres.StartAsync();
    }

    public async Task DisposeAsync() => await Postgres.DisposeAsync();
}

public class OrderRepositoryTests : IClassFixture<DatabaseFixture>
{
    // 真实数据库，但每次测试干净
}
```

### Q115：Mock vs Fake 怎么选？💡

- **Mock**（NSubstitute / Moq）：验证交互（"调用了 X 方法"）
- **Fake**（内存实现）：模拟行为（"返回 X"）

DDDJNet 优先用 **Fake**（更接近真实），Mock 只在需要验证交互时用。

### Q116：BDD / SpecFlow 怎么用？🔧

```gherkin
Feature: Place Order
  Scenario: Customer places an order successfully
    Given I am a logged-in customer
    When I place an order with 2 items
    Then the order should be created
    And I should receive an order confirmation
```

```csharp
[Binding]
public class PlaceOrderSteps
{
    [When(@"I place an order with (.*) items")]
    public async Task WhenIPlaceAnOrderWithItems(int count) { /* ... */ }
}
```

### Q117：测试命名规范？💡

格式：`MethodName_场景_期望结果`

```csharp
Place_WithEmptyItems_ReturnsFailure
AddItem_WithNegativeQuantity_ThrowsDomainException
Cancel_AfterShipped_ReturnsConflict
```

### Q118：AAA 模式（Arrange-Act-Assert）？💡

```csharp
[Fact]
public void Test()
{
    // Arrange - 准备
    var order = Order.Place(...);

    // Act - 执行
    var result = order.Submit();

    // Assert - 断言
    result.IsSuccess.ShouldBeTrue();
}
```

### Q119：FluentAssertions vs Shouldly？🔧

DDDJNet 默认用 **Shouldly**（更轻量、语法更自然）：

```csharp
result.IsSuccess.ShouldBeTrue();
result.Value.ShouldBeOfType<OrderId>();
order.Status.ShouldBe(OrderStatus.Placed);
```

FluentAssertions 也支持。

### Q120：性能测试用什么工具？🔧

- **BenchmarkDotNet**（C# 代码级）
- **k6**（HTTP 级）
- **JMeter**（HTTP 级，老牌）
- **NBomber**（.NET 原生）

```javascript
// k6 示例
import http from 'k6/http';
export const options = { vus: 100, duration: '30s' };
export default () => http.get('https://api.example.com/orders');
```

### Q121：契约测试（Pact）怎么用？🔧

```csharp
public class OrderContractTests
{
    [Fact]
    public async Task GetOrder_RespectsContract()
    {
        // Pact.Provider.Verify(...) 验证提供方实现是否匹配契约
    }
}
```

详见 [TUTORIAL.md § 契约测试](./TUTORIAL.md#-契约测试)。

---

## 10. 微服务

### Q122：DDDJNet 怎么和 .NET Aspire 集成？🔧

```csharp
// AppHost 项目
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("appdb");

var redis = builder.AddRedis("redis");

var orderingApi = builder.AddProject<Projects.DDDJNet_Ordering_Api>("ordering")
    .WithReference(postgres)
    .WithReference(redis)
    .WithExternalHttpEndpoints();

builder.Build().Run();
```

详见 [MICROSERVICES.md § Aspire 编排](./MICROSERVICES.md#-aspire-编排)。

### Q123：服务发现怎么做？🔧

DDDJNet 默认通过 Aspire Service Discovery：

```csharp
// 消费方
builder.Services.AddHttpClient<IOrderServiceClient, OrderServiceClient>(client =>
{
    client.BaseAddress = new Uri("https+http://ordering-api");  // 服务名
});
```

详见 [MICROSERVICES.md § 服务发现](./MICROSERVICES.md#-服务发现)。

### Q124：API Gateway 选什么？❓

| 选项 | 优劣 |
|------|------|
| **YARP** | 🥇 C# 原生、性能好、Microsoft 维护 |
| **Ocelot** | .NET 老牌，但已停止活跃 |
| **Kong** | 跨语言、生态丰富 |
| **APISIX** | 国产生态好 |

DDDJNet 推荐 **YARP**。详见 [MICROSERVICES.md § API Gateway](./MICROSERVICES.md#-api-gateway)。

### Q125：消息中间件选型？❓

| 场景 | 推荐 |
|------|------|
| 国外/国际化 | RabbitMQ + MassTransit |
| 国内/阿里云 | RocketMQ + CAP |
| 轻量 + 事务收件箱 | RabbitMQ + Wolverine |
| 高吞吐 | Kafka |
| 不想用 MQ | 轮询 Outbox 表 |

详见 [MICROSERVICES.md § 消息总线](./MICROSERVICES.md#-消息总线)。

### Q126：CAP 怎么用？🔧

```csharp
// 发送
await _capBus.PublishAsync("order.placed", new { OrderId = id }, ct);

// 订阅
[CapSubscribe("order.placed")]
public async Task HandlePlaced(OrderPlacedEvent evt) { /* ... */ }
```

详见 [MICROSERVICES.md § CAP](./MICROSERVICES.md#-cap)。

### Q127：分布式事务（Saga）怎么实现？❓

DDDJNet 推荐 **编排式 Saga**（Orchestration）：

```csharp
public class OrderSaga : ISaga
{
    public async Task ExecuteAsync(SagaContext context)
    {
        // 1. 创建订单（本地事务）
        // 2. 预占库存（补偿：释放库存）
        // 3. 扣减优惠券（补偿：退还优惠券）
        // 4. 扣款（补偿：退款）
    }
}
```

详见 [MICROSERVICES.md § Saga](./MICROSERVICES.md#-saga-跨服务事务)。

### Q128：链路追踪（Distributed Tracing）怎么传？💡

```csharp
// OpenTelemetry 自动通过 HTTP Header `traceparent` 传递
// 跨服务调用时自动保持同一个 TraceId

// 手动跨进程传递（如 MQ）
var traceParent = Activity.Current?.Id;
await _bus.PublishAsync(new MyEvent { TraceParent = traceParent }, ct);

// 消费方恢复
Activity.Current.SetParentId(traceParent);
```

### Q129：服务网格（Service Mesh）怎么选？❓

| 选项 | 优劣 |
|------|------|
| **Istio** | 🥇 功能最全、性能一般、复杂 |
| **Linkerd** | 🥈 轻量、简单 |
| **Consul Connect** | 集成 Consul |
| **Dapr** | 应用层 Sidecar、跨语言 |

DDDJNet 与 Service Mesh 解耦，可搭配任意方案。

### Q130：配置中心怎么选？❓

- 🏢 **企业内**：Nacos / Apollo（国产，功能多）
- ☁️ **AWS**：AWS AppConfig / Parameter Store
- ☁️ **Azure**：Azure App Configuration
- 🐳 **K8s**：ConfigMap + Secret

DDDJNet 通过 `Microsoft.Extensions.Configuration` 抽象，**任意配置中心都能集成**。

### Q131：限流熔断怎么在 API Gateway 层做？🔧

```csharp
// YARP 配置
"ReverseProxy": {
  "Routes": {
    "route1": {
      "ClusterId": "ordering",
      "RateLimiterPolicy": "ordering-rate-limit"
    }
  }
}

// RateLimiterPolicy
.AddRateLimiter(options =>
{
    options.AddPolicy("ordering-rate-limit", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(/* ... */));
});
```

### Q132：分布式锁怎么实现？💡

```csharp
// Redis 分布式锁
public class RedisDistributedLock : IDistributedLock
{
    public async Task<IAsyncDisposable> AcquireAsync(string key, TimeSpan expiry, CancellationToken ct)
    {
        var token = Guid.NewGuid().ToString();
        var db = _redis.GetDatabase();

        while (!await db.StringSetAsync(key, token, expiry, When.NotExists))
        {
            await Task.Delay(100, ct);
        }
        return new LockReleaser(db, key, token);
    }
}
```

### Q133：灰度发布（Canary Release）怎么配？💡

```yaml
# K8s
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ordering-v2
spec:
  replicas: 1  # 1 个新版本 + 9 个旧版本
```

通过 Istio VirtualService 按比例切流：

```yaml
http:
- route:
  - destination: { host: ordering-v1, weight: 90 }
  - destination: { host: ordering-v2, weight: 10 }
```

### Q134：Dapr 怎么集成？🔧

```csharp
// Dapr SDK
builder.Services.AddDaprClient();

// 调用其他服务
await _daprClient.InvokeMethodAsync<Order, OrderDto>("ordering-service", $"orders/{id}");

// 发布事件
await _daprClient.PublishEventAsync("pubsub", "order-placed", evt);
```

---

## 11. 可观测性

### Q135：OpenTelemetry 怎么集成？🔧

```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing =>
    {
        tracing.AddAspNetCoreInstrumentation()
               .AddHttpClientInstrumentation()
               .AddEntityFrameworkCoreInstrumentation()
               .AddSource("DDDJNet.*")
               .AddOtlpExporter();  // 导出到 Jaeger / Tempo / OTel Collector
    })
    .WithMetrics(metrics =>
    {
        metrics.AddAspNetCoreInstrumentation()
               .AddHttpClientInstrumentation()
               .AddRuntimeInstrumentation()  // GC / ThreadPool
               .AddOtlpExporter();
    });
```

详见 [BEST-PRACTICES.md § 可观测性](./BEST-PRACTICES.md#-可观测性)。

### Q136：Serilog 怎么集成？🔧

```csharp
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "DDDJNet.Ordering")
        .WriteTo.Console(formatter: new CompactJsonFormatter())
        .WriteTo.OpenTelemetry();
});
```

### Q137：Prometheus 怎么暴露指标？🔧

```csharp
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics =>
        metrics.AddPrometheusExporter());

app.MapPrometheusScrapingEndpoint();  // /metrics
```

Grafana 配置 Prometheus 数据源后即可可视化。

### Q138：Grafana Dashboard 怎么配？💡

DDDJNet 提供官方 Dashboard 模板：

- `DDDJNet-Overview`：请求量、延迟、错误率
- `DDDJNet-Database`：连接池、慢查询、事务数
- `DDDJNet-Runtime`：GC、ThreadPool、内存

下载 [grafana-dashboards/](../grafana-dashboards/) 目录下的 JSON 导入。

### Q139：健康检查和就绪探针怎么配？🔧

```yaml
# K8s
livenessProbe:
  httpGet: { path: /health/live, port: 8080 }
  periodSeconds: 10
readinessProbe:
  httpGet: { path: /health/ready, port: 8080 }
  periodSeconds: 5
```

详见 Q21。

### Q140：日志聚合怎么配？💡

- **Loki + Promtail**（轻量）
- **ELK**（Elasticsearch + Logstash + Kibana）（重量）
- **EFK**（Elasticsearch + Fluentd + Kibana）

```csharp
.WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri("http://elasticsearch:9200"))
{
    AutoRegisterTemplate = true,
    IndexFormat = "dddjnet-{0:yyyy.MM}",
})
```

### Q141：APM 怎么选？💡

- 🥇 **Elastic APM**（开箱即用）
- 🥈 **Datadog**（商业、SaaS）
- 🥉 **New Relic**（商业）
- 🎖️ **SkyWalking**（国产开源）

DDDJNet 通过 OpenTelemetry 对接任意 APM。

### Q142：业务指标怎么埋点？🔧

```csharp
public class Metrics
{
    private static readonly Counter OrdersCreated = Meter.CreateCounter<long>("orders.created");
    private static readonly Histogram OrderValue = Meter.CreateHistogram<double>("orders.value", "USD");

    public void OrderCreated(decimal value)
    {
        OrdersCreated.Add(1);
        OrderValue.Record((double)value);
    }
}
```

详见 [BEST-PRACTICES.md § 业务指标](./BEST-PRACTICES.md#-业务指标)。

### Q143：性能剖析（Profiling）怎么用？🔧

- **dotnet-trace**：`dotnet trace collect -- dotnet run`
- **dotnet-dump**：`dotnet dump collect <pid>`
- **dotnet-counters**：`dotnet counters monitor --process-id <pid>`
- **PerfView**（Windows）

### Q144：内存分析怎么定位泄漏？🐛

```bash
# 1. 抓 dump
dotnet dump collect -p <pid>

# 2. 分析
dotnet dump analyze <dump-file>
> dumpheap -stat
> gcroot <address>
```

常见内存泄漏：

- ❌ 静态集合持有对象引用
- ❌ Event 没取消订阅
- ❌ HttpClient 工厂未释放
- ❌ 大对象未分批处理

### Q145：CPU 飙高怎么定位？🐛

```bash
# 1. 抓 trace
dotnet trace collect -p <pid> --duration 00:00:30

# 2. 用 PerfView / speedscope 分析热点方法
```

详见 [TROUBLESHOOTING.md § CPU 飙高](./TROUBLESHOOTING.md#-cpu-飙高)。

### Q146：自定义告警规则怎么配？🔧

```yaml
# Prometheus AlertManager
- alert: HighErrorRate
  expr: |
    sum(rate(http_requests_total{status=~"5.."}[5m])) by (service)
    / sum(rate(http_requests_total[5m])) by (service)
    > 0.05
  for: 5m
  labels: { severity: critical }
  annotations:
    summary: "{{ $labels.service }} 错误率超过 5%"
```

---

## 12. 部署

### Q147：怎么打包成 Docker 镜像？🔧

```dockerfile
# 多阶段构建
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "DDDJNet.Api.dll"]
```

```bash
docker build -t dddjnet/api:0.2.0 -f docker/api.Dockerfile .
```

详见 [MICROSERVICES.md § Dockerfile](./MICROSERVICES.md#-dockerfile)。

### Q148：多阶段构建怎么优化镜像大小？💡

```dockerfile
# 使用 Alpine 基础镜像
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine

# 使用 .NET 10 镜像标签（体积更小）
# 启用 ReadyToRun 加速启动
RUN dotnet publish -c Release -p:PublishReadyToRun=true

# 启用修剪
RUN dotnet publish -c Release -p:PublishTrimmed=true
```

体积对比：

| 镜像 | 大小 |
|------|------|
| 默认 aspnet | ~200MB |
| alpine | ~120MB |
| alpine + trimmed | ~80MB |
| alpine + aot | ~30MB |

### Q149：K8s Deployment 怎么写？🔧

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ordering-api
spec:
  replicas: 3
  selector:
    matchLabels: { app: ordering-api }
  template:
    metadata:
      labels: { app: ordering-api }
    spec:
      containers:
      - name: ordering-api
        image: dddjnet/ordering-api:0.2.0
        ports: [{ containerPort: 8080 }]
        env:
        - name: ASPNETCORE_ENVIRONMENT
          value: "Production"
        - name: ConnectionStrings__Default
          valueFrom:
            secretKeyRef: { name: app-secrets, key: connection-string }
        resources:
          requests: { memory: "256Mi", cpu: "250m" }
          limits: { memory: "512Mi", cpu: "500m" }
        livenessProbe:
          httpGet: { path: /health/live, port: 8080 }
        readinessProbe:
          httpGet: { path: /health/ready, port: 8080 }
```

详见 [MICROSERVICES.md § K8s](./MICROSERVICES.md#-kubernetes)。

### Q150：Helm Chart 怎么写？🔧

```yaml
# charts/ordering-api/values.yaml
replicaCount: 3
image:
  repository: dddjnet/ordering-api
  tag: "0.2.0"
resources:
  requests: { memory: 256Mi, cpu: 250m }
  limits: { memory: 512Mi, cpu: 500m }
ingress:
  enabled: true
  host: ordering.example.com
```

详见 [MICROSERVICES.md § Helm](./MICROSERVICES.md#-helm)。

### Q151：CI/CD 怎么配（GitHub Actions）？🔧

```yaml
name: Build & Deploy

on:
  push:
    branches: [main]
    tags: ['v*']

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with: { dotnet-version: '10.0.x' }
      - run: dotnet test

  build:
    needs: test
    runs-on: ubuntu-latest
    if: startsWith(github.ref, 'refs/tags/v')
    steps:
      - uses: actions/checkout@v4
      - run: docker build -t dddjnet/api:${{ github.ref_name }} .
      - run: docker push dddjnet/api:${{ github.ref_name }}
```

### Q152：蓝绿发布怎么做？💡

```yaml
# K8s Service 切换 selector
apiVersion: v1
kind: Service
metadata:
  name: ordering-api
spec:
  selector:
    app: ordering-api
    version: blue  # 改为 green 即可切换
```

详见 [MICROSERVICES.md § 蓝绿发布](./MICROSERVICES.md#-蓝绿发布)。

### Q153：滚动发布怎么配？🔧

```yaml
spec:
  strategy:
    type: RollingUpdate
    rollingUpdate:
      maxSurge: 1
      maxUnavailable: 0
```

### Q154：HPA（自动伸缩）怎么配？🔧

```yaml
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata:
  name: ordering-api
spec:
  scaleTargetRef:
    apiVersion: apps/v1
    kind: Deployment
    name: ordering-api
  minReplicas: 3
  maxReplicas: 10
  metrics:
  - type: Resource
    resource:
      name: cpu
      target: { type: Utilization, averageUtilization: 70 }
```

### Q155：镜像安全怎么扫描？🔧

```bash
# Trivy
trivy image dddjnet/api:0.2.0

# Grype
grype dddjnet/api:0.2.0
```

集成到 CI：

```yaml
- name: Run Trivy vulnerability scanner
  uses: aquasecurity/trivy-action@master
  with:
    image-ref: dddjnet/api:${{ github.ref_name }}
    severity: 'CRITICAL,HIGH'
    exit-code: '1'
```

### Q156：配置和 Secret 怎么管理？🔧

```bash
# ConfigMap
kubectl create configmap app-config --from-file=appsettings.Production.json

# Secret
kubectl create secret generic app-secrets \
  --from-literal=connection-string='Host=...' \
  --from-literal=jwt-key='...'
```

详见 [BEST-PRACTICES.md § 配置管理](./BEST-PRACTICES.md#-配置管理)。

### Q157：数据库备份恢复怎么做？🔧

```bash
# PostgreSQL
pg_dump -h localhost -U postgres dddjnet > backup.sql
psql -h localhost -U postgres dddjnet < backup.sql

# 自动化
# 1. CronJob 每天备份
# 2. 上传到 S3 / OSS
# 3. 保留 30 天
```

详见 [BEST-PRACTICES.md § 备份恢复](./BEST-PRACTICES.md#-备份恢复)。

---

## 13. 故障排查

### Q158：启动失败 "Unable to bind to ..." 怎么办？🐛

```bash
# 端口被占用
lsof -i :5001
kill -9 <pid>

# 或改端口
ASPNETCORE_URLS=http://localhost:5002 dotnet run
```

### Q159：数据库连接失败怎么办？🐛

排查清单：

1. ✅ 数据库服务是否启动？
2. ✅ 连接串是否正确？
3. ✅ 防火墙是否放行？
4. ✅ 数据库用户权限？
5. ✅ SSL 配置？

```bash
# 测试连接
psql -h localhost -U postgres -d dddjnet
```

### Q160：内存泄漏怎么定位？🐛

见 Q144。常用命令：

```bash
# 实时监控
dotnet counters monitor --process-id <pid> --counters System.Runtime

# 抓 dump
dotnet dump collect -p <pid>
```

### Q161：慢 SQL 怎么定位？🐛

```sql
-- PostgreSQL
SELECT * FROM pg_stat_statements ORDER BY total_exec_time DESC LIMIT 10;

-- 启用慢查询日志
ALTER SYSTEM SET log_min_duration_statement = 200;  -- 200ms
```

详见 Q102。

### Q162：死锁怎么排查？🐛

```sql
-- PostgreSQL
SELECT * FROM pg_locks WHERE NOT granted;

-- SQL Server
EXEC sp_lock;
```

应用层：避免长事务，按固定顺序加锁。

### Q163：HTTP 502 / 504 错误？🐛

- **502 Bad Gateway**：网关从上游收到了无效响应 → 下游服务挂了
- **504 Gateway Timeout**：网关等待上游超时 → 下游慢

排查：

1. 下游服务健康检查 `/health`
2. 网关超时配置（默认 30s）
3. 下游服务日志
4. 网络连通性 `curl <service>`

### Q164：缓存击穿怎么解决？🐛

**问题**：热点 key 过期瞬间，大量请求打到 DB。

**方案**：分布式锁

```csharp
public async Task<Order?> GetAsync(OrderId id, CancellationToken ct)
{
    var key = $"order:{id}";
    var cached = await _cache.GetAsync<Order>(key, ct);
    if (cached is not null) return cached;

    // 单飞：只让一个请求去查 DB
    await using var lockHandle = await _lock.AcquireAsync($"lock:{key}", TimeSpan.FromSeconds(5), ct);
    if (lockHandle is null) return null;

    // 双重检查
    cached = await _cache.GetAsync<Order>(key, ct);
    if (cached is not null) return cached;

    var order = await _repo.GetByIdAsync(id, ct);
    if (order is not null)
        await _cache.SetAsync(key, order, TimeSpan.FromMinutes(5), ct);
    return order;
}
```

### Q165：缓存雪崩怎么解决？🐛

**问题**：大量 key 同时过期，DB 被打爆。

**方案**：过期时间加随机抖动

```csharp
var baseTtl = TimeSpan.FromMinutes(5);
var jitter = TimeSpan.FromSeconds(Random.Shared.Next(0, 60));
await _cache.SetAsync(key, value, baseTtl + jitter, ct);
```

### Q166：缓存穿透怎么解决？🐛

**问题**：查询不存在的数据，每次都打 DB。

**方案**：布隆过滤器 / 空值缓存

```csharp
var cached = await _cache.GetAsync<Order>(key, ct);
if (cached is null && !await _bloomFilter.MayExistAsync(key, ct))
    return null;  // 一定不存在

if (cached is not null) return cached;

var order = await _repo.GetByIdAsync(id, ct);
await _cache.SetAsync(key, order, TimeSpan.FromMinutes(5), ct);  // 即便 null 也缓存
return order;
```

### Q167：消息重复消费怎么办？🐛

**方案**：消费端幂等

```csharp
public class OrderPlacedHandler : INotificationHandler<OrderPlacedEvent>
{
    public async Task Handle(OrderPlacedEvent evt, CancellationToken ct)
    {
        // 1. 唯一键去重
        var processed = await _db.ProcessedEvents
            .AnyAsync(p => p.EventId == evt.EventId, ct);
        if (processed) return;

        // 2. 业务处理
        // ...

        // 3. 记录已处理
        _db.ProcessedEvents.Add(new ProcessedEvent(evt.EventId, DateTime.UtcNow));
        await _db.SaveChangesAsync(ct);
    }
}
```

### Q168：消息堆积怎么办？🐛

排查：

1. 消费者能力：扩容消费者实例
2. 单条消息耗时：优化处理逻辑
3. 数据库瓶颈：加索引、分库分表
4. 死信：检查 DLQ

### Q169：容器反复重启怎么办？🐛

```bash
# 查看事件
kubectl describe pod <pod-name>

# 查看日志
kubectl logs <pod-name> --previous

# 常见原因
- 启动失败（看启动日志）
- 健康检查失败（看 /health/live）
- OOMKilled（内存超限）
- ImagePullBackOff（镜像拉取失败）
```

### Q170：时区问题怎么解决？🐛

**永远用 UTC**：

```csharp
// ❌ 错误
DateTime.Now  // 服务器时区

// ✅ 正确
DateTime.UtcNow  // 始终 UTC

// 显示时再转本地时区
var local = utcTime.ToLocalTime();
```

DB 字段类型用 `timestamp with time zone`（PG）或 `datetimeoffset`（SQL Server）。

### Q171：编码问题（中文乱码）怎么解决？🐛

```csharp
// 1. 显式指定 UTF-8
services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

// 2. 响应头
response.ContentType = "application/json; charset=utf-8";

// 3. 数据库
// PG 默认 UTF-8；MySQL 显式 charset=utf8mb4
```

详见 [TROUBLESHOOTING.md § 编码问题](./TROUBLESHOOTING.md#-编码问题)。

### Q172：健康检查一直失败？🐛

```csharp
// 1. 检查健康检查注册顺序
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();  // 检查 DB

// 2. 检查 SQL 是否能跑
// 3. 检查网络连通
// 4. 检查认证（有些 K8s 探针不带 token）
```

详见 [TROUBLESHOOTING.md § 健康检查失败](./TROUBLESHOOTING.md#-健康检查失败)。

---

## 14. 贡献

### Q173：怎么提 PR？🔧

1. Fork 仓库到自己的 GitHub
2. Clone 到本地
3. 创建分支：`git checkout -b feature/your-feature`
4. 提交：`git commit -m "feat(domain): xxx"`
5. 推送：`git push origin feature/your-feature`
6. 在 GitHub 上提 PR，按模板填写

详见 [CONTRIBUTING.md](../CONTRIBUTING.md)。

### Q174：分支规范是什么？💡

- `main` - 主分支，永远可发布
- `develop` - 开发分支
- `feature/*` - 新功能
- `fix/*` - Bug 修复
- `docs/*` - 文档
- `refactor/*` - 重构
- `release/*` - 发布准备

### Q175：Commit 消息规范？💡

DDDJNet 采用 [Conventional Commits](https://www.conventionalcommits.org/)：

```bash
feat(domain): 新增 OrderPlacedEvent
fix(application): 修复 CreateOrder 空指针
docs(readme): 更新安装步骤
refactor(infrastructure): 抽取 IDbContext 抽象
test(domain): 补充 Order 单元测试
chore(deps): 升级 Serilog 到 4.0
```

### Q176：Issue 模板有哪些？❓

- 🐛 **Bug Report**：bug 报告
- 💡 **Feature Request**：新功能建议
- ❓ **Question**：问题咨询
- 📖 **Documentation**：文档改进
- ⚡ **Performance**：性能问题

详见 [`.github/ISSUE_TEMPLATE/`](../.github/ISSUE_TEMPLATE/)。

### Q177：Bug Report 要包含什么？🔧

```markdown
## 现象
简述 bug

## 复现步骤
1. xxx
2. xxx
3. xxx

## 期望
应该发生什么

## 实际
实际发生什么

## 环境
- DDDJNet 版本：0.2.0
- .NET 版本：10.0-preview
- 操作系统：Ubuntu 22.04
- 数据库：PostgreSQL 16

## 截图/日志
```

### Q178：Feature Request 要包含什么？🔧

```markdown
## 需求
简述需求

## 动机
为什么要做（解决什么问题）

## 方案
你的建议实现

## 替代方案
其他可选方案

## 优先级
P0 / P1 / P2
```

### Q179：Code Review 关注什么？❓

- ✅ **架构合规**：是否遵守分层纪律
- ✅ **测试覆盖**：是否写了单测
- ✅ **文档更新**：是否更新文档
- ✅ **命名规范**：是否清晰
- ✅ **性能影响**：是否引入性能问题
- ✅ **安全风险**：是否引入安全漏洞

### Q180：编码规范？💡

DDDJNet 使用 [dotnet format](https://learn.microsoft.com/dotnet/core/tools/dotnet-format) + `.editorconfig`：

```bash
dotnet format
```

关键规则：

- 缩进：4 空格
- 命名：PascalCase（类/方法）、camelCase（局部变量）、_camelCase（私有字段）
- 单文件单类
- 公共 API 必须有 XML 注释

### Q181：测试要求？❓

- 领域层：100% 覆盖
- 新增功能：必须包含单元测试
- Bug 修复：必须包含回归测试
- 集成测试：覆盖关键路径

详见 Q113。

### Q182：文档贡献？💡

- 文档在 `docs/` 目录
- 用 Markdown
- 中英双语优先
- 代码示例必须可运行
- 链接到其他相关文档

### Q183：翻译怎么参与？💡

1. Fork 仓库
2. 翻译 `docs/en/` 到 `docs/zh/`（或反之）
3. 提 PR

详见 [CONTRIBUTING.md § 翻译](../CONTRIBUTING.md#-翻译)。

### Q184：行为准则？❓

DDDJNet 采用 [Contributor Covenant](https://www.contributor-covenant.org/)：

- 尊重他人
- 接受建设性批评
- 聚焦于对社区最有利的事
- 展现同理心

详见 [CODE_OF_CONDUCT.md](../CODE_OF_CONDUCT.md)。

### Q185：安全漏洞怎么报告？🔧

**不要**在 GitHub Issue 公开！发邮件到 security@dddjnet.com。

我们承诺 48 小时内响应，90 天内修复。详见 [SECURITY.md](../SECURITY.md)。

### Q186：RFC 流程是什么？❓

重大变更（breaking change）需要走 RFC 流程：

1. 写 `rfcs/0001-feature-name.md`
2. 在 Discussions 发起讨论
3. 2 周评论期
4. Maintainers 决议
5. 实施 + 文档

详见 [rfcs/README.md](../rfcs/README.md)。

### Q187：发布周期？💡

- **Minor 版本**（0.2.x）：每月
- **Major 版本**（1.0）：每 6 个月
- **Patch 版本**（0.2.1）：随时
- **LTS 版本**：每年 1 个（如 v1.0 LTS 支持到 2028）

详见 [ROADMAP.md](./ROADMAP.md)。

### Q188：怎么成为 Maintainer？❓

贡献 ≥ 20 个被合并的 PR + 至少 1 个 RFC 主导 + 现有 Maintainer 推荐。

详见 [GOVERNANCE.md](../GOVERNANCE.md)。

---

## 15. 社区

### Q189：有哪些交流渠道？❓

- 💬 **GitHub Discussions**（首选）：提问、讨论、分享
- 🐛 **GitHub Issues**：Bug 报告、功能请求
- 💼 **Discord**：实时聊天
- 📧 **邮件列表**：dev@dddjnet.com
- 🐦 **X (Twitter)**：@dddjnet
- 📺 **B 站**：DDDJNet 官方
- 💬 **微信群** / **QQ 群**：扫描 README 二维码

### Q190：怎么提一个好问题？💡

1. ✅ **先搜索**：Discussions / Issues 搜过没有
2. ✅ **明确问题**：我想要 XXX，实际是 YYY，期望是 ZZZ
3. ✅ **提供上下文**：环境、版本、复现步骤
4. ✅ **最小复现**：贴代码、贴错误、贴日志
5. ✅ **表达感谢**：开源贡献者都是用爱发电

### Q191：教程贡献怎么做？💡

1. 写一篇教程 `docs/tutorials/my-topic.md`
2. 包含：问题背景、解决思路、代码示例、踩坑记录
3. 提 PR 到 `docs/tutorials/`

### Q192：案例分享怎么发？💡

- 在 Discussions 发 "Show and Tell"
- 模板：公司名/项目名/规模/技术栈/用了 DDDJNet 哪些模块/效果如何

### Q193：线下活动有哪些？❓

- 🎤 DDDJNet Conf（年度）
- 🏃 DDDJNet Meetup（季度，城市轮换）
- 🏫 DDDJNet Workshop（不定期）
- 🎓 培训合作：hello@dddjnet.com

### Q194：有没有认证？❓

DDDJNet v1.0 后会推出：

- **DDDJNet Developer**（初级）
- **DDDJNet Architect**（高级）

详见 [CERTIFICATION.md](../CERTIFICATION.md)（规划中）。

### Q195：周报月报在哪？💡

- **周报**：[news/weekly/](../news/weekly/)
- **月报**：[news/monthly/](../news/monthly/)
- **Roadmap**：[ROADMAP.md](./ROADMAP.md)

### Q196：怎么订阅更新？💡

- ⭐ Star 仓库
- 👁️ Watch 仓库（Releases only）
- 📧 邮件列表订阅
- 🐦 关注 Twitter

### Q197：商业支持怎么收费？❓

- 🆓 **社区版**：MIT 永久免费
- 💼 **商业支持**：按需议价
- 🎓 **企业内训**：按天议价
- 🛠️ **二次定制**：按项目议价

联系 hello@dddjnet.com。

### Q198：招聘渠道？❓

- 团队内部招聘 → [careers/](../careers/)
- 社区招聘 → Discussions `jobs` 分类

### Q199：用户调研怎么参与？💡

每季度一次用户调研：

- Discord 公告
- 邮件列表邀请
- 调研报告公开

详见 [SURVEYS.md](../SURVEYS.md)。

### Q200：合作伙伴有哪些？❓

- **云厂商**：阿里云、腾讯云、华为云
- **数据库**：PostgreSQL 中文社区、KingbaseES
- **培训**：极客时间、慕课网
- **咨询**：DDD 落地咨询机构

详见 [PARTNERS.md](../PARTNERS.md)。

---

## 16. 未来规划

### Q201：v1.0 计划包含什么？❓

| 模块 | 状态 | 计划 |
|------|------|------|
| 多租户 | ✅ 规划 | v1.0 |
| 工作流引擎 | ✅ 规划 | v1.0 |
| 规则引擎 | ✅ 规划 | v1.0 |
| Blazor 集成 | ✅ 规划 | v1.0 |
| 国际化 | ✅ 规划 | v1.0 |
| 信创适配 | ✅ 规划 | v1.0 |

详见 [ROADMAP.md § v1.0](./ROADMAP.md#-v10)。

### Q202：v1.1 计划？❓

- 🔐 OAuth2 / OIDC 完善
- 🔍 全文检索集成（Elasticsearch / Meilisearch）
- 📊 报表引擎
- 🎨 低代码 Admin
- 📦 国产数据库支持（达梦、人大金仓）

详见 [ROADMAP.md § v1.1](./ROADMAP.md#-v11)。

### Q203：v2.0 计划？❓

- 🤖 **AI 辅助开发**：Copilot 集成、领域模型自动生成
- 📱 **MAUI 客户端**：跨平台移动端
- 🧠 **AI 业务编排**：自然语言用例 → Handler
- 🔮 **预测分析**：基于历史数据的业务预测
- 🌍 **多语言运行时**：支持更多语种

详见 [ROADMAP.md § v2.0](./ROADMAP.md#-v20)。

### Q204：Blazor 集成计划？❓

```csharp
// v1.0 将内置
@page "/orders"
@inject ISender Sender

<h3>订单列表</h3>

@code {
    private List<OrderDto>? orders;
    protected override async Task OnInitializedAsync()
    {
        var query = new GetOrdersQuery(1, 20);
        var result = await Sender.Send(query);
        orders = result.Value?.Items;
    }
}
```

详见 [ROADMAP.md § Blazor](./ROADMAP.md#-blazor)。

### Q205：MAUI 支持？❓

v2.0 计划：

```csharp
// 共享应用层代码
// 平台特定 UI（MAUI）
```

DDDJNet 核心代码可以全平台复用（Web / Mobile / Desktop）。

### Q206：AI 集成计划？💡

- **Copilot**：代码补全、单元测试自动生成
- **领域建模助手**：从需求文档生成 Aggregate 骨架
- **代码审查助手**：自动 Code Review
- **故障诊断助手**：日志 + Trace 智能分析

详见 [ROADMAP.md § AI](./ROADMAP.md#-ai)。

### Q207：规则引擎计划？❓

```csharp
// v1.0 将内置简易规则引擎
public class DiscountRule
{
    public bool Matches(Order order) => order.Total > 1000;
    public decimal Calculate(Order order) => order.Total * 0.1m;
}
```

复杂规则可外接 Drools / Easy Rules。

### Q208：Workflow 引擎计划？❓

- 状态机（State Machine）
- BPMN 2.0
- 可视化设计器
- 与领域事件集成

详见 [ROADMAP.md § Workflow](./ROADMAP.md#-workflow)。

### Q209：低代码 Admin 计划？❓

- 表单设计器
- 列表设计器
- 工作流设计器
- 报表设计器

v1.0 提供 MVP，v1.1 完善。

### Q210：国际化（i18n）怎么规划？❓

- 框架内置多语言资源
- 错误信息支持多语言
- 时间/数字/货币本地化
- 翻译协作平台

### Q211：国产化（信创）支持？❓

| 适配项 | 状态 |
|--------|------|
| 国产 CPU（鲲鹏、海光、飞腾） | ✅ 计划 |
| 国产 OS（麒麟、统信） | ✅ 计划 |
| 国产数据库（达梦、人大金仓、OceanBase） | ✅ 计划 |
| 国产中间件（TongWeb、Apusic） | 🔄 评估中 |

详见 [ROADMAP.md § 信创](./ROADMAP.md#-信创)。

### Q212：性能路线？💡

- 当前 v0.2：~80K RPS（空接口）
- v1.0 目标：~100K RPS
- v2.0 目标：AOT + Native 编译，~150K RPS

### Q213：安全路线？💡

- v1.0：默认安全（认证、授权、审计）
- v1.1：威胁建模
- v2.0：零信任架构

### Q214：生态路线？❓

- 官方模板市场
- 第三方模块市场
- 培训认证体系
- 企业版插件（可选）

### Q215：社区路线？💡

- 全球 100+ Meetup 组织
- 100+ 贡献者
- 1000+ Star
- 10+ 企业生产案例

### Q216：长期愿景？❓

> **让 DDD 在 .NET 生态成为"无人不知、无人不用"的工程实践。**

### Q217：怎么参与规划？💡

- 提 RFC
- 参与用户调研
- 加入 Working Group
- 邮件列表 dev@dddjnet.com

### Q218：版本号规则？💡

DDDJNet 采用 [Semantic Versioning](https://semver.org/)：

- **MAJOR**：不兼容的 API 变更
- **MINOR**：向下兼容的功能新增
- **PATCH**：向下兼容的 Bug 修复

### Q219：LTS 策略？❓

- 每年 1 个 LTS 版本
- LTS 支持 3 年
- 首个 LTS：v1.0（2027 年发布，支持到 2030 年）

### Q220：下一个里程碑是什么？❓

**v0.3.0（2026 Q4）**：

- ✅ .NET Aspire 13 稳定
- ✅ OpenTelemetry 完整集成
- ✅ 50+ 单元测试
- ✅ 10+ 文档章节
- 🔄 多租户原型
- 🔄 Saga 示例

详见 [ROADMAP.md](./ROADMAP.md)。

---

## 17. 新版特性 FAQ（v0.3+）

> 这一节聚焦 v0.3 之后新增的能力：**HybridCache**、**多租户**、**Outbox 增强**。

### Q221：何时选 MediatR vs Wolverine？❓

**MediatR** 和 **Wolverine** 都是 .NET 圈最常见的 CQRS 中介，但定位完全不同：

| 维度 | MediatR 12 | Wolverine |
|------|------------|-----------|
| **许可证** | MIT（v12）→ v13+ RPL 1.5（商业风险） | **永久 MIT** |
| **风格** | 显式 `IRequestHandler<,>` | **约定式** Handler（无接口） |
| **性能** | ~2μs/请求 | **~30ns/请求**（70x 更快） |
| **AOT 友好** | ⚠️ 反射 | ✅ **源生成** |
| **Outbox / Saga** | ❌ 不内置 | ✅ **内置 EF Outbox** |
| **学习曲线** | 🟢 平缓 | 🟡 中等 |
| **DDDJNet 默认** | ✅（v0.3） | 🔧 可选后端（v0.5 计划） |

**选 MediatR**：
- 团队已经习惯
- 简单 CRUD 业务
- 已有 100+ Handler，不想重写

**选 Wolverine**：
- 关注性能 / AOT
- 需要 Outbox + Saga 一站式
- 新项目、从零开始

> **DDDJNet 的建议**：**保留 MediatR 作为兼容层**，提供 Wolverine 适配器作为可选后端。详见 [CQRS vs Wolverine 选型](./BEST-PRACTICES.md#附录-a-决策速查卡)。

---

### Q222：HybridCache 怎么防止雪崩？❓

HybridCache（.NET 9+ 内置）通过**三道防线**防雪崩：

1. **进程内互斥**：`SemaphoreSlim` 保证同一进程只有一个请求回源
2. **跨进程协调**：通过 Redis `SET NX EX` 分布式锁
3. **早期刷新（Eager Refresh）**：在过期前 20% 时间就异步刷新，避免瞬时集中失效

```csharp
// 一行开启 HybridCache 防雪崩
await cache.GetOrCreateAsync(
    "key",
    async ct => await LoadFromDb(ct),  // 只会有一个进程真正执行这里
    new() { Expiration = TimeSpan.FromMinutes(5) });
```

实战效果：

- **雪崩前**：1000 并发请求同时打 DB → DB 崩溃
- **HybridCache 后**：1 个请求打 DB，其他 999 个等 → DB 平稳

> 详细分析见 [CACHING.md § 4](./CACHING.md#4-cache-stampede雪崩击穿防护原理)。

---

### Q223：多租户三种模式怎么选？❓

| 场景 | 推荐 | 原因 |
|------|------|------|
| 中小 SaaS（≤ 1000 租户） | **共享库 + TenantId 列** ⭐ | 成本最低、迁移简单 |
| 中大型 SaaS（1000-10000 租户） | **Schema-per-Tenant** | 兼顾隔离 + 成本 |
| 金融 / 医疗 / 政企（强合规） | **Database-per-Tenant** | 物理隔离、独立备份 |

**DDDJNet 默认采用第一种**（共享库 + TenantId），代码：

```csharp
public interface IMultiTenant { string TenantId { get; set; } }

public class Order : AggregateRoot<OrderId>, IMultiTenant
{
    public string TenantId { get; set; } = default!;
}

// EF Core 全局过滤器
entity.AddQueryFilter<IMultiTenant>(e => e.TenantId == _tenantContext.CurrentTenantId);
```

> 详见 [MULTI-TENANCY.md](./MULTI-TENANCY.md)。

---

### Q224：Outbox 怎么保证 Exactly-Once？❓

**严格说：分布式系统没有 Exactly-Once，只有 At-Least-Once + Idempotent。**

Outbox 保证的是 **At-Least-Once**，靠 **Inbox Pattern** 补齐幂等：

```
┌────────────┐                            ┌────────────┐
│  业务事务  │ INSERT order                │  Consumer  │
│            │ INSERT outbox_message      │            │
│ COMMIT     │                            │ INSERT     │
└────────────┘                            │ inbox_msg  │
        │                                  │ (PK 冲突?) │
        │                                  │   跳过     │
        ▼                                  │ 业务处理   │
   OutboxProcessor                         └────────────┘
   SELECT FOR UPDATE
   SKIP LOCKED
   发 MQ
```

**两段保障**：
1. **Outbox**：业务 ⇔ 消息 同事务（不会丢）
2. **Inbox**：消费端幂等（不会重）

```csharp
// Consumer
var inbox = new InboxMessage { MessageId = msg.EventId, ... };
db.InboxMessages.Add(inbox);
try { await db.SaveChangesAsync(); }  // 第二次投递 → 主键冲突 → 跳过
catch (DbUpdateException) { return; }
```

> 详见 [OUTBOX.md § 5](./OUTBOX.md#5-inbox-pattern消费端幂等)。

---

### Q225：死信队列怎么运维？❓

死信不是"丢到一边"，而是要**定期审计 + 主动修复**。

**1) 监控告警**

```promql
# 死信数 > 0 → 立即告警
sum(outbox_deadletter_count) > 0
```

**2) 每周审计 SQL**

```sql
SELECT 
    event_type,
    COUNT(*) AS cnt,
    MAX(dead_lettered_on) AS latest,
    array_agg(DISTINCT error) AS errors
FROM outbox_dead_letters
WHERE dead_lettered_on > now() - interval '7 days'
GROUP BY event_type
ORDER BY cnt DESC;
```

**3) 修复流程（DDDJNet 已内置 API）**

```bash
# 查看死信
GET /admin/dead-letters

# 重放到 outbox（修复 payload 后）
POST /admin/dead-letters/{id}/replay
{
  "payload": "{...新内容...}",
  "priority": 9
}

# 永久丢弃
DELETE /admin/dead-letters/{id}
```

> 详见 [OUTBOX.md § 6](./OUTBOX.md#6-死信队列outbox-dlq)。

---

### Q226：AOT 兼容性如何？❓

DDDJNet 在 AOT 兼容上做了大量工作：

| 模块 | AOT 状态 | 说明 |
|------|----------|------|
| 强类型 ID | ✅ 兼容 | `IStronglyTypedId<TSelf>` 无反射 |
| AggregateRoot / ValueObject | ✅ 兼容 | 无动态代理 |
| Specification | ⚠️ 部分 | `And/Or/Not` 用 `Expression.Invoke` 包装，**EF Core 8+ 已支持 AOT** |
| HybridCache | ✅ 兼容 | .NET 9+ 内置 AOT |
| Outbox | ✅ 兼容 | 后台进程，无需 AOT 特殊处理 |
| Json 序列化 | ✅ 兼容 | 用 `JsonSerializerContext` 源生成 |
| OTel | ⚠️ 部分 | 1.9+ 已支持 AOT |

**实战 AOT 编译**：

```bash
# 1) 标记项目为可修剪
dotnet publish -c Release -r linux-x64 \
  /p:PublishAot=true \
  /p:TrimMode=full
```

**启动时间**：从 800ms → **80ms**（10x 提升）。

---

### Q227：如何做性能基线？💡

推荐 3 步走：

**Step 1: BenchmarkDotNet 单元基准**

```csharp
[MemoryDiagnoser]
public class OrderBench
{
    [Benchmark(Baseline = true)]
    public Order Direct() => Order.Place(customerId, items);

    [Benchmark]
    public Order ViaMediatR() => mediator.Send(new PlaceOrderCommand(...));
}
```

**Step 2: NBomber 负载测试**

```csharp
var scenario = Scenario.Create("place_order", async ctx =>
{
    var resp = await httpClient.PostAsJsonAsync("/api/v1/orders", payload);
    return Response.Ok(statusCode: (int)resp.StatusCode);
});

NBomberRunner.RegisterScenario(scenario)
    .WithLoadConfig(LoadConfig.NewConstant(1000, TimeSpan.FromMinutes(1)))
    .Run();
```

**Step 3: 在 CI 中跟踪回归**

```yaml
- name: Benchmark
  run: dotnet run -c Release --project benchmarks/

- name: 性能回归检查
  if: steps.bench.outputs.regression > 5%
  run: |
    echo "::error::性能下降超过 5%"
    exit 1
```

> 详见 [PERFORMANCE.md](./PERFORMANCE.md)。

---

### Q228：怎么从 MediatR 迁移到 Wolverine？🔧

工具辅助 + 渐进式迁移：

```bash
# 安装 codemod 工具
dotnet tool install -g WolverineCodeGen
```

```csharp
// ❌ 之前 (MediatR)
public record GetOrderQuery(Guid Id) : IRequest<OrderDto>;
public class GetOrderHandler : IRequestHandler<GetOrderQuery, OrderDto> { ... }

// ✅ 之后 (Wolverine)
public record GetOrderQuery(Guid Id);
public class GetOrderHandler
{
    public OrderDto Handle(GetOrderQuery query) => ...;
    // 无需实现 IRequestHandler
}
```

迁移策略：

1. **共存期**：保留 MediatR + 引入 Wolverine
2. **新功能用 Wolverine** 写
3. **存量 Handler 逐个转换**（一个 sprint 30 个）
4. **完成后移除 MediatR 包**

---

### Q229：DDDJNet 和 ABP 选哪个？❓

| 维度 | **DDDJNet** | ABP Framework |
|------|-------------|---------------|
| **许可证** | **永久 MIT** ✅ | 商业版付费 ⚠️ |
| **.NET 版本** | .NET 10 一等公民 | 9.x 主流 |
| **学习曲线** | 🟢 平缓 | 🟡 中等 |
| **DDD 纯度** | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐ |
| **多租户** | 🔧 完善中（v0.4） | ✅ 商业级 |
| **模块化市场** | 🔧 计划中 | ✅ 丰富 |
| **文档完整度** | 🔧 1.5 万字 | ✅ 详尽 |
| **社区规模** | 🌱 早期 | 🌳 成熟 |

**选 DDDJNet**：
- 想学 DDD，不想被商业授权绑架
- 跟最新 .NET
- 团队 ≤ 10 人

**选 ABP**：
- 企业级 SaaS，需要开箱即用的多租户 / 权限
- 需要商业支持
- 团队 > 20 人

> 详见 [COMPARISON.md](./COMPARISON.md)。

---

### Q230：DDDJNet 适合 AI Agent 吗？❓

适合。DDDJNet 内置了 **MCP（Model Context Protocol）** 支持：

```bash
# 启动 MCP Server（让 Cursor / Claude 直接操作领域）
dotnet run --project src/DDDJNet.McpServer
```

应用场景：

- **AI 自动生成领域代码**：描述业务 → 生成 AggregateRoot
- **AI 排查问题**：传 trace ID → AI 找到瓶颈
- **AI 改文档**：README → 三个版本的介绍

> 详见 [MCP.md](./MCP.md)。

---

## 🔍 还有问题？

- 📚 [完整文档目录](./ARCHITECTURE.md)
- 💬 [GitHub Discussions](https://github.com/DDDJNet/DDDJNet/discussions) — 提问
- 🐛 [GitHub Issues](https://github.com/DDDJNet/DDDJNet/issues) — 提 bug
- 📧 Email：hello@dddjnet.com
- 🐦 X (Twitter)：@dddjnet
- 💼 Discord：[加入服务器](https://discord.gg/dddjnet)

---

<div align="center">

**没有蠢问题，只有没问出来的问题。** ❓

Made with ☕ and 💜 by DDDJNet Contributors

</div>
