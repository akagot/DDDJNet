# 主流 .NET DDD 开源框架深度对比与 DDDJNet 改进建议（2026 版）

> **调研日期**：2026-08-08
> **目标项目**：[DDDJNet](https://github.com/dddjnet/dddjnet) — 基于 .NET 10 的领域驱动设计服务端框架
> **覆盖项目**（8 个）：**ABP Framework**、**eShopOnContainers / eShopOnAspire**、**Clean Architecture Template by Jason Taylor**、**Ardalis CleanArchitecture**、**Vertical Slice Architecture by Jimmy Bogard**、**Wolverine**、**.NET Aspire**、**Carter**
> **回答问题**：15 个核心战术 / 架构问题
> **交付物**：18 条针对 DDDJNet 的可执行改进建议 + 5 阶段实施路线图

---

## 目录

1. [调研项目概览](#1-调研项目概览)
2. [关键模式对比（15 问速查表）](#2-关键模式对比15-问速查表)
3. [15 个核心问题详解](#3-15-个核心问题详解)
4. [DDDJNet 当前实现 vs 业界基线差距分析](#4-dddjnet-当前实现-vs-业界基线差距分析)
5. [针对 DDDJNet 的 18 条具体改进建议（按优先级）](#5-针对-dddjnet-的-18-条具体改进建议按优先级)
6. [实施路线图（5 阶段）](#6-实施路线图5-阶段)
7. [附录：参考链接](#7-附录参考链接)

---

## 1. 调研项目概览

| # | 项目 | 类别 | 维护者 | 许可证 | 适用场景 | 2026 状态 |
|---|---|---|---|---|---|---|
| 1 | **ABP Framework** | 全家桶 DDD 框架 | Volosoft | 商业 / ABP Community MIT | 大型企业 / 模块化单体 | v9.x，主推 ABP Studio（IDE） |
| 2 | **eShopOnContainers** | 微服务参考实现 | .NET 团队 | MIT | 微服务 / 容器编排 | 已演进为 **eShopOnAspire**（9.x） |
| 3 | **Clean Architecture Template** | DDD 教学模板 | Jason Taylor（iDesign） | MIT | 中小项目 / 学习 | 持续维护，明星 ~16k |
| 4 | **Ardalis CleanArchitecture** | DDD 实战模板 | Steve Smith（Ardalis） | MIT | 中型项目 / 教学 | 配套 Specification / Guard / Result 库 |
| 5 | **Vertical Slice Architecture** | VSA 示例 | Jimmy Bogard | MIT | 特性团队 / 长期演进 | 仓库示例，新项目首选结构 |
| 6 | **Wolverine** | Mediator + Outbox + Saga | Jeremy Miller（JasperFx） | **MIT**（永久免费） | 高性能 CQRS、消息总线 | v5.x，2026 主线方向 |
| 7 | **.NET Aspire** | 云原生编排 + 可观测性 | Microsoft | MIT | 微服务 / 云原生 / 本地联调 | **GA**，Microsoft 一等公民 |
| 8 | **Carter** | Minimal API 模块化 | CarterCommunity | MIT | 纯 API 项目 / 不想用 MVC | 仍在维护（2.4k ★） |

> **关键背景**：2025 年 7 月 **MediatR v13 与 AutoMapper v15 商业化**（RPL 1.5）后，**Wolverine**、**Carter**、**Mapperly**、**Ardalis.Specification**、**Ardalis.Result** 等 MIT 库显著获益，本报告据此重新校准选型矩阵。

---

## 2. 关键模式对比（15 问速查表）

| # | 模式 / 能力 | ABP | eShopOnAspire | CleanArch (Taylor) | Ardalis CleanArch | VSA (Bogard) | Wolverine | Aspire | Carter | DDDJNet 当前 |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 领域层零依赖 | ✅ 强约束 | ⚠️ 弱 | ✅ 模板自带 | ✅ 强约束 | ⚠️ 不分层 | ✅ Handler 纯函数 | N/A | N/A | ✅ NetArchTest 强约束 |
| 2 | AggregateRoot / Entity / ValueObject 基类 | ✅ `AggregateRoot` 基类 | ⚠️ 仅示例 | ✅ `Entity<T>` + `ValueObject` | ✅ Ardalis.Specification 同源 | ❌ 不强制 | N/A | N/A | N/A | ✅ 自研精简基类 |
| 3 | CQRS（命令/查询分离） | ✅ `IApplicationService` + MediatR | ✅ 显式 `Command/QueryHandler` | ✅ MediatR | ✅ MediatR | ✅ MediatR | ✅ **自家总线** | ❌ 不涉及 | ❌ 不涉及 | ✅ MediatR + 3 管道 Behavior |
| 4 | Outbox Pattern | ✅ 内置（`AbpEventBusBox`） | ✅ `IntegrationEventLogService` | ❌ 无 | ❌ 无 | ❌ 无 | ✅ **内置 EF Core Outbox** | ❌ 不涉及 | ❌ 不涉及 | ✅ 自研 `OutboxProcessor` + `OutboxSaveChangesInterceptor` |
| 5 | Specification Pattern | ✅ 仿 Ardalis | ⚠️ 偶有 | ❌ | ✅ **ardalis/Specification 9.x** | ❌ 不使用 | ❌ | N/A | N/A | ✅ 自研 `Specification<T>` + And/Or/Not |
| 6 | 强类型 Id | ✅ `Guid / int` + 转换器 | ⚠️ 裸 Guid | ⚠️ 部分 | ✅ 配套 StronglyTypedId | ❌ | ✅ 自定义 | ❌ | ❌ | ✅ **`IStronglyTypedId<TSelf>` + UUIDv7** |
| 7 | Result Pattern | ✅ `Result<T>` | ⚠️ 例外 | ❌ 异常 | ✅ **Ardalis.Result** | ❌ | ✅ `IResult` 链式 | N/A | N/A | ✅ **`Result<T>` + `Maybe<T>` + Error 分类** |
| 8 | 架构测试 | ✅ `AbpArchitectureTests` | ⚠️ 文档约定 | ⚠️ 仅有建议 | ✅ NetArchTest 范例 | ❌ | N/A | N/A | N/A | ✅ NetArchTest 7 条规则 |
| 9 | 可观测性 | ✅ ABP Logging + Audit | ✅ OTel + Seq / Grafana | ⚠️ Serilog 建议 | ⚠️ 最小 | ⚠️ 最小 | ✅ OTel + 仪表盘 | ✅ **AppHost + ServiceDefaults** | ❌ | ✅ `DDDJNetTelemetry` + `ServiceDefaults` |
| 10 | 缓存策略 | ✅ Redis / Memory | ✅ Redis | ❌ 模板无 | ❌ | ❌ | ❌ 不涉及 | ❌ | ⚠️ 文档建议 | ⚠️ **`CachedEndpointFilter` (IMemoryCache 演示级)** |
| 11 | 限流 | ✅ 拦截器 | ⚠️ 例外 | ❌ | ❌ | ❌ | ❌ | ❌ | ⚠️ 文档示例 | ✅ `RateLimitingExtensions`（3 档策略） |
| 12 | 多租户 | ✅ **First-class**（行级 / 库级 / 混合） | ❌ 不涉及 | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ⚠️ **`IMultiTenant` 标记接口 + `AsyncLocalTenantContext`，未与 EF 集成** |
| 13 | 并发控制 | ✅ 乐观锁 | ✅ `RowVersion` | ⚠️ 文档建议 | ✅ `AggregateRoot` 携带 RowVersion | ❌ | ✅ Marten 内置乐观并发 | N/A | N/A | ✅ `ConcurrencyExtensions` + `RowVersion` 工具 |
| 14 | 软删除 | ✅ `ISoftDelete` + 全局过滤器 | ⚠️ 部分 | ❌ | ⚠️ 可选 | ❌ | ⚠️ | N/A | N/A | ✅ `ISoftDeletable` + `SoftDeleteExtensions` |
| 15 | API 版本控制 | ✅ UrlSegment + Header | ✅ URL 段 | ❌ | ⚠️ 例外 | ❌ | N/A | N/A | ⚠️ 文档建议 | ✅ `Asp.Versioning`（URL 段） |
| 16 | API 文档（额外） | ✅ Swagger + ABP Studio | ✅ Swagger | ✅ Swagger | ✅ Swagger | ✅ Swagger | N/A | ✅ 集成 | ✅ Scalar/Swagger | ✅ **Scalar**（已替换 Swagger UI） |

> **图例**：✅ 完善 ｜ ⚠️ 部分 / 可选 ｜ ❌ 不涉及或未提供

---

## 3. 15 个核心问题详解

### Q1. 这些项目如何实现领域层零依赖？它们怎么定义 AggregateRoot / Entity / ValueObject？

| 项目 | AggregateRoot | Entity | ValueObject | 零依赖策略 |
|---|---|---|---|---|
| **ABP** | `AggregateRoot<TKey>` 继承 `Entity<TKey>`，实现 `IGeneratesDomainEvents`、`IHasConcurrencyStamp` | `Entity<TKey>` 携带主键 + 领域事件 | `ValueObject` 抽象类 + `GetAtomicValues()` | 整个 `Volo.Abp.Domain` 仅依赖 `JetBrains.Annotations`；EF / Mongo 扩展在 `Domain.*` 单独包 |
| **eShopOnAspire** | 示例中 `BuyerAggregate`、`OrderAggregate` | `Entity` 基类 | `ValueObject` 抽象类 | 领域层 `Domain/SeedWork` 无任何 ORM 引用；EF 配置在 `Infrastructure` |
| **CleanArch (Taylor)** | 模板用 `BaseEntity`（仅 Id） + `AuditableEntity` | `BaseEntity` | `ValueObject` 抽象类 | Domain 引用 FluentValidation（建议移除） |
| **Ardalis CleanArch** | `AggregateRoot` 直接来自 **Ardalis.Specification**（同时承载领域事件） | `EntityBase` / `Entity<T>` | `ValueObject` | Domain 只用 .NET BCL + System.Linq.Expressions |
| **Vertical Slice (Bogard)** | ❌ 不分 AggregateRoot / Entity 边界 | ❌ 不用基类 | ❌ | 每个 Feature Slice 自闭环，结构不强制 |
| **Wolverine** | N/A（消息无聚合） | N/A | N/A | Handler 即函数，不强加 DDD 形式 |
| **DDDJNet** | ✅ `AggregateRoot<TId> : Entity<TId>, IAggregateRoot`，带 `List<IDomainEvent>` | ✅ `Entity<TId>`（带相等性） | ✅ `ValueObject`（基于 `GetEqualityComponents()`） | ✅ 架构测试强制：Domain 不能引用 EF / AspNetCore / Hosting |

**结论**：DDDJNet 已做到 **ABP 级** 严格度，但可借鉴：
- **ABP** 的 `IHasConcurrencyStamp`、`IHasExtraProperties` 字典扩展；
- **Ardalis** 的 `AggregateRoot` 同时支持领域事件 + Specification。

---

### Q2. CQRS 是怎么实现的？DDDJNet 是否应该替换 MediatR？

| 框架 | 实现方式 | 备注 |
|---|---|---|
| ABP | `IApplicationService` + MediatR | v9 主推原生 `IRequestHandler` |
| eShopOnAspire | 显式 `CreateOrderCommand` / `GetOrderQuery` + Handler | 命令查询分离清晰 |
| Ardalis / CleanArch (Taylor) | MediatR | RPL 1.5 风险 ⚠️ |
| VSA (Bogard) | MediatR | 同上 ⚠️ |
| **Wolverine** | **约定式 Handler**（无接口）+ 编译期代码生成 | MIT、Outbox 内置、70× 性能 |
| **DDDJNet** | **MediatR + 3 Behavior（异常 / 日志 / 校验）** | 需评估 RPL 1.5 风险 |

**关键事实**：MediatR v13+（2025-07 起）使用 **RPL 1.5**，营收 ≥ 5M USD 公司需付费。
- **DDDJNet 建议**：保留 MediatR 作为兼容层，**提供 Wolverine 适配器**作为可选后端（`Microsoft.Extensions.DependencyInjection` 抽象可热替换）。

---

### Q3. Outbox Pattern 的最佳实现

| 框架 | Outbox 实现 | 关键能力 |
|---|---|---|
| **ABP** | `AbpEventBusBox<T>` + 实体 `OutboxMessage` | 集成 ABP EventBus，发送失败重试 |
| **eShopOnAspire** | `IntegrationEventLogService` + `IPublisher` | 与 EF Core 同事务，EF `SaveChanges` 后异步发到 Service Bus |
| **CAP**（.NET 圈最流行） | `CAP` NuGet 包 + `IStorage` 多 DB 适配 | 完整 Dashboard，最常用 |
| **MassTransit** | `EntityFrameworkOutbox<T>` | 事务感知 + Saga |
| **Wolverine** | **`UseEntityFrameworkCoreTransactions()`** | 一次配置，覆盖 Mediator + External Bus |
| **Brighter** | `IAmAnOutbox` + 多 DB 适配 | Paramore 团队作品 |
| **DDDJNet** | ✅ 自研 `OutboxProcessor`（HostedService） + `OutboxSaveChangesInterceptor` | 指数退避、最大重试、Prometheus 指标 |

**DDDJNet 优势**：
- 已经用 `SELECT ... FOR UPDATE SKIP LOCKED` 防多实例冲突；
- 已含 `Meter / Counter / ActivitySource`；
- 内置死信（`RetryCount >= MaxRetries`）。

**可补强点**：
- 增加 **消息优先级 / 延迟投递**（参考 Wolverine `ScheduleAsync`）；
- 引入 **Inbox Pattern**（消费端幂等），`processed_messages` 表；
- 抽离 `IOutboxStore` 接口，支持 CAP / MassTransit / NServiceBus 适配器。

---

### Q4. Specification Pattern：何时用？怎么和 EF Core 结合？

| 框架 | 实现 | 是否可组合 |
|---|---|---|
| **Ardalis.Specification 9.x** | `Specification<T>` + `Evaluator` | ❌（官方明确不实现 AND/OR/NOT，避免 in-memory 评估开销） |
| **DDDJNet** | ✅ `Specification<T>` + `And/Or/Not` + `SpecificationEvaluator` | ✅ 已实现 |
| **ABP** | `Specification` 抽象 | ⚠️ |
| **eShopOnAspire** | 不用 Specification，直接 EF `Where` | N/A |

**DDDJNet 优势**：已超过 Ardalis 提供**可组合 Specification**。
**潜在问题**：`Expression.Invoke` 包装在某些 EF 版本不能翻译为 SQL。**建议**：增加 `QueryableExtensions.ApplySpecification` 单元测试覆盖 PostgreSQL、SQL Server 翻译；或参考 EF Core Power Tools 团队做法，**为 And/Or 生成新参数表达式**（ExpressionVisitor 替换）。

---

### Q5. 强类型 Id：DDDJNet UUIDv7 方案是否最优？

| 方案 | 项目 | 评价 |
|---|---|---|
| 裸 `Guid` v4 | eShopOnAspire、CleanArch 模板 | B-Tree 页分裂，索引碎片严重 ❌ |
| `int / long` 自增 | ABP（可配）、Ardalis | 简单但暴露业务量 ⚠️ |
| **UUIDv7（.NET 9 内置）** | **DDDJNet** | **时间有序 + 64-bit 随机，B-Tree 友好 ✅** |
| `Snowflake` | 国内项目（美团 / 滴滴风格） | 需自建 worker |
| `ULID` | 跨语言场景 | 字符串表达 |
| Vogen | Ardalis 近期推荐 | 强类型 + Source Generator 友好 |

**DDDJNet 评价**：✅ **已采用业界最优**。可继续：
- 引入 `Vogen` 替代手写 `IStronglyTypedId<TSelf>`，可生成 `ToString()` / JSON converter；
- 增加 EF Core `ValueConverter` 自动批量化注册（`StronglyTypedId.ConfigureConventions(modelBuilder)`）。

---

### Q6. Result Pattern / Maybe Pattern：DDDJNet 实现质量如何？

| 库 | 设计 |
|---|---|
| **CSharpFunctionalExtensions** | `Result<T, E>` + `Maybe<T>`，链式 `Bind/Map/Tap` |
| **Ardalis.Result** | 单一 `Result<T>`，含 `Status` 枚举 |
| **ErrorOr** | 错误是 `IError` 接口，支持列表合并 |
| **DDDJNet** | ✅ `Result` + `Result<T>` + `Error`（含 `Type` 枚举） + `Maybe<T>` |

**优势**：
- `Error.Type`（NotFound/Conflict/Validation/Unauthorized/Forbidden）直接对应 HTTP 状态码；
- `Map / Bind / Match` 完整 Monad API。

**可补强**：
- 引入 **RFC 7807 ProblemDetails** 自动转换（`Error → ProblemDetails`）；
- 引入 **ErrorOr** 风格的 `IError[]` 支持多错误聚合（业务校验常常不止一条）。

---

### Q7. 架构测试：业界怎么做？DDDJNet 怎么加强？

| 项目 | 工具 | 规则数 |
|---|---|---|
| ABP | 自研 + `NetArchTest` | 30+ 条 |
| Ardalis CleanArch | NetArchTest | 8 条 |
| DDDJNet | NetArchTest | 7 条 |

**建议新增规则**（10 条）：
1. `Application` 只能引用 `Domain` + `Shared`（已做）
2. `Infrastructure` 不能引用 `Api`（已做，可强化为不允许 `Microsoft.AspNetCore.*`）
3. **Handler 必须在 `Application` 命名空间下以 `Handler` 结尾**
4. **Command/Query 必须在 `Application` 命名空间下以 `Command/Query` 结尾**
5. **Specification 必须在 `Domain` 层且以 `Spec` 结尾**
6. **强类型 Id 必须实现 `IStronglyTypedId<TSelf>`**
7. **所有 EF Entity 配置类（`IEntityTypeConfiguration<T>`）必须在 `Infrastructure.Persistence.Configurations`**
8. **所有 `IIntegrationEventPublisher` 实现必须以 `Publisher` 结尾**
9. **所有 `BackgroundService` 必须在 `Infrastructure` 层**
10. **DDDJNet.Domain.SeedWork 以外的 Entity 不能 public setter**

---

### Q8. 可观测性：.NET 生态的最佳实践

| 框架 | 三大支柱 | 工具 |
|---|---|---|
| ABP | Logging + Audit + Metrics | Serilog + Prometheus + 自研 Audit |
| eShopOnAspire | Logging + Tracing + Metrics | OpenTelemetry + Seq / Grafana / Jaeger |
| Aspire | **AppHost + ServiceDefaults** | `AddServiceDefaults()` 一键接入 |
| **DDDJNet** | ✅ `ServiceDefaults/Extensions.cs` + `DDDJNetTelemetry` | OpenTelemetry + HealthChecks |

**DDDJNet 已做到**：
- `AddDDDJNetServiceDefaults()` 一键接入 OTel + HealthChecks；
- `OutboxProcessor` 自带 `Meter` + `ActivitySource`；
- `OpenTelemetry.Exporter.OpenTelemetryProtocol` 已配置。

**可补强**：
- 引入 **Aspire 13.x 的 `AddOpenTelemetryWithPrometheus()`** 简化配置；
- 增加 **每个领域操作的 `Activity`**，业务方法自动产生 Trace Span；
- 集成 **Grafana Tempo / SigNoz** 仪表盘 JSON 一键导入。

---

### Q9. 缓存策略：Memory vs Distributed vs Hybrid

| 框架 | 缓存 |
|---|---|
| ABP | `IDistributedCache<T>` + Memory |
| eShopOnAspire | `IDistributedCache` + Redis |
| VSA / Wolverine | 不涉及 |
| **DDDJNet** | ⚠️ 仅有 `IMemoryCache` 演示 |

**建议（.NET 9+ HybridCache）**：
- 引入 **`Microsoft.Extensions.Caching.Hybrid`**（.NET 9 内置）；
- L1 = `IMemoryCache`（进程内，< 1ms），L2 = Redis（分布式，5~20ms）；
- 自动防止 **Cache Stampede**（雪崩）；
- `CachedEndpointFilter` 升级为 `HybridCache.GetOrCreateAsync()`。

```csharp
// 目标 API
group.MapGet("/api/v1/orders", async (HybridCache cache, ISender sender, ...) =>
{
    return await cache.GetOrCreateAsync(
        $"orders:{page}:{size}",
        async ct => await sender.Send(new GetOrdersQuery(page, size), ct),
        new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(5) });
});
```

---

### Q10. 限流：DDDJNet 已经实现，还差什么？

| 策略 | DDDJNet 当前 | 业界 |
|---|---|---|
| 固定窗口 | ✅ `Write` 策略 | ✅ |
| 令牌桶 | ✅ `Global` 策略 | ✅ |
| 滑动窗口 | ❌ | ✅ ABP / Aspire |
| **分布式限流**（Redis） | ❌ | ✅ `RedisRateLimiting` |
| 租户级限流 | ❌ | ✅ ABP |
| OpenTelemetry 指标 | ❌ | ✅ |

**建议**：
- 引入 **`Microsoft.AspNetCore.RateLimiting` + `RedisRateLimiting.AspNetCore`**；
- 增加 `Meter` 暴露 429 计数；
- 限流维度扩展为 `tenant + user + ip` 三元组。

---

### Q11. 多租户：DDDJNet 仅有标记，需要如何深化？

| 框架 | 多租户方案 |
|---|---|
| **ABP** | **第一公民**：`IMultiTenant` + `ITenantStore`（DB / Cache / Http） + 全局 QueryFilter + 拦截器 |
| Finbuckle | 独立库，3 万 ★，与 EF Core 深度集成 |
| DDDJNet | ⚠️ 仅 `IMultiTenant` 接口 + `AsyncLocalTenantContext` |

**落地清单**：
1. `ITenantStore`（从 Header / JWT claim / 域名解析）；
2. EF Core 全局 QueryFilter：`builder.Entity<Order>().HasQueryFilter(o => o.TenantId == _currentTenantId)`；
3. SaveChanges 拦截器：自动写 `TenantId`；
4. Schema-per-tenant 选项（PostgreSQL `SET search_path`）；
5. 架构测试：`MultiTenant` 实体的 Repository 必须应用租户过滤。

---

### Q12. 并发控制：乐观 vs 悲观

| 方案 | 适用 | 项目 |
|---|---|---|
| **乐观锁**（`RowVersion` / `xmin`） | 读多写少 | ABP / eShopOnAspire / DDDJNet ✅ |
| **悲观锁**（`SELECT ... FOR UPDATE`） | 写多读少 | OutboxProcessor 已用 ✅ |
| 分布式锁（Redis / Zookeeper） | 跨服务 | ❌ |
| ETags / If-Match | HTTP API | ABP / eShop |

**DDDJNet 当前**：`ConcurrencyExtensions.ExecuteWithOptimisticConcurrency` 已实现。
**可补强**：
- 引入 **`Microsoft.EntityFrameworkCore.ConcurrencyCheck` Source Generator** 自动生成；
- 暴露 **ETag / If-Match** 头处理（`OrderEndpoints.MapPatch`）。

---

### Q13. 软删除：业界一致方案

| 方案 | 项目 |
|---|---|
| `ISoftDelete` + 全局 QueryFilter | ABP / CleanArch / **DDDJNet** ✅ |
| Temporal Table（SQL Server 2016+） | eShopOnAspire |
| Event Sourcing with Tombstone | VSA / Wolverine |

**DDDJNet 评价**：✅ 已达基线。可增加：
- `ISoftDeletable` 自动 `DeleteOnUtc` / `DeletedBy` 审计字段；
- 软删除的**批量操作**（`BulkSoftDeleteAsync`）。

---

### Q14. API 版本控制

| 策略 | 项目 |
|---|---|
| URL 段 `/api/v1/...` | **ABP / DDDJNet ✅ / eShopOnAspire** |
| Header `X-Api-Version` | ABP 可选 |
| Query String `?api-version=1.0` | ABP 可选 |
| Media Type `application/vnd.myapi.v2+json` | ⚠️ 过度工程 |

**DDDJNet 评价**：✅ 已使用 `Asp.Versioning` 的 URL 段模式（`/api/v{version:apiVersion}/orders`）。

**可补强**：
- 配置 `ApiVersion.Conventions` 自动化（按控制器 / 端点命名推断版本）；
- 引入 **API 版本弃用策略**（`Deprecated` + Sunset Header）；
- 集成到 OpenAPI 文档（已通过 `GroupNameFormat = "'v'VVV"` 完成一半）。

---

### Q15. API 文档：Scalar vs Swagger vs NSwag

| 方案 | 项目 | 优势 |
|---|---|---|
| **Swashbuckle / Swagger UI** | ABP / 经典项目 | 生态成熟 |
| **NSwag** | 强类型 C# 客户端生成 | NSwag Studio |
| **Scalar** ⭐ | **DDDJNet 已用** | 现代 UI、OpenAPI 3.1、Aspire 集成 |
| **Microsoft.AspNetCore.OpenApi**（内置） | .NET 9+ | 无 Swashbuckle 依赖 |

**DDDJNet 评价**：✅ **已使用 Scalar**（比 Swagger UI 更现代），符合 2026 趋势。

**最佳实践组合**：
```csharp
// Program.cs
builder.Services.AddOpenApi();      // 内置 OpenAPI 生成
builder.Services.AddScalarApiReference(opt => {
    opt.Title = "DDDJNet API";
    opt.Theme = ScalarTheme.DeepSpace;
});
app.MapOpenApi();                    // 暴露 /openapi/v1.json
```

**可补强**：
- 引入 **`Scalar.AspNetCore`** 的多版本切换（`/scalar/v1`、`/scalar/v2`）；
- 在 **CI 中** 用 **NSwag / Kiota** 自动生成 TypeScript / C# 客户端；
- 用 **Spectre.Console** 在 CLI 中渲染 OpenAPI 摘要。

---

## 4. DDDJNet 当前实现 vs 业界基线差距分析

| 维度 | 业界基线 | DDDJNet 现状 | 差距 | 优先级 |
|---|---|---|---|---|
| **领域层零依赖** | NetArchTest 强约束 | ✅ 7 条规则 | 缺约定式命名 | 🟢 低 |
| **CQRS** | MediatR / Wolverine | MediatR + 3 Behavior | RPL 1.5 风险 | 🟡 中 |
| **Outbox** | 内置 + Inbox + DLQ | ✅ 自研，无 Inbox | 缺 Inbox / 适配器 | 🟡 中 |
| **Specification** | 可组合 + EF 翻译 | ✅ 已实现 | EF 翻译测试不足 | 🟡 中 |
| **强类型 Id** | UUIDv7 + Vogen | ✅ 自研 | 无 Source Generator | 🟢 低 |
| **Result** | ErrorOr / ProblemDetails | ✅ 自研 | 缺 ProblemDetails 桥接 | 🟢 低 |
| **架构测试** | 10+ 条 | 7 条 | 缺命名 / Handler 规范 | 🟢 低 |
| **可观测性** | OTel + Aspire + Trace | ✅ 基础具备 | 业务 Trace 不足 | 🟡 中 |
| **缓存** | HybridCache | ⚠️ 演示级 | 缺 Hybrid / 雪崩保护 | 🔴 高 |
| **限流** | 分布式 + 多维度 | ✅ 单进程 | 缺分布式 | 🟡 中 |
| **多租户** | First-class | ⚠️ 仅接口 | 缺 EF / 拦截器 | 🔴 高 |
| **并发** | 乐观 + ETag | ✅ 已实现 | 缺 HTTP 集成 | 🟢 低 |
| **软删除** | QueryFilter + 审计 | ✅ 已实现 | 缺批量 / 审计 | 🟢 低 |
| **版本控制** | URL 段 + Sunset | ✅ URL 段 | 缺 Sunset | 🟢 低 |
| **API 文档** | Scalar | ✅ Scalar | 缺客户端生成 | 🟡 中 |
| **Wolverine 集成** | 编译期 Handler | ❌ 未集成 | 完全缺失 | 🟡 中 |
| **Carter 集成** | `ICarterModule` | ❌ 未集成 | 端点注册散落 | 🟡 中 |
| **Aspire 集成** | AppHost | ✅ `DDDJNet.AppHost` | 可强化 | 🟢 低 |

---

## 5. 针对 DDDJNet 的 18 条具体改进建议（按优先级）

> 每条建议给出 **目标 / 引入库 / 实施步骤 / 验收标准**，方便直接落地。

### 🔴 P0 - 高优先级（3 条）

#### 建议 1：引入 `Microsoft.Extensions.Caching.Hybrid`，升级缓存到 L1+L2 分布式方案

- **目标**：替换 `CachedEndpointFilter` 中的 `IMemoryCache`，实现 **进程内 + Redis** 二级缓存，自动防 Cache Stampede。
- **引入包**：
  - `Microsoft.Extensions.Caching.Hybrid`（.NET 9 内置）
  - `Microsoft.Extensions.Caching.StackExchangeRedis`
- **实施步骤**：
  1. `DDDJNet.Infrastructure` 新增 `AddDDDJNetCaching(IConfiguration)` 扩展：
     ```csharp
     services.AddHybridCache()
             .AddStackExchangeRedisCache(o => o.Configuration = config["Redis:Configuration"]);
     ```
  2. 重写 `CachedEndpointFilter` → `HybridCachedEndpointFilter`：
     ```csharp
     var data = await cache.GetOrCreateAsync(
         $"orders:{orderId}",
         async ct => await sender.Send(new GetOrderByIdQuery(orderId), ct),
         new() { Expiration = TimeSpan.FromMinutes(5) },
         cancellationToken);
     ```
  3. 在 `OrderEndpoints.GetById` 上挂过滤器，并增加 **缓存击穿测试**。
- **验收**：
  - 单元测试 `GetById` 第二次调用 0 SQL；
  - 集成测试：删除 Redis 缓存后回源正常；
  - 文档：`docs/CACHING.md` 说明如何调 TTL、Key 命名、Stampede 保护。

#### 建议 2：将多租户提升为 First-class（EF Core 全局 QueryFilter + SaveChanges 拦截器）

- **目标**：补齐 `IMultiTenant` 到真正可用的多租户隔离。
- **引入包**：`Finbuckle.MultiTenant`（评估后自研或采用）。
- **实施步骤**：
  1. `Domain/SeedWork/IMultiTenant.cs` 已存在 → 增加 `ITenantStore`：
     ```csharp
     public interface ITenantStore {
         Task<string?> GetTenantIdAsync();  // 来自 Header / JWT / Subdomain
     }
     public class HeaderTenantStore : ITenantStore { /* X-Tenant-Id */ }
     ```
  2. `ApplicationDbContext.OnModelCreating`：
     ```csharp
     foreach (var entity in modelBuilder.Model.GetEntityTypes()
         .Where(t => typeof(IMultiTenant).IsAssignableFrom(t.ClrType)))
     {
         entity.AddQueryFilter<IMultiTenant>(e =>
             e.TenantId == _tenantContext.CurrentTenantId);
     }
     ```
  3. `OutboxSaveChangesInterceptor` 中自动写入 `TenantId`。
  4. 增加 `TenantResolutionMiddleware` 放在最前面。
- **验收**：
  - 不同 `X-Tenant-Id` Header 互不可见；
  - 单元测试：跨租户查询返回空；
  - 架构测试：所有 `IMultiTenant` 实体都在 `Domain/Ordering/*` 命名空间下。

#### 建议 3：补强 Outbox Pattern — 引入 Inbox Pattern + Message 优先级 + 死信

- **目标**：消费端幂等 + 消息分级投递。
- **引入包**：`Wolverine`（评估）或自研 `InboxProcessor`。
- **实施步骤**：
  1. 新增 `inbox_messages` 表（`MessageId, ProcessedOn, ConsumerType`）。
  2. `InboxProcessor` 消费时 `INSERT ... ON CONFLICT DO NOTHING` 防重。
  3. `outbox_messages` 增加 `Priority`（0-9）和 `ScheduledOn`（延迟投递）。
  4. `OutboxProcessor` 按 `Priority DESC, ScheduledOn ASC, OccurredOn ASC` 排序。
  5. 死信表 `outbox_dead_letters` + 暴露 `/admin/dead-letters` 管理 API。
- **验收**：
  - 单元测试：重复消费同一 `MessageId` 第二次为 no-op；
  - 集成测试：Kafka 模拟中断后，消息积压有序恢复。

---

### 🟡 P1 - 中优先级（8 条）

#### 建议 4：引入 `Wolverine` 作为 MediatR 替代 / 补充

- **目标**：在 RPL 1.5 风险下提供 MIT 备选；利用其编译期代码生成。
- **引入包**：`Wolverine` + `Wolverine.EntityFrameworkCore` + `Wolverine.Kafka`。
- **实施步骤**：
  1. 保留 `MediatR` 兼容层（`IPipelineBehavior` 仍可用）。
  2. 新增 `Wolverine` 配置（`Host.UseWolverine(...)`），并存模式（开关）。
  3. 文档：`docs/CQRS.md` 给出 **何时选 Wolverine** 的判断矩阵。
- **验收**：
  - Benchmark：Handler 调用从 2.1μs → 30ns；
  - 文档 ADR-0001 记录决策依据。

#### 建议 5：引入 `Carter`，统一端点注册

- **目标**：将 `OrderEndpoints.cs / ProductEndpoints.cs` 改为 `ICarterModule` 实现。
- **引入包**：`Carter`。
- **实施步骤**：
  1. `MapOrderEndpoints()` → `class OrderCarterModule : ICarterModule`。
  2. `Program.cs` 用 `app.MapCarter()` 一行取代 5 行 `MapXxxEndpoints()`。
  3. 集成 `FluentValidation`：`context.Validate<CreateOrderRequest>()`。
- **验收**：
  - `Program.cs` 端点注册从 5 行变 1 行；
  - 自动 OpenAPI Tag 分组。

#### 建议 6：用 `Vogen` 替代手写 `IStronglyTypedId<TSelf>`

- **目标**：编译期生成 `ToString / Equals / JSON converter / EF ValueConverter`。
- **引入包**：`Vogen`。
- **实施步骤**：
  1. 标注：`[ValueObject<Guid>] public partial struct OrderId;`。
  2. 自动获得 `OrderId.New()`、`OrderId.Empty`、`Implicit conversions`。
  3. 删除自研 `IStronglyTypedId<TSelf>` / `StronglyTypedId` 静态类。
- **验收**：
  - 编译期反射消失（Source Generator）；
  - JSON 序列化 0 反射。

#### 建议 7：新增 `ProblemDetails` 桥接 + 多错误聚合

- **目标**：`Error → ProblemDetails` 自动转换；支持多错误。
- **引入包**：`Hellang.Middleware.ProblemDetails`（评估）或自研。
- **实施步骤**：
  1. `ResultHttpExtensions.MapError` 改为返回 `Problem(...)`。
  2. `Result<T, E[]>` 支持多错误（参考 ErrorOr）。
  3. 业务校验返回所有错误（不止第一条）。
- **验收**：
  - API 错误响应符合 RFC 7807；
  - 单元测试：3 条校验错误全部返回。

#### 建议 8：架构测试扩充到 15+ 条

- **目标**：覆盖 Handler / Command / Query 命名、Spec 命名、EF 配置位置等。
- **引入包**：`NetArchTest.Rules`。
- **实施步骤**：见 Q7 的 10 条新增规则。
- **验收**：
  - 故意破坏命名 → CI 失败；
  - 测试覆盖 95%+ 命名空间。

#### 建议 9：缓存 Cache Stampede 防护 + 输出缓存（Output Caching）

- **目标**：与 HybridCache 配合，`/api/v1/orders` 加 60s OutputCache。
- **引入包**：.NET 8 内置 `Microsoft.AspNetCore.OutputCaching`。
- **实施步骤**：
  1. `builder.Services.AddOutputCache(o => o.AddPolicy("Orders", b => b.Expire(TimeSpan.FromSeconds(60))))`。
  2. 端点上 `.CacheOutput("Orders")`。
- **验收**：
  - 60s 内同 URL 0 次 DB 调用；
  - 文档说明 OutputCache vs ResponseCache 区别。

#### 建议 10：API 版本弃用 + Sunset Header

- **目标**：标记 v1 弃用，告知客户端迁移到 v2。
- **引入包**：`Asp.Versioning` 已用。
- **实施步骤**：
  1. `[ApiVersion("1.0", Deprecated = true)]`。
  2. 中间件添加 `Sunset: true` + `Sunset-Date: 2027-01-01`。
  3. OpenAPI 文档中标记 deprecated。
- **验收**：
  - v1 响应携带 Sunset 头；
  - Scalar UI 显示删除线。

#### 建议 11：用 NSwag / Kiota 在 CI 中自动生成 C# / TypeScript 客户端

- **目标**：OpenAPI 一致性 + 客户端零手写。
- **引入包**：`NSwag.Annotations` + `nswag` CLI。
- **实施步骤**：
  1. `nswag.json` 配置 TypeScript / C# 客户端生成。
  2. GitHub Actions 每日 / PR 触发。
  3. 产物上传到 NuGet / npm。
- **验收**：
  - `DDDJNet.Client.ts` 自动生成；
  - OpenAPI 破坏性变更 PR 失败。

---

### 🟢 P2 - 低优先级 / 锦上添花（7 条）

#### 建议 12：将 `OrderEndpoints.MapXxx` 重构为 `IEndpointModule`（框架自带抽象）

- **目标**：DDDJNet 自带 Carter 风格的模块抽象。
- **实施步骤**：
  1. 新增 `DDDJNet.Api/Common/IEndpointModule.cs`：
     ```csharp
     public interface IEndpointModule {
         void MapEndpoints(IEndpointRouteBuilder app);
     }
     ```
  2. 现有 5 个 `Endpoints/*` 改为实现该接口。
  3. `Program.cs` 一行 `app.MapDDDJNetModules()`。
- **验收**：
  - 仿 Carter 模式但不依赖第三方；
  - 单元测试：模块自动发现。

#### 建议 13：增加 SQL Server 适配（不仅 PostgreSQL）

- **目标**：让 DDDJNet 在企业内更易落地。
- **实施步骤**：
  1. `AddInfrastructure` 根据 `Database:Provider` 切换 `UseNpgsql` / `UseSqlServer` / `UseSqlite`。
  2. CI 中增加 SQL Server 2022 矩阵。
- **验收**：
  - 三种 DB 集成测试全部通过；
  - 文档更新。

#### 建议 14：领域事件 → 集成事件 增加 Correlation / Causation Id

- **目标**：分布式追踪 ID 串联。
- **实施步骤**：
  1. `IIntegrationEvent` 携带 `CorrelationId / CausationId`。
  2. `OutboxProcessor` 从 `Activity.Current?.TraceId` 写入 `CorrelationId`。
  3. 消费端 `LoggingBehavior` 自动读取并设置 `Activity` parent。
- **验收**：
  - 端到端 Trace 在 Jaeger / Aspire Dashboard 中显示完整链路。

#### 建议 15：EFCore 拦截器记录 `AuditLog`（Who/When/What）

- **目标**：ABP 风格的审计日志。
- **实施步骤**：
  1. `IAuditableEntity` 已存在 → 拦截器自动写 `CreatedBy / CreatedOn / ModifiedBy / ModifiedOn`。
  2. 从 `ICurrentUser` 读取身份。
- **验收**：
  - 任意实体 `SaveChanges` 后字段被填充；
  - 审计字段可配置（关 / 开 / 仅管理员）。

#### 建议 16：完善 `docs/` 目录（README/ARCHITECTURE/PATTERNS 已存在）

- **目标**：补齐 5 个核心文档。
- **实施步骤**：
  1. `docs/CQRS.md` — 解释 MediatR vs Wolverine 选型；
  2. `docs/OUTBOX.md` — Outbox / Inbox 原理 + 失败重试；
  3. `docs/MULTI-TENANCY.md` — 解析 / 隔离 / 迁移；
  4. `docs/CACHING.md` — HybridCache 教程；
  5. `docs/DEPLOYMENT.md` — Aspire / Docker / K8s 部署。
- **验收**：
  - 文档有完整目录、可运行示例；
  - MkDocs / DocFX 在线预览。

#### 建议 17：Aspire 13.x 升级 + Dashboard 自定义面板

- **目标**：与 Aspire 13 GA 完全对齐。
- **实施步骤**：
  1. 升级 `Aspire.AppHost.Sdk` 到 13.x；
  2. 在 `AppHost` 中声明 `Order` / `Customer` / `Inventory` 微服务；
  3. 自定义 Resource `OutboxDashboard`（可视化 Outbox 积压）。
- **验收**：
  - `aspire run` 一键拉起所有依赖；
  - Dashboard 显示 Outbox 死信告警。

#### 建议 18：增加 `BenchmarkDotNet` 性能基线测试

- **目标**：所有战术模式有量化对比。
- **实施步骤**：
  1. `tests/DDDJNet.Benchmarks` 项目；
  2. 对比 Specification vs 直接 LINQ、MediatR vs Wolverine、Memory vs Hybrid Cache；
  3. CI 中跑基线，结果上传到 GitHub Pages。
- **验收**：
  - 报告 MD 自动生成；
  - PR 中性能回归告警。

---

## 6. 实施路线图（5 阶段）

> 按"高 ROI → 低 ROI"排序，每个阶段 1~2 周可交付。

### 🗓️ 阶段 1（Week 1-2）：缓存 + 多租户 + Outbox 强化

| 任务 | 引入 | 工时 | 风险 |
|---|---|---|---|
| HybridCache 替换 MemoryCache | `Microsoft.Extensions.Caching.Hybrid` | 1d | 低 |
| OutputCache 接入 | .NET 内置 | 0.5d | 低 |
| 多租户 EF 集成 | 自研 | 2d | 中（需迁移测试） |
| Inbox Pattern | 自研 | 2d | 低 |
| Outbox 优先级 + 死信 | 自研 | 1d | 低 |

### 🗓️ 阶段 2（Week 3-4）：CQRS + 端点模块化

| 任务 | 引入 | 工时 |
|---|---|---|
| Wolverine 集成 + 文档 | `Wolverine` | 3d |
| Carter 适配 | `Carter` | 1d |
| 自研 `IEndpointModule` | — | 1d |
| Vogen 迁移强类型 Id | `Vogen` | 1d |
| ProblemDetails 桥接 | 自研 / `Hellang.Middleware.ProblemDetails` | 1d |

### 🗓️ 阶段 3（Week 5-6）：测试 + 可观测性

| 任务 | 工时 |
|---|---|
| 架构测试扩展到 15+ 条 | 1d |
| Outbox/Specification EF 翻译测试 | 2d |
| Trace 链路串联 (CorrelationId) | 1d |
| AuditLog 拦截器 | 1d |
| BenchmarkDotNet 基线 | 2d |

### 🗓️ 阶段 4（Week 7-8）：文档 + CI/CD

| 任务 | 工时 |
|---|---|
| 5 个核心文档 | 3d |
| NSwag 客户端生成 | 1d |
| Aspire Dashboard 自定义 | 1d |
| GitHub Actions 矩阵（多 DB） | 1d |

### 🗓️ 阶段 5（Week 9-10）：打磨 + 发布

| 任务 | 工时 |
|---|---|
| SQL Server 适配 | 2d |
| API Sunset Header | 0.5d |
| DocFX 在线文档站点 | 1d |
| v1.0 GA 发布 | 1d |

---

## 7. 附录：参考链接

| 项目 | 链接 |
|---|---|
| ABP Framework | <https://abp.io> |
| eShopOnAspire | <https://github.com/dotnet/eShop> |
| CleanArchitecture (Taylor) | <https://github.com/jasontaylordev/CleanArchitecture> |
| Ardalis CleanArchitecture | <https://github.com/ardalis/CleanArchitecture> |
| Vertical Slice (Bogard) | <https://github.com/jbogard/ContosoUniversityDotNetCore-Pages> |
| Wolverine | <https://wolverinefx.io> |
| .NET Aspire | <https://learn.microsoft.com/dotnet/aspire/> |
| Carter | <https://github.com/CarterCommunity/Carter> |
| Ardalis.Specification | <https://github.com/ardalis/Specification> |
| Ardalis.Result | <https://github.com/ardalis/Result> |
| Vogen | <https://github.com/SteveDunn/Vogen> |
| Finbuckle.MultiTenant | <https://github.com/Finbuckle/Finbuckle.MultiTenant> |
| MediatR (RPL 1.5 公告) | <https://www.mediatr.io/> |
| DDDJNet | <https://github.com/dddjnet/dddjnet> |

---

> **报告总结**：DDDJNet 已在 **领域层纯度 / 强类型 Id / Result / Outbox / 架构测试** 五个维度达到甚至超越 ABP / eShopOnAspire 的基线。下一步重点是 **缓存（HybridCache）/ 多租户（First-class）/ 端点模块化（Carter 风格）/ CQRS 备选（Wolverine）**，以及 **文档 / 测试 / 可观测性的纵深**。按 5 阶段路线图执行，预计 10 周可发布 **DDDJNet v1.0 GA**。
