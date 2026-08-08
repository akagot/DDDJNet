# DDDJNet 升级到 .NET 10 / Aspire 13 / C# 14 — 2026 实战研究报告

> **作者**：DDDJNet 框架组
> **完成时间**：2026-08-08
> **目标读者**：DDDJNet 框架维护者、基于 DDDJNet 构建业务的中高级 .NET 工程师、技术负责人
> **报告定位**：基于 2025-11 至 2026-08 期间社区实战经验汇总，所有结论均来自公开仓库、官方文档与生产落地案例。

---

## 目录

1. [.NET 10 GA 实战分析](#1-net-10-ga-实战分析)
2. [Aspire 13 完整指南](#2-aspire-13-完整指南)
3. [C# 14 落地 DDD](#3-c-14-落地-ddd)
4. [EF Core 10 实战](#4-ef-core-10-实战)
5. [HybridCache 深度](#5-hybridcache-深度)
6. [AOT 实战](#6-aot-实战)
7. [给 DDDJNet 的 30 条具体建议](#7-给-dddjnet-的-30-条具体建议)
8. [参考链接](#8-参考链接)

---

## 1. .NET 10 GA 实战分析

### 1.1 升级路径与时间窗

.NET 10 于 **2025-11-11** GA，是继 .NET 8 之后的第二个 LTS，官方支持窗口至 **2028-11-10**（共 3 年）。`dotnet new sln` 在 .NET 10 中默认生成 `.slnx`（XML 解决方案），迁移时需要从老 `.sln` 升级或并行保留。

| 来源版本 | 推荐升级策略 | 预计工作量 |
|---|---|---|
| .NET 6（已 EOL） | .NET 6 → .NET 8 → .NET 10，两步走 | 2–4 周 |
| .NET 8（LTS） | 直接升至 .NET 10 | 3–10 天 |
| .NET 9（STS，2026-11 EOL） | 直接升至 .NET 10 | 1–3 天 |

**强烈不建议从 .NET 6 一步跨到 .NET 10**：跨越四个版本意味着要同时吞下 4 套 breaking changes。Microsoft Q&A 区域与多个生产案例（bilalkose.com.tr 2026-05 迁移日记）都验证了"两段式迁移"风险最低。

### 1.2 真实性能改进量化数据

微软官方口径为"5%–20% 综合提升，特定微基准可超 50%"。下面是从社区 BenchmarkDotNet 实测里挑出的硬数据，可直接放进 PPT：

| 工作负载 | .NET 9 用时 | .NET 10 用时 | 加速比 | 内存变化 |
|---|---|---|---|---|
| `Distinct().Contains(999)` | 16 967 ns | 47 ns | **361×** | 58 656 B → 64 B |
| `OrderBy().Contains(999)` | 12 884 ns | 50 ns | **258×** | 12 280 B → 88 B |
| `Union(_source).Contains(999)` | 16 910 ns | 56 ns | **302×** | 58 664 B → 72 B |
| `Reverse().Contains(999)` | 480 ns | 52 ns | **9.2×** | 4 072 B → 48 B |
| `WhereSelect().Contains(999)` | 1 782 ns | 260 ns | 6.9× | 持平 |
| `Append().Contains(999)` | 2 932 ns | 52 ns | 56× | 88 B → 56 B |

> 来源：cnblogs.com/luojin765（基于 BenchmarkDotNet，net9.0 vs net10.0）。这是 LINQ 语义感知优化的最直接证据，OrderBy+Contains、Distinct+Contains 这类"先排后查"操作从 O(n log n) 实际被降为 O(n)。

JIT 层面 .NET 10 的关键变化：

- **Struct 参数物理提升**：把 struct 的多个字段直接放进同一寄存器，省掉中间内存读写（Long → Int 都能受益）。
- **图基循环倒置（Loop Inversion）**：从词法分析改为图基自然循环识别，`for`/`while` 优化路径更精准。
- **数组接口方法去虚拟化**：`foreach (var x in arr)` 中 `IEnumerable<T>` 接口调用可被 devirtualize。
- **AVX10.2 支持** + **Arm64 SVE 向量化** + **Arm64 写屏障优化**（GC 暂停减少 8–20%）。
- **栈分配增强** + **JIT 内联/去虚拟化/转义分析**整体升级。

Okami101 2026 跨框架基准（6 框架同硬件同 PG 数据库）：

| 场景 | ASP.NET Core 10 | Spring Boot 4 | NestJS 11 | Laravel 12 |
|---|---|---|---|---|
| DB 密集型 RPS | 2 277 | 2 978 | 2 464 | 816 |
| DB 密集型 平均延迟 | **14.75 ms** | 21.08 ms | 29.36 ms | — |
| 运行时密集型 RPS | **5 099** | 4 497 | 4 332 | 1 446 |
| 运行时密集型 平均延迟 | **13.64 ms** | 16.59 ms | 17.72 ms | 85.13 ms |

.NET 10 在"运行时密集型"场景同时拿下 RPS 第一和延迟第一，是 DDDJNet 这种业务编排型微服务的明确信号。

### 1.3 社区踩过的坑（生产级）

把 2026 年公开案例汇总后，最常见的 6 类坑：

1. **CVE-2026-40372（DataProtection padding-oracle）** 仅在 .NET 10.0.7+ 修复。**结论：跑 .NET 10 必须装最新 patch。**
2. **`WithOpenApi()` 被弃用**（诊断 `ASPDEPR002`），统一改用内置 `AddOpenApi()` / `MapOpenApi()`，并把 Swashbuckle 从依赖里拆掉。
3. **EF 工具对多目标项目强制要求 `--framework net10.0`**，否则 `dotnet ef migrations add` 直接报错。
4. **EF 自动注入 `Application Name` 到连接字符串**，可能让 Dapper/raw ADO.NET 与 EF 共用连接池时出现 `TransactionScope` 升级到分布式事务。**缓解：显式设 `Application Name`。**
5. **SQL Server 2025 + 兼容级别 170** 时 EF 把 JSON 列映射为原生 `json` 类型而不是 `nvarchar(max)`，旧库迁移会生成 ALTER COLUMN。**缓解：显式 `HasColumnType("nvarchar(max)")` 或保持兼容级别 < 170。**
6. **Cookie 认证对 API 端点不再 302 重定向**，未登录直接返回 401/403，前端 Axios 拦截逻辑要补 401 处理分支。

此外还有：

- `ActivitySource.CreateActivity/StartActivity` 行为变更（OpenTelemetry 采样关联）；
- `BufferedStream.WriteByte` 不再隐式 flush；
- 默认 Tracing 上下文传播器升级到 W3C 标准（OpenTelemetry 链路跨服务可能因此变化）；
- `IPNetwork` 在 ASP.NET Core 被标 obsolete（`System.Net.IPNetwork` 替代）。

### 1.4 .NET 10 升级检查清单（DDDJNet 适用版）

- [ ] `global.json` 锁到 `10.0.100`（或最新 patch）
- [ ] 所有 `Microsoft.AspNetCore.*`、`Microsoft.EntityFrameworkCore.*`、`Microsoft.Extensions.*` 升级到 10.0.0+
- [ ] `<LangVersion>latest</LangVersion>`，并用 Roslyn 分析器对照 C# 14 编译错误
- [ ] 启动时跑 `dotnet ef migrations add BootstrapV10 --framework net10.0` 验证 EF 工具
- [ ] 把所有 `WithOpenApi()` 替换成 `MapOpenApi()` 链
- [ ] 审计所有 `Type.GetType("…")`、`Activator.CreateInstance`、`Assembly.LoadFrom` 等反射路径，配 AOT 分析器
- [ ] 显式给 SqlClient 连接串写 `Application Name=DDDJNet`
- [ ] 跑一遍集成测试，特别盯 OpenTelemetry trace 关联与 cookie 鉴权 401 路径

---

## 2. Aspire 13 完整指南

### 2.1 重大变化：去掉 ".NET" 前缀

Aspire 13（2025-11-11 GA）正式更名为 **Aspire**（不再叫 ".NET Aspire"），定位从".NET 微服务编排框架"升级为**多语言应用平台**：Python（uv/pip/venv、uvicorn、自动生成 Dockerfile）、JavaScript（Vite + npm、容器化构建）、.NET 并列为 first-class。

这是 DDDJNet 多语言架构（如未来用 Python 跑 AI 推理、Node 跑 BFF）天然契合的方向。

### 2.2 升级路径

```bash
# 1. 升级 CLI（13.3 起 CLI 已经是 NativeAOT .NET 工具）
dotnet tool install -g Aspire.Cli

# 2. 升级解决方案里的所有 Aspire 包
aspire update

# 3. 升级模板
dotnet new install Aspire.ProjectTemplates
```

`aspire init` 现在能在已有解决方案里**原地**生成 AppHost 和 ServiceDefaults，不需要改任何现有项目结构（folder/namespace/launchSettings.json/connection string 全部保留）。这对 DDDJNet 这种已上生产库极其重要。

AppHost 项目 SDK 由 `Microsoft.NET.Sdk` + `Aspire.AppHost.Sdk` 改为直接用 `Aspire.AppHost.Sdk/13.x`：

```xml
<Project Sdk="Aspire.AppHost.Sdk/13.0.0">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <IsAspireHost>true</IsAspireHost>
  </PropertyGroup>
</Project>
```

### 2.3 ServiceDefaults 最佳实践（DDDJNet 适用版）

Aaronontheweb/dotnet-skills 沉淀的 4 条核心经验：

1. **全解决方案只一个 ServiceDefaults 项目**，所有服务引用它。
2. **健康检查从 trace 中过滤掉**，避免 dashboard 被 `/health` 探测流量淹没。
3. **给健康检查打 tag**（`live` / `ready` / `startup`），K8s probe 走 tag 而不是路径。
4. **统一用 `StandardResilienceHandler`**（内置 retry + circuit breaker + timeout），而不是为每个 HttpClient 写一套。

DDDJNet 当前 `DDDJNetServiceDefaults` 已经覆盖 OpenTelemetry + health check，但建议加下面这段把 HTTP 弹性和服务发现纳入：

```csharp
// DDDJNet.ServiceDefaults/Extensions.cs
public static TBuilder AddDDDJNetDefaults<TBuilder>(this TBuilder builder)
    where TBuilder : IHostApplicationBuilder
{
    builder.AddServiceDefaults(); // 现有 OpenTelemetry/HealthCheck/ServiceDiscovery
    builder.Services.ConfigureHttpClientDefaults(http =>
    {
        // 1. 统一弹性：retry + breaker + timeout
        http.AddStandardResilienceHandler();

        // 2. Service Discovery
        http.AddServiceDiscovery();

        // 3. 自定义超时：DDDJNet 默认业务调用 5s
        http.AddResilienceHandler("dddjnet-pipeline", b =>
        {
            b.AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                ShouldHandle = new PredicateBuilder().Handle<HttpRequestException>()
                                                      .Handle<TimeoutRejectedException>()
            });
            b.AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                FailureRatio = 0.5,
                MinimumThroughput = 20,
                BreakDuration = TimeSpan.FromSeconds(30)
            });
            b.AddTimeout(TimeSpan.FromSeconds(5));
        });
    });
    return builder;
}
```

> ⚠️ **生产踩坑**：13.4 之前最常见的"我本机好使"问题是 CLI 版本与 `Aspire.AppHost.Sdk` 版本漂移，**必须**先跑 `aspire doctor` 检查。

### 2.4 新增 Resource 类型

Aspire 13 把"容器即构建产物"作为新范式：

```csharp
// 传统方式：先 dotnet publish，再 docker build
// 新方式：把 publish 出来的镜像直接作为 AppHost 的可执行资源
var api = builder.AddProject<Projects.DDDJNet_Api>("api")
    .WithHttpEndpoint(8080)
    .WithExternalHttpEndpoints();

var cache = builder.AddRedis("cache")
    .WithDataVolume("redis-data");

var db = builder.AddPostgres("postgres")
                 .AddDatabase("dddjnet");

var queue = builder.AddRabbitMQ("rabbit");

// 多语言：Python AI 服务
var ai = builder.AddPythonApp("ai", "../ai-service", "main:app")
    .WithUv()                     // 用 uv 管理依赖
    .WithHttpEndpoint(targetPort: 8000);

// 多语言：JS BFF
var bff = builder.AddViteApp("bff", "../bff-app")
    .WithNpm();
```

### 2.5 多环境配置

Aspire 13 引入"deploy state 本地保存"模式：

```bash
# 第一次：交互式选 subscription / rg / location
aspire deploy --environment staging

# 后续：自动复用之前的选择
aspire deploy --environment prod
```

DDDJNet 推荐目录结构（多环境 + 多租户）：

```
deploy/
├── staging/
│   ├── apphost.staging.yaml
│   └── parameters.staging.json
├── prod/
│   ├── apphost.prod.yaml
│   └── parameters.prod.json
└── shared/
    └── resources.common.json
```

---

## 3. C# 14 落地 DDD

### 3.1 `field` 关键字 + ValueObject

C# 14 的 `field` 关键字允许在半自动属性里直接引用编译器生成的 backing field，而**无需**手写 `_xxx` 私有字段。DDDJNet 现有的 `Money`（含 `Amount`/`Currency`）完美适配：

```csharp
// DDDJNet.Domain/Ordering/Shared/Money.cs (C# 14 化后)
public sealed class Money : ValueObject
{
    public decimal Amount
    {
        get;
        set => field = value < 0
            ? throw new ArgumentException("金额不能为负。")
            : Math.Round(value, 2);
    }

    public string Currency
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value) || value.Length != 3
            ? throw new ArgumentException("币种必须是 3 位 ISO 4217 代码。")
            : value.ToUpperInvariant();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    // ...Add/Subtract/Multiply 不变
}
```

**关键收益**：

- 不可变性的"看起来"和"实际是"统一：getter 是普通属性，setter 隐藏但有校验。
- 对 DDD Aggregate 的"业务不变量封装"几乎零样板：原本要写 `_amount` 字段 + getter + setter 三段式，现在 1 段。
- 配合 EF Core 10 的 `ComplexProperty`，字段保持 init 语义，ORM 通过 backing field 访问仍然正常。

更复杂的例子是 `OrderStatus` 状态机的合法转移校验：

```csharp
public sealed class OrderStatus : ValueObject
{
    private static readonly Dictionary<OrderStatusEnum, HashSet<OrderStatusEnum>> Allowed =
        new()
        {
            [OrderStatusEnum.Placed]   = new() { OrderStatusEnum.Paid,    OrderStatusEnum.Cancelled },
            [OrderStatusEnum.Paid]     = new() { OrderStatusEnum.Shipped, OrderStatusEnum.Refunded },
            [OrderStatusEnum.Shipped]  = new() { OrderStatusEnum.Delivered, OrderStatusEnum.Refunded },
            [OrderStatusEnum.Delivered]= new() { OrderStatusEnum.Completed },
        };

    public OrderStatusEnum State
    {
        get;
        set
        {
            var current = field; // 用 field 而不是 this.State
            if (current != OrderStatusEnum.None && !Allowed[current].Contains(value))
                throw new InvalidOrderStatusTransitionException(current, value);
            field = value;
        }
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return State;
    }
}
```

> ⚠️ **踩坑提示**：`field` 是 contextual keyword，只在属性访问器里识别。把它当变量名、参数名会编译失败。

### 3.2 扩展成员 + Maybe / Result

DDDJNet 已有的 `Maybe<T>` 和 `Result<T>` 用 extension block 增强可读性极强：

```csharp
// DDDJNet.Shared/Common/ResultExtensions.cs (C# 14 化)
public static class ResultExtensions
{
    extension<T>(Result<T> result)
    {
        // 扩展属性：是否成功且有值
        public bool HasValue => result.IsSuccess && result.Value is not null;

        // 扩展方法：Tap（成功时副作用，不改值）
        public Result<T> Tap(Action<T> action)
        {
            if (result.IsSuccess) action(result.Value);
            return result;
        }

        // 扩展方法：失败时记录日志
        public Result<T> TapError(Action<Error> action)
        {
            if (result.IsFailure) action(result.Error);
            return result;
        }
    }

    // 静态扩展成员：把 T 直接当 Result 工厂
    extension<T>(T value)
    {
        public static Result<T> AsSuccess() => Result<T>.Success(value);
    }
}

// 用法：像调用原生方法一样
return GetOrder(id)
    .Tap(o => _logger.LogDebug("已加载订单 {Id}", o.Id))
    .TapError(e => _logger.LogWarning("加载订单失败 {Code}", e.Code))
    .Map(o => o.ToDto());
```

对于 `Maybe<T>`：

```csharp
extension<T>(Maybe<T> maybe)
{
    public Maybe<TResult> Select<TResult>(Func<T, TResult> selector) =>
        maybe.Map(selector);

    public Result<T> ToResult(Error ifNone) =>
        maybe.HasValue ? Result<T>.Success(maybe.Value) : Result<T>.Failure(ifNone);
}

// LINQ 风格串联
return FindUser(id)
    .Select(u => u.Email)
    .ToResult(Error.UserNotFound);
```

### 3.3 partial 事件 / 构造器

`partial event` / `partial constructor` 主要给 Source Generator 用，但 DDDJNet 里也能落地——比如用 partial 构造器把"开/关审计"或"开/关 Outbox 拦截器"分文件注入：

```csharp
// 文件 1: 框架生成的 Order.cs
public partial class Order
{
    public partial event EventHandler<OrderPlacedEventArgs> Placed;

    public Order(OrderId id, CustomerId buyer)
    {
        Id = id;
        BuyerId = buyer;
        OnCreated();
    }

    partial void OnCreated();
}

// 文件 2: 业务团队维护的 Order.Hooks.cs
public partial class Order
{
    partial void OnCreated()
    {
        // 业务方可以安全地在这里加领域事件 / 审计
        AddDomainEvent(new OrderCreatedDomainEvent(Id));
    }
}
```

### 3.4 null 条件赋值 + nameof 开放泛型

```csharp
// 1. null 条件赋值
_cache?.Add(key, value);   // 旧写法
_cache?[key] = value;      // C# 14 写法（左侧支持）

// 2. nameof 开放泛型
var t = nameof(List<>); // 直接得 "List"，不需要 nameof(List<int>)
```

这两个特性用在 DDDJNet 的 InProcessEventBus 调度器里非常顺手。

---

## 4. EF Core 10 实战

### 4.1 ComplexProperty 持久化 ValueObject

**这是 DDDJNet 升级到 EF Core 10 收益最大的特性**。以前 DDDJNet 的 `Money`、`Address`、`Email` 等 ValueObject 要么：

- `OwnsOne` 展开成多列（查询麻烦、改 schema 痛苦）；
- `ToJson()` 存为 `nvarchar(max)`（不是原生类型，SQL Server 不会做 JSON 索引、校验）；
- 不存，每次都重新计算（性能差）。

EF Core 10 的 `ComplexProperty` + `ToJson()` 配合 SQL Server 2025 / Azure SQL 的原生 `json` 类型，把 ValueObject 持久化得既**类型安全**又**可查询可更新**。

```csharp
// DDDJNet.Infrastructure/Persistence/Configurations/OrderConfiguration.cs
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.HasKey(o => o.Id);
        b.OwnsOne(o => o.ShippingAddress, a => a.ToJson());
        b.OwnsOne(o => o.BillingAddress,  a => a.ToJson());
        b.OwnsOne(o => o.Total,           m => m.ToJson());
        b.OwnsMany(o => o.Lines,          l => l.ToJson());
    }
}
```

生成的 SQL（Azure SQL / SQL Server 2025 compat 170）：

```sql
CREATE TABLE [Orders] (
    [Id] uniqueidentifier NOT NULL,
    [BuyerId] uniqueidentifier NOT NULL,
    [ShippingAddress] json NOT NULL,    -- 原生 json 类型！
    [BillingAddress]  json NOT NULL,
    [Total]           json NOT NULL,
    [Lines]           json NOT NULL
);
```

### 4.2 ExecuteUpdate 直接打 JSON 内部字段

EF 9 之前 `ExecuteUpdateAsync` 改不到 JSON 列内部；EF 10 直接支持：

```csharp
// 改 JSON 内部某个字段，零 SELECT
await context.Orders
    .Where(o => o.Id == orderId)
    .ExecuteUpdateAsync(s => s
        .SetProperty(o => o.ShippingAddress.City, "Shenzhen")
        .SetProperty(o => o.Total.Amount,        199.99m));

// 生成的 SQL：
-- UPDATE [Orders] SET [ShippingAddress] = JSON_MODIFY([ShippingAddress], '$.City', N'Shenzhen'),
--                       [Total]           = JSON_MODIFY([Total],           '$.Amount', 199.99)
-- WHERE [Id] = @id
```

> 来源：whizbang-lib 实测，避免了"先 SELECT → 改对象 → SaveChanges"三次往返。

### 4.3 LeftJoin / RightJoin LINQ 一等公民

EF Core 10 把 `LeftJoin` / `RightJoin` 升为 IQueryable 扩展方法，**不再**需要 `GroupJoin + DefaultIfEmpty + SelectMany` 三段式：

```csharp
// 旧：客户 + 最近一笔订单（可空）
var q = context.Customers
    .GroupJoin(context.Orders,
        c => c.Id, o => o.CustomerId,
        (c, os) => new { c, os })
    .SelectMany(x => x.os.DefaultIfEmpty(),
        (x, o) => new { x.c, LatestOrder = o });

// 新：直接写意图
var q = context.Customers
    .LeftJoin(context.Orders,
        c => c.Id, o => o.CustomerId,
        (c, o) => new { Customer = c, LatestOrder = (Order?)o });

// 生成的 SQL 完全相同：LEFT OUTER JOIN
```

**DDDJNet 场景**：优惠券系统的"客户 + 是否使用过此券"、盘点系统的"产品 + 当前库存"、订单的"客户 + 最近一次收货地址"都可以用 `LeftJoin` 重写。

### 4.4 性能与限制

| 维度 | EF Core 9 (OwnsMany) | EF Core 10 (ComplexProperty + ToJson) |
|---|---|---|
| JSON 列类型 | nvarchar(max) | 原生 `json`（SQL Server 2025 / Azure SQL） |
| 校验 | 应用层 | 数据库层 |
| ExecuteUpdate 部分更新 | 不支持 | 支持 |
| 索引 | 计算列 / Fulltext | 原生 JSON 索引 |
| LINQ 翻译 | 受限 | 完整支持 |
| 二进制大小 | 较小 | 略大（向量搜索、JSON 路径 API） |

**已知限制**（EF Core 10.0 文档明确写出的）：

- `ComplexProperty().ToJson()` **不能**用 `ExecuteUpdateAsync` 同时改 JSON 字段和其他列（必须拆两次或用 raw SQL）。
- `ToJson()` 集合类型必须是 `IReadOnlyList<T>` 或 `List<T>`，不能用 `ISet<T>`（DDDJNet 当前 `Order.Lines` 已经是 `IReadOnlyList<OrderLine>`，OK）。
- 如果想用向量搜索，需要 SQL Server 2025 + `vector(1536)` 列；DDDJNet 的 `Product.DescriptionEmbedding` 可以直接加 `SqlVector<float>`。

### 4.5 UUIDv7 替换雪花 ID

EF Core 10 + PostgreSQL 18 把 `Guid.CreateVersion7()` 直接翻译为 `uuidv7()`：

```csharp
// 在聚合根工厂里
public static Order Create(CustomerId buyer, Address shipping)
{
    var id = new OrderId(Guid.CreateVersion7());  // 时序有序、数据库 B+Tree 友好
    return new Order(id, buyer, shipping);
}
```

DDDJNet 当前的 `OrderId` / `CustomerId` / `ProductId` 都是 `Guid`，切到 v7 零侵入。

---

## 5. HybridCache 深度

### 5.1 防雪崩原理

`Microsoft.Extensions.Caching.Hybrid`（.NET 9 GA，.NET 10 强化）三道防线：

```
请求 A  ─┐
请求 B  ─┤── GetOrCreateAsync("product:42")
请求 C  ─┘         │
                   ▼
         ┌─── L1 进程内 IMemoryCache ───┐
         │      命中 → 立即返回          │
         │      未命中 ↓                 │
         ├──── L2 分布式 Redis ──────────┤
         │      命中 → 回填 L1 + 返回     │
         │      未命中 ↓                 │
         └──── Factory（DB）─────────────┘
                ↑
                │ Stampede 防护：同一 key 在一个 HybridCache 实例内
                │ 只允许一个 caller 调用 factory，其他 await 同一个 Task
                └─
```

### 5.2 DDDJNet 多租户场景写法

```csharp
// DDDJNet.Api/Common/HybridCachedEndpointFilter.cs
public sealed class HybridCachedEndpointFilter : IEndpointFilter
{
    private readonly HybridCache _cache;
    public HybridCachedEndpointFilter(HybridCache cache) => _cache = cache;

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext ctx,
        EndpointFilterDelegate next)
    {
        var tenant = ctx.HttpContext.GetTenantId();           // 来自 TenantResolution
        var key    = $"{tenant}:{ctx.HttpContext.Request.Path}";

        return await _cache.GetOrCreateAsync(
            key,
            async ct => await next(ctx),                     // 调下游
            new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(5),
                LocalCacheExpiration = TimeSpan.FromSeconds(30)
            });
    }
}
```

`Microsoft.Extensions.Caching.Hybrid` 在 .NET 10 默认序列化器是 `JsonSerializer`（基于 `System.Text.Json` 源生成器，AOT 友好）。DDDJNet 的 `HybridCachedEndpointFilter` 当前用的是 IMemoryCache + IDistributedCache 自行组合，建议迁到 HybridCache：

```csharp
// Program.cs
builder.Services.AddHybridCache(opts =>
{
    opts.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromSeconds(30)
    };
});

// 多租户 key 前缀：HybridCache 不内置 tag 失效，写一个 InvalidateAsync
public static class HybridCacheTenantExtensions
{
    public static async Task InvalidateTenantAsync(
        this HybridCache cache, string tenantId, CancellationToken ct = default)
    {
        await cache.RemoveAsync($"{tenantId}:*", ct);  // 简化版：实际可用 tag
    }
}
```

### 5.3 雪崩防护的"双保险"实践

防雪崩只有 HybridCache 不够。DDDJNet 已在用 `Microsoft.Extensions.Http.Resilience`，建议配合：

```csharp
// ServiceDefaults/Extensions.cs
http.AddResilienceHandler("dddjnet-pipeline", b =>
{
    // 1. Rate Limiter（System.Threading.RateLimiting 已经在 .NET 10 默认有）
    // 2. Retry + Jitter，避免重试雪崩
    b.AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true
    });
    // 3. Circuit Breaker：半熔断时立即 fallback 到本地缓存
    b.AddCircuitBreaker(new CircuitBreakerStrategyOptions
    {
        FailureRatio = 0.5,
        MinimumThroughput = 20,
        BreakDuration = TimeSpan.FromSeconds(30)
    });
    // 4. Timeout 防止线程堆积
    b.AddTimeout(TimeSpan.FromSeconds(5));
});
```

**Redis 推荐配置**（与 HybridCache L2 配合）：

```csharp
builder.Services.AddStackExchangeRedisCache(opts =>
{
    opts.Configuration = builder.Configuration.GetConnectionString("Redis");
    opts.InstanceName = "DDDJNet:";
    // 关键：开启 multi-key 批量删除，避免循环 DEL
});

// 启用 Redis Pub/Sub 通知多实例 L1 失效（开源扩展 Pandatech.DistributedCache）
```

---

## 6. AOT 实战

### 6.1 DDDJNet 各组件的 AOT 友好度评分

| 项目 | AOT 友好度 | 关键障碍 | 建议 |
|---|---|---|---|
| `DDDJNet.Shared` | ⭐⭐⭐⭐⭐ | 无 | 全 AOT-safe，是 SDK 模板基础 |
| `DDDJNet.Domain` | ⭐⭐⭐⭐⭐ | 无（纯 POCO + 工厂） | 完美 AOT |
| `DDDJNet.Application` | ⭐⭐⭐⭐ | Mediator 反射、AutoMapper 16 | 改用 source-generated mapper |
| `DDDJNet.Infrastructure` | ⭐⭐ | EF Core 反射、Newtonsoft.Json 残留、Outbox 拦截器 | 留 JIT 模式 |
| `DDDJNet.Api` | ⭐⭐⭐⭐ | Minimal API、System.Text.Json source-gen | AOT 首选入口 |
| `DDDJNet.McpServer` | ⭐⭐⭐ | MCP SDK 部分反射 | 观察上游 |
| `DDDJNet.AppHost` | ⭐⭐⭐ | Aspire Dashboard 注入 | 仅本地 |

### 6.2 DDDJNet.Api 启用 AOT 的具体步骤

```xml
<!-- DDDJNet.Api.csproj -->
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <PublishAot>true</PublishAot>
  <InvariantGlobalization>true</InvariantGlobalization>
  <JsonSerializerIsReflectionEnabledByDefault>false</JsonSerializerIsReflectionEnabledByDefault>
</PropertyGroup>
```

```csharp
// Program.cs
[JsonSerializable(typeof(OrderDto))]
[JsonSerializable(typeof(PagedResult<OrderDto>))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
public partial class DDDJNetJsonContext : JsonSerializerContext { }

// 注入
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.TypeInfoResolverChain.Insert(0, DDDJNetJsonContext.Default);
});
```

### 6.3 性能数据

社区已发布的对比（ASP.NET Core 10 Minimal API on 2025 AMD EPYC）：

| 指标 | JIT | AOT |
|---|---|---|
| 冷启动 | 200–600 ms | 5–40 ms |
| 内存驻留 | 85–150 MB | 28–60 MB |
| 容器镜像 | ~200 MB | 20–40 MB |
| RPS（持续高负载） | 持平或略高 | 持平或略低 |

AOT 在"启动+扩展"场景（Serverless、瞬时高并发）优势巨大；在"持续稳定流量 + PGO"场景 JIT 可能反超。

### 6.4 DDDJNet 实践策略

- **Web API（DDDJNet.Api）**：开启 AOT，JSON 用源生成；EF 走 `Microsoft.EntityFrameworkCore.Tasks` 预编译。
- **Worker（OutboxProcessor）**：保持 JIT；Outbox 拦截器含反射 + dynamic，强行 AOT 收益小、风险高。
- **MCP Server（DDDJNet.McpServer）**：观察，等待官方 AOT 故事。
- **AppHost**：仅本地开发，发布时不参与。

---

## 7. 给 DDDJNet 的 30 条具体建议

按优先级从高到低排列，每条都给出"做什么 / 为什么 / 怎么做"。

### 7.1 升级与基础设施（前 10 条）

1. **立刻把 `global.json` 锁到 `10.0.100` 以上的最新 patch**——CVE-2026-40372 等高危漏洞只在新 patch 修。
2. **从 .NET 8 直接升 .NET 10，不要走 .NET 9**——节省时间、避开 9 的额外 EOL 焦虑。
3. **`Microsoft.AspNetCore.*`、`Microsoft.EntityFrameworkCore.*`、`Microsoft.Extensions.*` 全部对齐到 10.0.0**——混版本会有 reference 冲突和包解析器警告。
4. **Aspire 升级到 13.0+，把 AppHost 项目 SDK 改为 `Aspire.AppHost.Sdk/13.0.0`**——原 `Microsoft.NET.Sdk`+`Aspire.AppHost.Sdk` 双 SDK 写法在 13 已废弃。
5. **AppHost 入口加 `aspire doctor` CI 步骤**——杜绝 CLI 与 AppHost SDK 版本漂移。
6. **`AddServiceDefaults()` 替换为 `AddDDDJNetDefaults()`**，统一收纳 OpenTelemetry + HealthCheck + ServiceDiscovery + StandardResilienceHandler。
7. **健康检查按 tag 分流**（`live` / `ready`），K8s liveness 走 `/alive`，readiness 走 `/health`——避免容器重启风暴。
8. **把所有 `WithOpenApi()` 换成 `MapOpenApi()`**，把 Swashbuckle 从依赖中移除——`ASPDEPR002` 警告 14 之后就成 error。
9. **SqlClient 连接串显式写 `Application Name=DDDJNet-{Service}`**——避开 EF 自动注入造成的 `TransactionScope` 升级。
10. **给所有反射路径加 `[DynamicallyAccessedMembers]` 标注**——为未来 AOT 化铺路，先从 `DDDJNet.Shared`、`DDDJNet.Domain` 开始。

### 7.2 EF Core 10 重构（11–18 条）

11. **把所有 `OwnsOne().ToJson()` 的 ValueObject（Money / Address / Email）改为 `ComplexProperty().ToJson()`**——DDDJNet 升级到 EF 10 最大收益点。
12. **在 Order 聚合上启用 `ExecuteUpdate` 更新 JSON 内部字段**——避免 SELECT 改 SAVE 三次往返。
13. **在仓储层把所有 `GroupJoin + DefaultIfEmpty + SelectMany` 改为 `LeftJoin`**——10 仓库查询全部受益于意图明确 + 同等 SQL。
14. **`Guid` 主键全部切到 `Guid.CreateVersion7()`**——PostgreSQL 18 直接翻译为 `uuidv7()`，索引零碎片。
15. **把 `IReadOnlyList<OrderLine>` 的 `OwnsMany().ToJson()` 升级为 `ComplexProperty().ToJson()`**——享受原生 json 校验与索引。
16. **`IHasMultiTenant` 的 `TenantId` 加 `HasDefaultValueSql("session_context(N'TenantId')")`**——SQL Server 上下文传递，减少应用层 WHERE 注入。
17. **`ApplicationDbContext.OnModelCreating` 启用 `ConfigureTwentyComplexTypesAsComplex()`**——DDDJNet 已经有 20+ ValueObject 都能享受这条命令。
18. **EF 迁移 CI 加 `--framework net10.0` 参数**——否则 `dotnet ef migrations add` 报错。

### 7.3 C# 14 + 性能优化（19–24 条）

19. **`Money` / `OrderStatus` / `Address` 全部用 `field` 关键字重写**——简化不可变校验样板，对 DDD Aggregate 最直接收益。
20. **`Maybe<T>` / `Result<T>` 用 extension block 补 Tap / Select / ToResult**——代码可读性显著提升。
21. **`ResultExtensions.cs` 命名空间统一为 `DDDJNet.Shared.Common`**——和现有 Maybe/Result 放一起，零破坏。
22. **把 `WithOpenApi` 迁移后保留一组 `JsonSerializerContext` 源生成器**（已有 `DDDJNetJsonContext` 的话直接扩展）。
23. **LINQ 热点（统计、报表、领域服务）review 一遍，识别可改写为"集合内置 Contains"的点**——参考 .NET 10 Distinct/OrderBy 加速 200× 案例。
24. **Nullable 结构字段全部加 `??`**——JIT 10 在可空引用追踪上做了大量优化。

### 7.4 缓存 + 后台处理（25–27 条）

25. **缓存层全部迁到 `HybridCache`**，把 `HybridCachedEndpointFilter` 真正启用——同时拿到 L1/L2 与 stampede 防护。
26. **Redis 启用 `Microsoft.Extensions.Caching.StackExchangeRedis` + `Microsoft.Aspire.Hosting.Redis`**——Aspire 13 一行 `builder.AddRedis("cache")` 配齐。
27. **Outbox 处理器保持用 `Channel<T>` 而非外部 MQ**——DDDJNet 已是 in-process，迁到 `System.Threading.Channels`（bounded + backpressure）比 RabbitMQ 更轻量；只有跨服务才上 RabbitMQ。

### 7.5 可观测 / 部署 / AI（28–30 条）

28. **OpenTelemetry 自动 trace ASP.NET Core + HttpClient + Runtime + EF Core + Npgsql/SqlClient**——Aspire 13 默认全开。
29. **Docker 镜像切换到 `.NET 10` 的 Ubuntu Chiseled 镜像**——`mcr.microsoft.com/dotnet/aspnet:10.0-jammy-chiseled`，相比 default image 体积更小、攻击面更小。
30. **DDDJNet.McpServer 集成 `Microsoft.Extensions.AI`**，让 AI Agent 通过 IChatClient 调用本地工具（订单查询、库存查询），这是 DDDJNet 差异化的下一个引爆点。

---

## 8. 参考链接

### 官方文档

- [.NET 10 GA 公告](https://devblogs.microsoft.com/dotnet/announcing-dotnet-10/)
- [.NET 10 Runtime What's New](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/runtime)
- [C# 14 What's New](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14)
- [EF Core 10 What's New](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew)
- [Aspire 13 What's New](https://aspire.dev/whats-new/aspire-13/)
- [Aspire Service Defaults](https://aspire.dev/get-started/csharp-service-defaults/)
- [Breaking Changes in .NET 10](https://learn.microsoft.com/dotnet/core/compatibility/10)
- [HybridCache in ASP.NET Core 10](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid?view=aspnetcore-10.0)
- [EF NativeAOT & Precompiled Queries](https://learn.microsoft.com/ef/core/performance/nativeaot-and-precompiled-queries)
- [Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai)

### 社区实战

- [Okami101 2026 Web API Benchmark](https://bytepith.com/article/aspnet-core-leads-2026-api-benchmark-beats-laravel-61)
- [FastEndpoints vs Minimal API vs Controllers 2026 Benchmark](https://codemajesty.tech/blog/fastendpoints-vs-minimal-api-vs-controllers-dotnet-10-benchmarks/)
- [.NET 10 性能突破：持续优化才是质变关键](https://www.cnblogs.com/luojin765/p/19214674)
- [bilalkose.com.tr .NET 10 LTS Migration Diary](https://bilalkose.com.tr/tr/Blog/Details/net-10-lts-production-patterns-migration)
- [EF Core 10 LeftJoin/RightJoin 实战](https://adrianbailador.github.io/blog/45-leftjoin-and-rightjoin/)
- [EF Core 10 Native JSON 实战](https://tiagotartari.net/novidades-do-net-10-suporte-nativo-ao-tipo-json-no-ef-core-10.html)
- [Aaronontheweb/dotnet-skills Aspire Service Defaults](https://github.com/Aaronontheweb/dotnet-skills/blob/master/skills/aspire-service-defaults/SKILL.md)
- [StartDebugging: Aspire 13.4 + .NET 10/11 实战](https://startdebugging.net/2026/07/how-to-add-aspire-to-an-existing-aspnetcore-solution-without-restructuring-it/)
- [Pandatech.DistributedCache HybridCache 实战](https://feed.nuget.org/packages/Pandatech.DistributedCache/6.0.1)
- [whizbang EF Core 10 Usage Standards](https://github.com/bijancamp/whizbang/blob/develop/ai-docs/efcore-10-usage.md)
- [Native AOT 10 实战分析](https://paulyu.me/articles/1137)
- [Microsoft.Extensions.AI 架构师视角](https://pragmaticstack.in/microsoft-extensions-ai-the-unified-client-layer)
- [.NET 10 C# 14 实战（CSDN）](https://blog.csdn.net/gangzhucoll/article/details/159888387)
- [dotnet-claude-kit Breaking Changes .NET 9→10](https://github.com/Trossitec/dotnet-claude-kit/blob/main/knowledge/breaking-changes.md)
- [aspnix Native AOT in ASP.NET Core 10](https://aspnix.com/posts/native-aot-deployment-in-asp-net-core-10)
- [Dynamic AOT Safe in .NET 10](https://www.devleader.ca/2026/05/28/making-reflection-native-aot-safe-in-net-10-dynamicallyaccessedmembers-guide)
- [C# 14 field keyword 实战（CSDN）](https://blog.csdn.net/gangzhucoll/article/details/159888387)
- [Partial Events & Constructors in C# 14](https://www.c-sharpcorner.com/article/partial-events-and-constructors-in-c-sharp-14-net-10-explained-with-examples/)
- [Redis: Thundering Herd Problem](https://redis.io/blog/how-to-tame-the-thundering-herd-problem.md)
- [Channels vs TPL Dataflow vs Rx.NET 2026](https://codingdroplets.com/channels-vs-tpl-dataflow-vs-rxnet-dotnet)
- [System.Threading.Channels 深度解析（CSDN）](https://blog.csdn.net/songhuangong123/article/details/163164187)

---

**报告结束。** 任何问题请在 DDDJNet GitHub Discussions 发起，作者会跟进。

