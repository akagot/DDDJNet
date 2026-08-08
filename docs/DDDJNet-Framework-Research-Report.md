# .NET DDD 与微服务开源框架全景调研报告（2024–2026）

> **调研范围**：Furion、ABP Framework、eShopOnContainers / .NET Aspire、CleanArchitecture、MasaFramework、ID 生成库、对象映射库、命令查询消息库、事件溯源库
> **目标项目**：DDDJNet（基于 DDD 的 .NET 微服务框架）
> **报告生成时间**：2026-08-08

---

## 目录

1. [执行摘要](#1-执行摘要)
2. [Furion](#2-furion)
3. [ABP Framework](#3-abp-framework)
4. [eShopOnContainers / .NET Aspire](#4-eshoponcontainers--net-aspire)
5. [CleanArchitecture by Jason Taylor](#5-cleanarchitecture-by-jason-taylor)
6. [MasaFramework](#6-masaframework)
7. [ID 生成：NUlid / NewId / UUIDv7](#7-id-生成nulid--newid--uuidv7)
8. [对象映射：Mapster / AutoMapper / Mapperly](#8-对象映射mapster--automapper--mapperly)
9. [命令 / 查询 / 事件：MediatR / MassTransit / Brighter / Wolverine](#9-命令--查询--事件mediatr--masstransit--brighter--wolverine)
10. [事件溯源：Marten / EventStoreDB (KurrentDB)](#10-事件溯源marten--eventstoredb-kurrentdb)
11. [综合对比与选型矩阵](#11-综合对比与选型矩阵)
12. [针对 DDDJNet 的采纳建议](#12-针对-dddjnet-的采纳建议)
13. [参考资料](#13-参考资料)

---

## 1. 执行摘要

本次调研覆盖了 2024–2026 年 .NET 生态中最具影响力的 DDD 与微服务相关开源项目。**最关键的变化是 2025 年 7 月**：MediatR 与 AutoMapper 由 Jimmy Bogard 正式商业化（自 v13 / v15 起采用 RPL 1.5 双许可证），引发了整个生态的迁移潮——**Wolverine**、**Mediant**、**Requestum**、**Mapperly**、**Mapster** 等 MIT / 永久免费项目获得显著关注。

### 核心结论

| 类别 | 推荐方案 | 备选 | 不推荐（新项目） |
|---|---|---|---|
| 全家桶框架 | ABP Framework（商业背书） | Furion（中文社区） | — |
| 微服务参考 | .NET Aspire（Microsoft） | eShopOnContainers | — |
| DDD 教学模板 | CleanArchitecture | MasaFramework | — |
| 命令 / 查询总线 | **Wolverine**（MIT、含 Outbox + Saga） | Brighter / MassTransit | **MediatR v13+**（RPL 1.5） |
| 对象映射 | **Mapperly**（Source Generator、AOT 友好） | Mapster | **AutoMapper v15+**（RPL 1.5） |
| ID 生成 | **UUIDv7**（.NET 9 内置） | NewId / NUlid | Guid.NewGuid()（v4 有索引碎片） |
| 事件溯源 | Marten（Postgres 友好） | KurrentDB | — |

---

## 2. Furion

### 基本信息

- **Gitee 仓库**：<https://gitee.com/dotnetchina/Furion>（**4.2K+ Fork**、**25K+ Star** 量级，国内最火的 .NET 框架）
- **GitHub 仓库**：<https://github.com/MonkSoul/Furion>（镜像仓库，v4 分支下 8,643+ commits）
- **最新版本**：v4.9.9.65（2026-08-07 发布）
- **支持 .NET**：.NET 6 / 7 / 8 / 9 / 10 / 11
- **许可证**：**Apache-2.0**（与 ABP 的 LGPL-3.0 形成对比）
- **作者**：百小僧（MonkSoul）

### 核心优势

1. **国内最活跃的中文 .NET 框架**：文档中文、教程体系完整、有大量中文社区资源
2. **脚手架 + 一体化**：内置完整 Web 开发框架，集成 MVC、依赖注入、ORM（SqlSugar / EFCore）、任务调度、事件总线、远程请求、动态 API、鉴权、多租户、缓存、限流、对象映射（Mapster）
3. **Apache-2.0 许可**：商业友好，可放心用于商业产品
4. **体积小**：以 NuGet 包 `Furion` 形式发布，可直接集成到任意 .NET/C# 应用
5. **支持 .NET 11 / HTTP/3**：2026 年新增 `HTTP` 远程请求 `zstd` 解压、ETag 缓存、配额策略

### 框架架构

```
Furion 架构
├── framework/                # 框架核心源码
│   ├── Furion/              # 主框架
│   ├── Furion.Extras.*      # 扩展包（CAP、Job、Logging 等）
│   └── Furion.Template.*    # 模板项目
├── samples/                 # 示例代码
├── templates/               # 脚手架模板
├── tools/                   # CLI 工具
└── docs/                    # 文档
```

**分层模式**（约定俗成）：

```
DDDJNet.Web.Entry    → 表现层（控制器 / Minimal API）
DDDJNet.Application  → 应用层（业务编排）
DDDJNet.Core         → 领域层（实体、聚合根、领域服务）
DDDJNet.Shared       → 共享层
```

### DDD 支持

- 提供 `IDynamicApiController` 动态 API 特性
- 内置依赖注入与 AOP 拦截（`IFilter`）
- 支持多租户（基于 `IUserManager`、`ITenant`）
- 集成 `Mapster` 与 `EFCore.PgSqlSugar` 作为可选 ORM
- **不足**：Furion 本身不是严格的 DDD 框架，更像是"快速开发脚手架"，实体、聚合根需要开发者自行约定

### 与 DDDJNet 的契合度

✅ **高契合**：中文友好、Apache-2.0 许可、可作为底层 Web 框架  
⚠️ **注意**：若需严格 DDD 分层，需自己约束边界；ORM 选择更自由

---

## 3. ABP Framework

### 基本信息

- **GitHub 仓库**：<https://github.com/abpframework/abp>
- **最新版本**：v10.7.0-rc.1 / v10.6.0（2026）
- **支持 .NET**：.NET 8 / 9 / 10
- **许可证**：**MIT（开源框架）** + ABP Commercial（商业模块）
- **GitHub Star**：**~14K+**（截至 2026 年，是全球最流行的 .NET 应用框架之一）
- **作者**：Volosoft（公司化运营，土耳其团队）

### 核心特性

1. **完整的 DDD 实现**
   - 实体（`Entity<TKey>`）、值对象（`ValueObject`）、聚合根（`AggregateRoot<TKey>`）、仓储（`IRepository<TEntity, TKey>`）
   - 领域服务（`DomainService`）、领域事件（`EntityCreatedEvent` / `EntityUpdatedEvent` / `EntityDeletedEvent`）
   - Specification 模式（`Specification<T>`）

2. **模块化单体（Modular Monolith）**
   - 每个模块是独立的类库，继承 `AbpModule`
   - 通过 `DependsOn` 声明依赖
   - 支持动态模块加载（`PlugIn` 模式）
   - 示例模块：Account、Identity、OpenIddict、Tenant Management、Permission Management、Setting Management、Audit Logging、BLOB Storing

3. **多租户（SaaS）**
   - 内置多租户支持，**共享数据库 / 分库 / 独立数据库** 多种策略
   - 基于 `IMultiTenant` 接口，`CurrentTenant` 自动解析
   - 与 OpenIddict 集成做身份认证

4. **微服务支持**
   - 提供 `abp new BookStore -u microservice` 模板
   - 集成 gRPC、Ocelot/YARP API Gateway
   - 内置分布式事件总线（`IDistributedEventBus`）

5. **横切关注点（开箱即用）**
   - 异常处理（`AbpExceptionFilter` → ProblemDetails）
   - 验证（FluentValidation 自动集成）
   - 授权（声明式 `[Authorize]` + Permission）
   - 本地化（多语言资源）
   - 缓存（`IDistributedCache` + 多级缓存）
   - 审计日志
   - 设置管理

### 关键设计模式

```
┌─────────────────────────────────────┐
│      Presentation (Web/Api)         │
│   - Controllers / Minimal API       │
│   - SignalR Hubs                    │
└──────────────┬──────────────────────┘
               │ depends on
┌──────────────▼──────────────────────┐
│   Application (UseCase 编排)         │
│   - IApplicationService             │
│   - DTOs / AutoMapper Profiles      │
└──────────────┬──────────────────────┘
               │ depends on
┌──────────────▼──────────────────────┐
│      Domain (业务核心)               │
│   - AggregateRoot / Entity          │
│   - Domain Service / Domain Event   │
│   - Repository Interface            │
└──────────────┬──────────────────────┘
               │ implemented by
┌──────────────▼──────────────────────┐
│ Infrastructure (技术实现)            │
│   - EF Core DbContext               │
│   - Repository Implementation       │
│   - External API / BLOB / Email     │
└─────────────────────────────────────┘
```

### 2025–2026 关键更新

- **v9.x（2025）**：集成 **Mapperly** 替代部分 AutoMapper 场景；支持 .NET 9
- **v10.x（2026）**：进一步强化多租户、Blazor UI、AI 集成（lowcode/AI 模块）
- **AI 编程规则**：提供 `ai-rules/` 目录，便于 Copilot / Claude Code 生成符合 ABP 约定的代码

### 与 DDDJNet 的契合度

✅ **极高契合**：ABP 是 DDDJNet 最直接的参考对象  
✅ MIT 许可可商用  
⚠️ **学习曲线陡峭**、生态绑定深（EF Core + Identity）  
⚠️ 部分高级模块（UI 主题、商业 SaaS 模板）需购买 ABP Commercial

---

## 4. eShopOnContainers / .NET Aspire

### 基本信息

- **GitHub 仓库**：<https://github.com/dotnet-architecture/eShopOnContainers>
- **状态**：已 archive，由 eShop（基于 Aspire）取代
- **新版本**：
  - **eShopOnAspire**（2025+）：基于 .NET Aspire
  - **eShop 参考实现**：<https://github.com/dotnet/eShop>
- **许可证**：MIT
- **支持**：Microsoft .NET 团队官方维护

### eShopOnContainers（参考架构）

经典微服务参考应用，包含 11+ 个微服务：

| 服务 | 职责 |
|---|---|
| Catalog.API | 商品目录 |
| Basket.API | 购物篮（Redis 存储） |
| Ordering.API | 订单（DDD + CQRS + Event Sourcing） |
| Identity.API | 身份认证（OIDC） |
| Marketing.API | 营销活动 |
| Payment.API | 支付模拟 |
| WebMVC / WebSPA | Web 前端 |
| WebStatus | 健康检查 |
| Mobile.BFF | 移动端 API Gateway |

**关键技术栈**：

- 容器化：Docker + docker-compose / Kubernetes
- 消息总线：RabbitMQ / Azure Service Bus
- API Gateway：Ocelot（API Gateway 模式 / BFF）
- Event Bus：基于发布订阅模式的 `IEventBus` 抽象
- 数据：每个服务独立数据库（Catalog→MongoDB、Ordering→SQL Server、Basket→Redis）
- **Ordering 服务完整实现 CQRS + DDD + Event Sourcing**（用 `EventFlow` 库）

### .NET Aspire（2024+ 新核心）

**.NET Aspire** 是 Microsoft 推出的**云原生分布式应用编排栈**，核心价值：

1. **AppHost（编排入口）**：
   ```csharp
   var builder = DistributedApplication.CreateBuilder(args);
   var postgres = builder.AddPostgres("postgres")
       .WithDataVolume();
   var catalogDb = postgres.AddDatabase("catalogdb");
   var catalogApi = builder.AddProject<Projects.Catalog_Api>("catalogapi")
       .WithReference(catalogDb);
   builder.Build().Run();
   ```

2. **服务发现**：内置 `WithReference()` / `WaitFor()`，自动注入连接字符串

3. **可观测性**（默认开启）：
   - OpenTelemetry Trace / Metrics / Logs
   - 健康检查端点
   - 结构化日志

4. **服务依赖集成**：
   - `builder.AddRedis("cache")`
   - `builder.AddRabbitMQ("messaging")`
   - `builder.AddSqlServer("db")`
   - `builder.AddKafka("broker")`

5. **部署**：
   - 开发：`dotnet run --project AppHost` 一键启动
   - 生产：通过 `azd` 部署到 Azure Container Apps / Kubernetes

### 2024–2026 关键里程碑

- **.NET 8 + Aspire GA（2024-05）**：Aspire 1.0 正式发布
- **.NET 9（2024-11）**：Aspire 9.0，新增 Dashboard 改进
- **.NET 10（2025-11）**：Aspire 10.0，多语言支持（Python/Node.js），polyglot microservices
- **2026**：Aspire 进一步集成 AI / Vector Database

### 与 DDDJNet 的契合度

✅ **强烈推荐**：将 Aspire 作为本地开发与编排栈  
✅ 适合做"DDDJNet 演示项目 / 参考实现"  
⚠️ Aspire 是**编排 + 可观测性**，不替代 DDD 框架

---

## 5. CleanArchitecture by Jason Taylor

### 基本信息

- **GitHub 仓库**：<https://github.com/jasontaylordev/CleanArchitecture>
- **最新版本**：v2026.04（2026-04 持续更新）
- **GitHub Star**：**20.4K**（2026-08，**全球最知名的 .NET 模板项目**）
- **支持 .NET**：.NET 10
- **许可证**：**MIT**
- **作者**：Jason Taylor（澳大利亚 Microsoft MVP）

### 核心架构

经典 Clean Architecture 四层：

```
CleanArchitecture/
├── src/
│   ├── Domain/            # 领域层（实体、值对象、领域事件、领域异常）
│   ├── Application/       # 应用层（Commands / Queries / Handlers / Validators / DTOs）
│   ├── Infrastructure/    # 基础设施层（EF Core / Identity / 邮件）
│   └── Web/               # 表示层（API Endpoints / SignalR / 静态资源）
├── tests/
│   ├── Application.UnitTests/
│   ├── Domain.UnitTests/
│   └── Infrastructure.IntegrationTests/
└── templates/             # 多模板：ca-use-case / ca-sln 等
```

### 关键设计

1. **CQRS 模式**：
   - `IRequest` / `IRequestHandler`（基于 MediatR，但 v13+ 商业化后建议换 Wolverine）
   - Command 与 Query 严格分离

2. **FluentValidation**：
   ```csharp
   public class CreateTodoItemCommandValidator : AbstractValidator<CreateTodoItemCommand>
   {
       public CreateTodoItemCommandValidator()
       {
           RuleFor(v => v.Title).NotEmpty().MaximumLength(200);
       }
   }
   ```

3. **领域事件**：
   ```csharp
   public class TodoItemCreatedEvent : DomainEvent
   {
       public TodoItem Item { get; }
   }
   ```

4. **EF Core + Global Query Filter**：
   - 自动软删除过滤
   - 多租户过滤

5. **集成 .NET Aspire**（2025–2026）：
   - 模板内置 `AppHost` 项目
   - 可直接 `aspire run` 启动

6. **支持多种前端**：
   - Angular、React、Web API Only、Blazor WebAssembly

### 2025–2026 关键变更

- 集成 **.NET Aspire AppHost**
- 升级 .NET 10
- 引入 **ADR（架构决策记录）** 文档
- 模板化更强：使用 `dotnet new install` 安装

### 与 DDDJNet 的契合度

✅ **强烈推荐作为"参考模板"**  
✅ MIT 许可  
✅ 干净的依赖倒置、严格的层边界  
✅ Aspire 集成利于本地开发体验

---

## 6. MasaFramework

### 基本信息

- **GitHub 仓库**：<https://github.com/masastack/MASA.Framework>
- **最新版本**：1.0.0-preview.2（2025-02-13），主线持续更新至 2026-07
- **支持 .NET**：.NET 8 / 9 / 10
- **许可证**：MIT
- **作者**：MasaStack 团队（Chinese community）
- **生态**：MASA Stack 包含 Framework + Blazor + Auth + Scheduler + DCC + PM + TSC + Alert 等 20+ 仓库

### 核心组件

```
MASA.Framework
├── MASA.BuildingBlocks
│   ├── Ddd.Domain          # 领域驱动基础（Entity / AggregateRoot / DomainEvent）
│   ├── Data                # 数据抽象（IRepository / IUnitOfWork）
│   ├── Caching             # 多级缓存（Memory + Distributed）
│   ├── Dispatcher          # 进程内命令调度
│   ├── IntegrationEvents   # 跨服务事件（基于 Dapr）
│   └── IdGenerator.Snowflake  # 雪花 ID
├── MASA.Contrib
│   ├── Data.EntityFrameworkCore
│   ├── Data.Contracts
│   ├── Ddd.Domain
│   ├── Ddd.Application
│   ├── Configuration.ConfigurationApi.Dcc
│   ├── ServiceDiscovery
│   ├── Authentication
│   └── ...
```

### DDD 实现

```csharp
// 领域层
public class Order : AggregateRoot<Guid>
{
    public string OrderNo { get; private set; }
    public Address ShippingAddress { get; private set; }  // 值对象
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public void AddItem(Product product, int quantity)
    {
        if (product == null) throw new DomainException("...");
        if (quantity <= 0) throw new DomainException("...");
        // ... 业务逻辑
        AddDomainEvent(new OrderCreatedDomainEvent(Id, CalculateTotal()));
    }
}

// 仓储
public interface IOrderRepository : IRepository<Order, Guid>
{
    Task<Order> GetByOrderNoAsync(string orderNo);
}
```

### 与 Dapr 深度集成

MASA Framework 的核心差异化在于**深度集成 Dapr**（Distributed Application Runtime）：

- 通过 Dapr 实现服务调用、服务发布订阅、状态管理、分布式锁
- 自带 `MASA.Contrib.IntegrationEvents.Dapr` 模块
- 支持 Dapr 组件的可插拔配置

### 与 DDDJNet 的契合度

✅ 中文友好、MIT 许可  
✅ 与 Dapr 集成做微服务有优势  
⚠️ 生态仍处于 preview/RC 阶段，API 变动较多  
⚠️ 上手成本相对 ABP 更高（需要理解 Dapr 概念）

---

## 7. ID 生成：NUlid / NewId / UUIDv7

### 对比表

| 方案 | 类型 | 长度 | 可排序 | .NET 支持 | 许可 | 推荐场景 |
|---|---|---|---|---|---|---|
| **Guid.NewGuid()** | UUID v4 | 128 bit | ❌（完全随机） | 内置 | — | 不推荐（索引碎片） |
| **.NET 9 UUID v7** | UUID v7 | 128 bit | ✅ 时间序 | `Guid.CreateVersion7()` | — | **新项目首选** |
| **NewId**（MassTransit） | UUID v7-like | 128 bit | ✅ | 库 | MIT | 已有 MassTransit 项目 |
| **NUlid** | ULID | 128 bit | ✅ | 库 | MIT | 跨语言系统（与 JavaScript/Go 兼容） |
| **SeqId / yitter** | Snowflake 变体 | 64 / 128 bit | ✅ | 库 | MIT | 短 ID、单机高性能 |
| **Medo.Uuid7** | UUID v7 | 128 bit | ✅ | 库 | MIT | 跨平台、AOT 友好 |

### 推荐：.NET 9 `Guid.CreateVersion7()`

**为什么 UUID v7 是 DDD 实体 ID 的最佳选择？**

```
UUID v7 布局（128 bit）：
┌──────────────────────────────┬──────────┬─────────────────┐
│  Unix Timestamp (48 bit)     │ Ver(4b)  │  Random (74b)   │
│  ms 精度                     │ +Var(2b) │                 │
└──────────────────────────────┴──────────┴─────────────────┘
  ↑ 高位（最重要的位）                中间        末尾
```

**优势**：
1. **时间有序** → 数据库 B-Tree 索引顺序写入，避免 Page Split
2. **128 bit 全球唯一** → 分布式系统无需协调
3. **客户端可生成** → 无需往返数据库获取 ID
4. **原生 .NET 9 支持** → `Guid.CreateVersion7()`，零依赖

**DDD 集成示例**：
```csharp
public abstract class Entity<TKey>
{
    protected Entity() { Id = default!; }
    protected Entity(TKey id) { Id = id; }
    public TKey Id { get; protected set; }
}

public abstract class AggregateRootGuid : Entity<Guid>
{
    public AggregateRootGuid() => Id = Guid.CreateVersion7();  // v7!
    public AggregateRootGuid(Guid id) => Id = id;
}
```

### NUlid vs NewId

- **NUlid**：基于 ULID 规范（Crockford Base32），字符串可读（`01ARZ3NDEKTSV4RRFFQ69G5FAV`），与 JavaScript/Go 互操作
- **NewId**：MassTransit 作者 Chris Patterson 设计，UUID v7-like，GUID 类型，性能极高（每秒数百万）

### 与 DDDJNet 的契合度

✅ **强烈推荐 UUID v7** 作为聚合根主键  
✅ DDDJNet 应在领域基类默认启用

---

## 8. 对象映射：Mapster / AutoMapper / Mapperly

### 性能基准（2026 年最新 Benchmark）

| 映射器 | 延迟 (ns) | 分配内存 (B) | 性能评级 | 实现方式 |
|---|---|---|---|---|
| **Mapperly** | **45–338** | **920 B** | ⭐⭐⭐⭐⭐ | **Source Generator（编译时）** |
| **Mapster (Source-Gen)** | ~120 | 1,904 B | ⭐⭐⭐⭐ | 源生成或运行时 |
| **Mapsicle** | ~150 | 1,000 B | ⭐⭐⭐⭐ | 运行时 + 缓存 |
| **Mapster (Runtime)** | ~562 | 1,904 B | ⭐⭐⭐ | 表达式树 + 运行时编译 |
| **手动映射** | 529 | 1,160 B | ⭐⭐ | 纯手写 |
| **AutoMapper** | 1,203 | 1,904 B | ⭐ | **反射 + 表达式树** |

### 关键对比

#### AutoMapper

- **历史地位**：.NET 生态中事实标准，**GitHub Star ~9.8K**
- **现状**（2025-07 起）：v15.0 切换至 RPL 1.5 / 商业双许可
  - 年收入 < $5M 的公司可免费使用
  - 标准版 $1,000/月起，团队规模计费
- **缺点**：反射带来运行时开销，启动慢

#### Mapster

- **特点**：高性能、零侵入、零配置（按名称映射）
- **支持**：Source Generator（`[AdaptTo]`、`[GenerateMapper]`） + 运行时编译
- **许可**：MIT / Apache-2.0（**永久免费**）
- **集成度**：在 Furion、ABP v8、DDD 社区广泛使用

#### Mapperly

- **特点**：纯 Source Generator，**零运行时反射**、**AOT 友好**、**Trimming 安全**
- **性能**：与手写映射接近（45–338 ns）
- **许可**：MIT（**永久免费**）
- **已被 ABP v9+ 默认集成**

```csharp
[Mapper]
public partial class OrderMapper
{
    public partial OrderDto ToDto(Order order);
    
    [MapProperty(nameof(Order.Customer.Name), nameof(OrderDto.CustomerName))]
    public partial OrderDto ToDtoWithCustomer(Order order);
}
```

### 推荐

✅ **Mapperly**（性能、AoT、未来趋势）  
✅ 备选 **Mapster**（灵活、配置简单、已有项目兼容）  
❌ 新项目不推荐 **AutoMapper v15+**（商业许可、反射性能问题）

---

## 9. 命令 / 查询 / 事件：MediatR / MassTransit / Brighter / Wolverine

### 2024–2026 生态巨变

**2025-04-02**：Jimmy Bogard 宣布 AutoMapper 与 MediatR 商业化计划  
**2025-07-02**：MediatR v13.0 / AutoMapper v15.0 正式发布，RPL 1.5 许可生效  
**2025-08+**：社区大规模迁移至 Wolverine、Mediant、Requestum、Mapperly

### 详细对比

| 维度 | MediatR v12 | MediatR v13+ | MassTransit | Brighter | Wolverine |
|---|---|---|---|---|---|
| **In-process dispatch** | ✅ | ✅ | ✅ | ✅ | ✅ |
| **外部消息总线** | ❌ | ❌ | ✅ | ✅ | ✅ |
| **Saga 状态机** | ❌ | ❌ | ✅（Automatonymous） | ⚠️ 有限 | ✅（内建） |
| **Outbox 模式** | ❌ | ❌ | ✅（In-Memory + Transactional） | ✅ | ✅（**默认内建**） |
| **Broker 支持** | ❌ | ❌ | RabbitMQ/Kafka/SQS/... | RabbitMQ/Kafka/SNS/... | RabbitMQ/Kafka/SQS/ASB/... |
| **调度 / 延迟消息** | ❌ | ❌ | ✅ | ⚠️ 弱 | ✅ |
| **Handler 范式** | 接口 `IRequestHandler<,>` | 同 v12 | 接口 `IConsumer<>` | 抽象基类 `RequestHandler<>` | **约定式（无接口）** |
| **性能** | 中（反射） | 同 v12 | 中 | 中 | **极高（Source Generator + 编译时生成）** |
| **测试性** | 需 mock | 需 mock | 需 mock | 需 mock | **纯函数优先** |
| **许可** | MIT | **RPL 1.5 / 商业** | Apache-2.0 | MIT | **MIT** |
| **学习曲线** | 低 | 低 | 中 | 中 | 中-高 |

### Wolverine 详解（推荐）

**作者**：Jeremy Miller（JasperFx Software，结构化日志库 Serilog 作者）  
**GitHub Star**：~2,100（截至 2026）  
**核心设计**：**约定优于配置** + **运行时代码生成**

```csharp
// 命令
public record CreateOrder(Guid CustomerId, decimal Amount) : ICommand<Order>;

// Handler（无需实现接口）
public class OrderHandler
{
    public static async Task<OrderCreated> Handle(
        CreateOrder cmd,
        IDocumentSession session,  // 依赖直接通过方法参数注入
        IMessageBus bus,
        CancellationToken ct)
    {
        var order = new Order(cmd.CustomerId, cmd.Amount);
        session.Store(order);
        await session.SaveChangesAsync(ct);  // 自动 Outbox 集成
        return new OrderCreated(order.Id);  // 级联事件
    }
}
```

**Wolverine 核心优势**：

1. **统一 in-process + distributed messaging**：一套 API 同时支持进程内命令和外部消息（RabbitMQ/Kafka/SQS/ASB）
2. **内置 Transactional Outbox**：与 EF Core 深度集成，数据库写入与消息发布原子化
3. **原生 Saga 状态机**：`IState` + 状态转换方法
4. **方法参数注入**：依赖无需构造函数注入
5. **Type-safe Middleware**：编译时类型检查
6. **性能**：30 ns/调用（vs MediatR 2100 ns/调用，**~70x** 提升）

### MassTransit 详解

- **特长**：企业级消息总线，完整的 Broker 抽象
- **关键功能**：
  - Saga 状态机（Automatonymous）：DSL 方式定义状态转换
  - In-Memory Outbox：消息处理与数据库写入事务一致性
  - Transactional Outbox：基于 EF Core 的标准 outbox 模式
  - Routing Slip：分布式事务编排
  - 死信队列 / 重试 / 熔断
- **许可**：Apache-2.0
- **.NET 9 Saga 测试**（截至 2025-08）：社区反馈 Saga 状态机有 BehaviourContext 类型检查 bug（issue #6070），需升级到最新 v8

### Brighter 详解

- **作者**：Paramore 团队（英国）
- **设计**：Command Dispatcher + Task Queue 模式
- **许可**：MIT
- **核心特性**：
  - `RequestHandler<T>` 抽象基类（pipeline 方式）
  - 多 Broker 支持：RabbitMQ、AWS SNS+SQS、Kafka、Redis
  - Service Activator：消费端框架
  - OpenTelemetry 集成
- **CQRS 完整闭环**：Brighter 处理 Commands，**Darker** 处理 Queries

### MediatR v12 仍可用（最后 MIT 版本）

如确需用 MediatR 而不想被商业化困扰，可锁定 v12.x（**2024 年发布的最后一版 MIT 协议**）。

### 推荐

✅ **首选 Wolverine**：MIT 许可、统一 in-process + distributed、outbox 内建、Saga 内建、性能卓越  
✅ **备选 MassTransit**：成熟、企业级、文档全  
✅ **备选 Brighter**：MIT、面向 DDD（ports & adapters）  
❌ **新项目避免 MediatR v13+ / AutoMapper v15+**（RPL 1.5 风险）

---

## 10. 事件溯源：Marten / EventStoreDB (KurrentDB)

### Marten（JasperFx）

- **GitHub 仓库**：<https://github.com/JasperFx/marten>
- **最新版本**：v8.16.x（2026 持续更新，主分支 master）
- **支持 .NET**：.NET 8 / 9 / 10
- **GitHub Star**：~2,800+
- **许可**：MIT
- **存储后端**：**PostgreSQL**（利用 `jsonb` 与 PL/pgSQL）

**核心特性**：

1. **Document DB + Event Store 双重身份**
   - 既可以当文档数据库用（`IDocumentSession.Store(obj)`）
   - 也可以当 Event Store 用（`session.Events.StartStream<Order>(id, event1, event2)`）

2. **Inline / Async / Live Projections**：
   - Inline Projection：事务内构建读模型
   - Async Projection：后台进程、最终一致
   - Live Projection：实时从事件流计算（不存储读模型）

3. **Snapshot**：可配置快照策略

4. **内置 Saga**（与 Wolverine 协同）

5. **集成 .NET Aspire**

```csharp
// 事件溯源示例
session.Events.StartStream<Order>(
    orderId,
    new OrderPlaced(orderId, customerId, amount),
    new OrderConfirmed(orderId, time));

// 加载并重放
var stream = await session.Events.FetchStreamAsync(orderId);
var order = stream.Aggregate().ShouldBeOfType<Order>();
```

### KurrentDB（原 EventStoreDB）

- **GitHub 仓库**：<https://github.com/kurrent-io/KurrentDB>
- **客户端**：<https://github.com/kurrent-io/KurrentDB-Client-Dotnet>
- **最新版本**：oss-v24.10 / v25.x（2024 起品牌更名为 Kurrent）
- **许可**：Business Source License 1.1（**非开源**，但部分版本可免费用）
- **存储后端**：自研 Kurrent 引擎（基于 gRPC）

**核心特性**：

1. **原生事件流（Streams）**：强 schema 校验
2. **强一致性 + 集群化**：Raft 协议
3. **多语言协议**：gRPC（多语言客户端）
4. **Projection Subsystem**：内置读模型构建
5. **商业化路径**：2024 年起，Kurrent Inc. 提供完整商业产品

### 对比

| 维度 | Marten | KurrentDB |
|---|---|---|
| **基础设施依赖** | PostgreSQL | 自建 Kurrent 集群 |
| **学习曲线** | 低（复用 EF Core 知识） | 中-高（专用 API） |
| **许可** | **MIT** | **BSL 1.1**（部分功能收费） |
| **CQRS + ES 集成** | 与 Wolverine 协同 | 独立完整 |
| **运维成本** | 低（PG 已是常态） | 中（专门运维） |
| **推荐** | **绝大多数项目** | 超大规模 / 商业级 |

### 推荐

✅ **首选 Marten**：MIT、与 Wolverine 集成、与 PostgreSQL 共存、降维落地  
⚠️ **KurrentDB 适合大型商业项目**（非 DDDJNet 目标）

---

## 11. 综合对比与选型矩阵

### DDD 全家桶框架对比

| 框架 | 起源 | 严格 DDD | 模块化 | 多租户 | 微服务 | 商业化风险 | 中文友好 |
|---|---|---|---|---|---|---|---|
| **ABP Framework** | 土耳其 | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐ | 中（高级模块商业） | ⚠️ |
| **Furion** | 中国 | ⭐⭐ | ⭐⭐⭐ | ⭐⭐⭐ | ⭐⭐ | 无（Apache-2.0） | ⭐⭐⭐⭐⭐ |
| **MasaFramework** | 中国 | ⭐⭐⭐⭐ | ⭐⭐⭐ | ⭐⭐ | ⭐⭐⭐⭐ | 无（MIT） | ⭐⭐⭐⭐⭐ |
| **CleanArchitecture** | 澳大利亚 | ⭐⭐⭐⭐（参考） | ⭐⭐ | ⭐⭐ | ⭐⭐ | 无（MIT） | ⚠️ |
| **.NET Aspire** | 微软 | N/A（编排） | ⭐⭐⭐ | N/A | ⭐⭐⭐⭐⭐ | 无（MIT） | ⚠️ |

### 消息 / CQRS 库对比

| 库 | 许可 | In-process | 外部消息 | Outbox | Saga | 推荐度 |
|---|---|---|---|---|---|---|
| **Wolverine** | MIT | ✅ | ✅ | ✅（内建） | ✅ | ⭐⭐⭐⭐⭐ |
| **MassTransit** | Apache-2.0 | ✅ | ✅ | ✅ | ✅ | ⭐⭐⭐⭐ |
| **Brighter + Darker** | MIT | ✅ | ✅ | ✅ | ⚠️ | ⭐⭐⭐⭐ |
| **MediatR v13+** | RPL 1.5 | ✅ | ❌ | ❌ | ❌ | ⭐⭐（慎用） |
| **MediatR v12** | MIT | ✅ | ❌ | ❌ | ❌ | ⭐⭐⭐（可用最后 MIT 版） |
| **Mediant** | MIT | ✅ | ❌ | ❌ | ❌ | ⭐⭐⭐（仅 in-process） |
| **Requestum** | MIT | ✅ | ❌ | ❌ | ❌ | ⭐⭐⭐（仅 in-process） |

### 辅助库对比

| 库 | 用途 | 推荐 | 备选 |
|---|---|---|---|
| **对象映射** | DTO ↔ Entity | **Mapperly** | Mapster / Mapsicle |
| **ID 生成** | 聚合根主键 | **UUID v7**（.NET 9 内置） | NewId / NUlid |
| **验证** | 命令/查询验证 | **FluentValidation** | DataAnnotations |
| **可观测性** | Trace/Metrics/Logs | **OpenTelemetry** | Serilog + Application Insights |
| **API 文档** | OpenAPI | **Scalar / Swagger** | — |
| **任务调度** | Cron jobs | **Hangfire / Quartz.NET** | Aspire BackgroundService |
| **分布式锁** | 资源互斥 | **RedLock.net** | Medallion.Threading |

---

## 12. 针对 DDDJNet 的采纳建议

### 12.1 推荐技术栈（DDDJNet v1.0）

```
DDDJNet 推荐技术栈（2026 版）
═══════════════════════════════════════════════════════
► 运行时
  .NET 10 (LTS)  / .NET 11 Preview
  
► 核心框架
  ● 进程内 / 外部消息：Wolverine（MIT）
  ● 事件溯源：Marten v8.x（MIT, PostgreSQL）
  ● 实体映射：Mapperly（MIT, Source Generator）
  ● ID 生成：.NET 9+ 内置 Guid.CreateVersion7()
  ● 验证：FluentValidation
  
► 数据访问
  ● 主数据库：PostgreSQL 16+
  ● ORM：EF Core 10
  ● 多租户：基于 TenantId 字段 + Global Query Filter
  
► 基础设施
  ● 缓存：HybridCache（.NET 9+ 内置）+ Redis
  ● 消息总线：RabbitMQ（Wolverine 内置）
  ● 任务调度：Wolverine 内置 Durability + Cron
  ● 限流：.NET 7+ 内置 Rate Limiting
  ● 可观测性：OpenTelemetry + Aspire Dashboard
  
► 应用编排
  ● 本地开发：.NET Aspire AppHost
  ● API：Minimal API（首选）/ Controllers
  ● API 文档：Scalar（OpenAPI 3.1）
  ● 实时通信：SignalR（按需）
  
► 跨切关注点
  ● 鉴权：JWT Bearer + Microsoft.AspNetCore.Authorization
  ● 多租户：自定义 ITenantProvider + Wolverine 中间件
  ● 审计日志：EF Core SaveChangesInterceptor
  ● 异常处理：IExceptionHandler（.NET 8+）
  ● 本地化：IStringLocalizer + .resx
═══════════════════════════════════════════════════════
```

### 12.2 借鉴各框架的关键设计

| 设计要素 | 来源 | 借鉴点 |
|---|---|---|
| **模块化单体** | ABP Framework | `IDDDJNetModule` + `DependsOn` 链 |
| **CQRS + 命令总线** | Wolverine | `ICommand<T>` / `IQuery<T>` 约定 |
| **聚合根基类** | ABP + MasaFramework | `AggregateRoot<Guid>` + 领域事件 |
| **仓储模式** | ABP Framework | `IRepository<T, TKey>` 通用接口 |
| **Specification** | ABP Framework | `Specification<T>` 模式 |
| **Outbox + Saga** | Wolverine / MassTransit | 内建（无需自实现） |
| **Event Sourcing** | Marten | 与 Wolverine 协同 |
| **进程内调度** | Wolverine | 高性能、约定式 |
| **Aspire 编排** | Microsoft | 本地一键启动 |
| **脚手架** | Furion | CLI 工具（`dddjnet new`） |

### 12.3 DDDJNet 架构建议

```
DDDJNet/
├── src/
│   ├── DDDJNet.Domain/                # 领域层（纯 C#，无外部依赖）
│   │   ├── SeedWork/                  # Entity, ValueObject, IAggregateRoot, IDomainEvent
│   │   ├── Orders/                    # 订单聚合
│   │   │   ├── Order.cs              # 聚合根
│   │   │   ├── OrderItem.cs          # 实体
│   │   │   ├── Address.cs            # 值对象
│   │   │   ├── Events/               # 领域事件
│   │   │   └── Specifications/       # 规约
│   │   └── Customers/
│   ├── DDDJNet.Application/           # 应用层
│   │   ├── Orders/
│   │   │   ├── Commands/             # CreateOrder, CancelOrder...
│   │   │   ├── Queries/              # GetOrderById, ListOrders...
│   │   │   ├── Handlers/             # 命令/查询处理器
│   │   │   ├── DTOs/                 # OrderDto, OrderSummaryDto...
│   │   │   ├── Validators/           # FluentValidation
│   │   │   ├── EventHandlers/        # 集成事件处理
│   │   │   └── Mappings/             # Mapperly profiles
│   │   └── Customers/
│   ├── DDDJNet.Infrastructure/        # 基础设施层
│   │   ├── Persistence/              # EF Core DbContext, Repositories
│   │   ├── Migrations/
│   │   ├── EventStore/               # Marten 配置
│   │   ├── Identity/                 # JWT, UserManager
│   │   ├── Caching/                  # HybridCache
│   │   ├── Messaging/                # Wolverine 配置（外部 Broker）
│   │   └── Outbox/                   # Outbox 实现
│   ├── DDDJNet.Web/                   # 表现层
│   │   ├── Endpoints/                # Minimal API
│   │   ├── Hubs/                     # SignalR
│   │   ├── Middleware/
│   │   └── Filters/
│   ├── DDDJNet.SharedKernel/          # 跨层共享（Result, Error, Pagination）
│   └── DDDJNet.AppHost/               # .NET Aspire 编排入口
├── tests/
│   ├── DDDJNet.Domain.UnitTests/
│   ├── DDDJNet.Application.UnitTests/
│   ├── DDDJNet.Infrastructure.IntegrationTests/
│   └── DDDJNet.ArchitectureTests/     # NetArchTest 验证依赖规则
├── templates/                         # 项目模板（dotnet new）
│   ├── DDDJNet.Empty
│   ├── DDDJNet.Microservice
│   └── DDDJNet.ModularMonolith
├── tools/
│   └── DDDJNet.CLI/                   # 脚手架工具
└── docker-compose.yml
```

### 12.4 关键决策点

#### 决策 1：是否采用 Wolverine 全面替代 MediatR？

✅ **强烈推荐采用 Wolverine**。理由：
- MIT 许可，永久无商业化风险
- 同时支持进程内 + 外部消息（**统一抽象**）
- 内建 Outbox、Saga、Scheduled Message
- 性能 ~70x 于 MediatR
- 与 Marten 协同完美（来自同一作者 Jeremy Miller）

#### 决策 2：是否引入 Marten 做事件溯源？

✅ **推荐**。理由：
- 简化了 Event Sourcing 实现（无需自研）
- 与 PostgreSQL 复用，**降低运维成本**
- 许可证友好（MIT）
- 与 Wolverine 一脉相承

#### 决策 3：是否参考 ABP 框架的模块化设计？

✅ **部分采纳**：
- `DependsOn` 模块依赖链（简化版）
- 启动模板与模块化单体支持
- 多租户、审计日志、设置管理等开箱即用
- ⚠️ **不直接依赖 ABP**（避免生态绑定过深）

#### 决策 4：是否使用 .NET Aspire？

✅ **强烈推荐**用于本地开发与编排演示：
- 一键启动整个分布式系统
- 集成 Dashboard 看 Trace / Metrics / Logs
- 生产可通过 `azd` 部署到 Azure / K8s

#### 决策 5：如何处理 .NET 9 UUIDv7 与现有系统的兼容性？

✅ **新项目统一用 `Guid.CreateVersion7()`**；已有项目可平滑迁移（v7 仍是有效 UUID）。

### 12.5 路线图建议

| 阶段 | 里程碑 | 关键交付 |
|---|---|---|
| **v0.1** (1–2 月) | 核心脚手架 | Domain 基类、Wolverine、Mapperly、UUID v7、Aspire |
| **v0.3** (3–4 月) | DDD 全套 | Aggregate、Specification、Domain Event、FluentValidation |
| **v0.5** (5–6 月) | 基础设施 | EF Core、Marten（可选）、Outbox、Cache、Multi-Tenant |
| **v0.7** (7–8 月) | 微服务支持 | 模块化单体、Saga、Distributed Tracing、Health Check |
| **v0.9** (9–10 月) | 模板 + 文档 | `dotnet new` 模板、完整文档、Sample 项目 |
| **v1.0** (12 月) | 稳定版 | GA、与 ABP / Furion / CleanArch 的对比基准 |

---

## 13. 参考资料

### 官方仓库

- Furion Gitee: <https://gitee.com/dotnetchina/Furion>
- Furion GitHub: <https://github.com/MonkSoul/Furion>
- ABP Framework: <https://github.com/abpframework/abp>
- eShopOnContainers: <https://github.com/dotnet-architecture/eShopOnContainers>
- .NET eShop: <https://github.com/dotnet/eShop>
- CleanArchitecture: <https://github.com/jasontaylordev/CleanArchitecture>
- MasaFramework: <https://github.com/masastack/MASA.Framework>
- MasaStack: <https://masastack.github.io/MASA.Stack/>
- Wolverine: <https://wolverinefx.io> / <https://github.com/jasperfx/wolverine>
- Marten: <https://github.com/JasperFx/marten>
- KurrentDB: <https://github.com/kurrent-io/KurrentDB>
- MassTransit: <https://github.com/MassTransit/MassTransit>
- Brighter: <https://github.com/BrighterCommand/Brighter>
- MediatR: <https://github.com/LuckyPennySoftware/MediatR>
- AutoMapper: <https://github.com/LuckyPennySoftware/AutoMapper>
- Mapster: <https://github.com/MapsterMapper/Mapster>
- Mapperly: <https://github.com/riok/mapperly>
- Medo.Uuid7: <https://github.com/medo64/Medo.Uuid7>
- NewId: <https://github.com/phatboyg/NewId>
- NUlid: <https://github.com/RobThree/NUlid>

### 文档与博客

- .NET Aspire: <https://learn.microsoft.com/dotnet/aspire/>
- Microsoft Architecture Guides: <https://learn.microsoft.com/dotnet/architecture/>
- Wolverine Migration Guide: <https://wolverinefx.io/guide/migrating-to-wolverine>
- Marten Event Store: <https://martendb.io/events/>
- ABP Documentation: <https://abp.io/docs/latest>
- MediatR 商业化公告: <https://www.jimmybogard.com/automapper-and-mediatr-commercial-editions-launch-today/>

### 关键文章（2025–2026）

- MediatR vs Wolverine vs Brighter in 2026: <https://codingdroplets.com/mediatr-vs-wolverine-vs-brighter-in-net-which-mediator-should-your-team-use-in-2026>
- UUID v7 in .NET 9: <https://10xdev.blog/stop-using-guid-newguid-net-9-uuid-v7>
- Distributed ID Generation at Scale (Snowflake / ULID): <https://developersvoice.com/blog/practical-design/instagram-style-dotnet-id-system-outline/>
- AutoMapper vs Mapster vs Mapperly Benchmark: <https://github.com/codingdroplets/dotnet-object-mapper-benchmark>
- .NET Aspire: Charting the Future of Cloud-Native Development: <https://developersvoice.com/blog/cloud-design-patterns/dotnet-aspire-cloud-native/>

---

**报告结束**。本报告基于 2024–2026 年的开源生态调研，所有推荐均倾向于 **MIT 永久许可 + 长期可维护** 的项目，以降低 DDDJNet 的商业化风险。
