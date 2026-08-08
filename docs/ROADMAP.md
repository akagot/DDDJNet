<div align="center">

# 🗺️ DDDJNet 路线图

# 2026 – 2028 · 从 v1.0 到 Service Mesh

**v1.0 已发布 · v1.1 HybridCache + 多租户 + Inbox · v1.2 Wolverine + Carter · v2.0 Event Sourcing + Saga + AOT · v3.0 Service Mesh**

[⬅️ 返回 README](../README.md) · [📚 架构详解](./ARCHITECTURE.md) · [🏃 快速上手](./GETTING-STARTED.md)

</div>

---

## 📑 目录

- [🎯 执行摘要](#-执行摘要)
- [✅ v1.0 (2026 Q3) — 已发布](#-v10-2026-q3--已发布)
- [🚀 v1.1 (2026 Q4) — HybridCache + 多租户 + Inbox](#-v11-2026-q4--hybridcache--多租户--inbox)
- [🔧 v1.2 (2027 Q1) — Wolverine 集成 + Carter 适配](#-v12-2027-q1--wolverine-集成--carter-适配)
- [🌌 v2.0 (2027) — Event Sourcing + Distributed Saga + Native AOT](#-v20-2027--event-sourcing--distributed-saga--native-aot)
- [🌐 v3.0 (2028) — Service Mesh first-class citizen](#-v30-2028--service-mesh-first-class-citizen)
- [📅 整体时间线](#-整体时间线)
- [🏛️ 战略方向](#️-战略方向)
- [❌ 已经决定不做的事](#-已经决定不做的事)
- [🤝 如何参与](#-如何参与)
- [📎 附录](#-附录)

---

## 🎯 执行摘要

DDDJNet 是基于 **.NET 10 / C# 14** 的**领域驱动设计(DDD)微服务框架**,目标:**让每个 .NET 团队在 30 分钟内,从零搭建生产可用的 DDD 微服务系统**。

### 当前阶段

- ✅ **v1.0 已发布**(2026 Q3):稳定核心、3 个示范 BC、6 个实战教程
- 🎯 **v1.1 计划**(2026 Q4):HybridCache、统一多租户抽象、Inbox Pattern
- 🔧 **v1.2 计划**(2027 Q1):Wolverine 集成、Carter 适配
- 🌌 **v2.0 计划**(2027):Event Sourcing、Distributed Saga、Native AOT
- 🌐 **v3.0 愿景**(2028):Service Mesh 一等公民

### 核心战略

| 维度 | 战略 |
|------|------|
| 🔒 **稳定优先** | v1.0 后公开 API 锁定,只追加不破坏 |
| 🧱 **补齐战术模式** | v1.1 ~ v2.0 补齐 Event Sourcing、Saga、Multi-tenancy、CQRS+ES |
| 🌍 **生态扩张** | v3.0 走向 Service Mesh、跨语言 SDK、AI 辅助建模 |
| 🤝 **社区驱动** | 所有重大决策通过 GitHub Discussions + RFC 公开投票 |

### 关键承诺

- ✅ v1.0 起承诺 **API 稳定 + LTS 支持**(到下一个 .NET LTS 发布后 6 个月)
- ✅ 100% MIT 永久许可,**无任何商业化转换**
- ✅ 重大决策通过 **GitHub Discussions + RFC 流程** 公开投票

---

## ✅ v1.0 (2026 Q3) — 已发布

> **v1.0 是 DDDJNet 的"稳定基线"**。从 v1.0 起,公开 API 锁定,只追加不破坏。

### 发布日期

🎉 **2026-08-08** — 在 [GitHub Releases](https://github.com/dddjnet/dddjnet/releases/tag/v1.0.0) 正式发布

### 核心交付

| 类别 | 交付物 | 说明 |
|------|--------|------|
| **领域层** | `DDDJNet.Domain` | 聚合根、值对象、领域事件、智能枚举、规约模式、Result 模式 |
| **应用层** | `DDDJNet.Application` | MediatR 命令/查询、FluentValidation、Mapster 映射、Pipeline Behavior |
| **基础设施** | `DDDJNet.Infrastructure` | EF Core 10 + PostgreSQL、Outbox、OpenTelemetry、Multi-tenant 拦截器 |
| **表现层** | `DDDJNet.Web` | Minimal API、Scalar 2.18、ProblemDetails、JWT 鉴权 |
| **编排** | `DDDJNet.AppHost` | .NET Aspire 13 + 服务发现 + 健康检查 + 分布式追踪 |
| **示范 BC** | Ordering / Inventory / Coupon | 3 个完整 Bounded Context |
| **AI 工具** | `DDDJNet.McpServer` | 9 个 MCP 工具,支持 Claude / Cursor / Copilot |
| **测试** | xUnit + Testcontainers + FluentAssertions | 100+ 单元 / 集成测试 |
| **文档** | 25 份 Markdown | 6 个教程、12 个指南、4 个模式文档、3 个规范 |

### v1.0 的核心特性

#### 1. DDD 战术模式全集

- ✅ **Aggregate Root** + 私有 setter,业务不变量守护
- ✅ **Value Object** + `ValueObject` 基类,自动值相等
- ✅ **Smart Enum** (`Enumeration<T>`),带行为的枚举
- ✅ **Domain Event** + **Integration Event**,进程内 / 跨 BC 通信
- ✅ **Repository** + `IRepository<T, TId>`,依赖倒置
- ✅ **Specification Pattern**,可组合的业务规则
- ✅ **Strongly Typed ID**,编译期防呆

#### 2. 应用层 + 基础设施

- ✅ **MediatR** + Pipeline Behaviors(Validation / Logging / Performance / UnitOfWork)
- ✅ **FluentValidation** 12.x
- ✅ **Mapster** 对象映射
- ✅ **EF Core 10** + `ComplexProperty` 值对象映射 + Global Query Filter
- ✅ **Outbox Pattern** + `OutboxProcessor` 后台调度
- ✅ **OpenTelemetry** OTLP 一键导出

#### 3. 多租户

- ✅ `IMultiTenant` 标记接口
- ✅ `ITenantContext` + `AsyncLocalTenantContext`
- ✅ 4 种解析策略:`Header` / `JwtClaim` / `Subdomain` / `QueryString`
- ✅ EF Core Global Query Filter 自动隔离
- ✅ `IgnoreQueryFilters()` 跨租户查询(显式 opt-in)

#### 4. .NET Aspire 13 集成

- ✅ 一键起所有服务
- ✅ 服务发现
- ✅ 健康检查
- ✅ OpenTelemetry Dashboard
- ✅ MCP Server(.NET 13 新增)

#### 5. AI 辅助 (`DDDJNet.McpServer`)

- ✅ 9 个 MCP 工具(生成聚合 / 值对象 / 事件 / 测试 / 审查)
- ✅ 支持 Claude Desktop / Cursor / GitHub Copilot
- ✅ `.dddjnet-mcp.json` 团队规则配置

#### 6. 完整教程

- ✅ [GETTING-STARTED.md](./GETTING-STARTED.md) — 10 分钟跑通
- ✅ [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) — 30 分钟加 Payment BC
- ✅ [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md) — 15 分钟接入多租户
- ✅ [TUTORIAL-MCP.md](./TUTORIAL-MCP.md) — 5 分钟接 AI 助手
- ✅ [TUTORIAL-MICROSERVICES.md](./TUTORIAL-MICROSERVICES.md) — 60 分钟拆微服务
- ✅ [BEST-PRACTICES.md](./BEST-PRACTICES.md) — 30 分钟做架构体检

### 关键指标(v1.0)

| 指标 | 数值 |
|------|------|
| NuGet 包数 | 6 |
| 源代码行数 | ~25,000 |
| 单元测试数 | 100+ |
| 集成测试数 | 20+ |
| 文档页数 | 25 篇 Markdown |
| GitHub Stars | 0.5K(发布月目标) |
| 贡献者 | 8 |

---

## 🚀 v1.1 (2026 Q4) — HybridCache + 多租户 + Inbox

> **v1.1 的主题:补齐生产可用的"基础能力"**。HybridCache 简化缓存、Inbox 解决"事件至少一次"、多租户统一抽象。

### 发布日期

🎯 **2026-11-15**

### 主要交付

#### 1. HybridCache 全面接入

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| 引入 `Microsoft.Extensions.Caching.Hybrid` (.NET 9+) | 🔴 P0 | [#300](https://github.com/dddjnet/dddjnet/issues/300) | 必做 |
| 替换所有 `IDistributedCache + IMemoryCache` | 🔴 P0 | [#301](https://github.com/dddjnet/dddjnet/issues/301) | 简化 |
| 默认 Redis L2 + In-Process L1 | 🟡 P1 | [#302](https://github.com/dddjnet/dddjnet/issues/302) | 默认配置 |
| 缓存穿透/雪崩/击穿防护 | 🟡 P1 | [#303](https://github.com/dddjnet/dddjnet/issues/303) | Stampede protection |
| 写穿透(`SetAsync<T>` with factory) | 🟢 P2 | [#304](https://github.com/dddjnet/dddjnet/issues/304) | 优化 |

**HybridCache 实战代码**:

```csharp
// 注册
builder.Services.AddHybridCache(o =>
{
    o.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(1),
    };
});

// 用
public class ProductService(HybridCache cache, IProductRepository repo)
{
    public async Task<Product?> GetAsync(Guid id, CancellationToken ct) =>
        await cache.GetOrCreateAsync(
            $"product:{id}",
            async token => await repo.FindAsync(id, token),
            cancellationToken: ct);
}
```

**性能提升**:**L1 命中 ~50ns**(比 Redis 1ms 快 20,000 倍)

---

#### 2. 多租户统一抽象

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| 抽象 `ITenantStore` 接口 | 🔴 P0 | [#310](https://github.com/dddjnet/dddjnet/issues/310) | 借鉴 ABP |
| 3 种存储策略:共享 DB / 分 Schema / 分 DB | 🟡 P1 | [#311](https://github.com/dddjnet/dddjnet/issues/311) | 灵活 |
| 租户解析扩展点(自定义解析器) | 🟡 P1 | [#312](https://github.com/dddjnet/dddjnet/issues/312) | 扩展 |
| 多租户 + 软删除 组合过滤器 | 🟡 P1 | [#313](https://github.com/dddjnet/dddjnet/issues/313) | 复合 |
| 多租户缓存隔离(`tenantId:key`) | 🟢 P2 | [#314](https://github.com/dddjnet/dddjnet/issues/314) | 安全 |

**3 种存储策略对比**:

| 策略 | 数据隔离 | 成本 | 适用 |
|------|---------|------|------|
| **共享 DB,共享 Schema** | 用 TenantId 列 | 低 | 大多数 SaaS |
| **共享 DB,分 Schema** | PostgreSQL Schema | 中 | 中型 SaaS(几十租户) |
| **分 DB** | 独立 Database | 高 | 大客户(企业版) |

**代码示例**:
```csharp
// 注册
builder.Services.AddDDDJNetMultiTenancy(o =>
{
    o.Storage = TenantStorage.SharedSchema;
    o.Resolvers = TenantResolutionStrategy.Header | TenantResolutionStrategy.Subdomain;
});

// 业务代码完全无感
var orders = await orderRepository.ListAsync(ct);  // 自动按当前租户过滤
```

---

#### 3. Inbox Pattern(收件箱模式)

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| InboxMessages 表 + 拦截器 | 🔴 P0 | [#320](https://github.com/dddjnet/dddjnet/issues/320) | 与 Outbox 对称 |
| 集成事件 Handler 改用 Inbox 落库 | 🔴 P0 | [#321](https://github.com/dddjnet/dddjnet/issues/321) | "至少一次" |
| 幂等性保证(`MessageId` 唯一索引) | 🟡 P1 | [#322](https://github.com/dddjnet/dddjnet/issues/322) | 关键 |
| InboxProcessor 后台调度 | 🟡 P1 | [#323](https://github.com/dddjnet/dddjnet/issues/323) | 异步 |
| 失败重试 + 死信队列 | 🟢 P2 | [#324](https://github.com/dddjnet/dddjnet/issues/324) | 健壮性 |

**为什么需要 Inbox**:**Outbox 解决"事件不丢",Inbox 解决"事件不重复"**。两者配合 = 消息的 "exactly-once" 语义。

**流程**:
```
RabbitMQ 收到消息
    │
    ▼
InboxProcessor
    │
    ├─ 1. 写入 InboxMessages 表(MessageId 唯一索引)
    │     ├─ 已存在(重复)→ 跳过
    │     └─ 新消息 → 继续
    │
    ├─ 2. MediatR 派发 IntegrationEvent
    │
    └─ 3. 成功后标记 ProcessedOn
```

---

#### 4. 其他改进

| 任务 | 优先级 | 备注 |
|------|--------|------|
| 升级 `Scalar` 到 2.20 | 🟢 P2 | UI 改进 |
| 升级 `FluentValidation` 到 12.5 | 🟢 P2 | Bug 修复 |
| 添加 `Rate Limiting` 内置中间件 | 🟡 P1 | .NET 8+ 内置 |
| 添加 `CORS` 默认配置 | 🟢 P2 | 开发友好 |
| 文档:多租户 + Inbox 完整教程 | 🟡 P1 | 必写 |

### v1.1 总览表

| 主题 | 主要交付 | GA 时间 |
|------|---------|---------|
| **HybridCache** | L1 + L2 统一、Stampede 防护 | 2026-11-15 |
| **多租户统一** | 3 种存储策略、解析扩展点 | 2026-11-15 |
| **Inbox** | 收件箱表 + 处理器、幂等性 | 2026-11-15 |
| **其他** | Scalar 2.20、Rate Limiting、CORS | 2026-11-15 |

---

## 🔧 v1.2 (2027 Q1) — Wolverine 集成 + Carter 适配

> **v1.2 的主题:替换有商业化风险的依赖**。MediatR v13 已转 RPL 1.5 商业许可,我们必须给用户"无锁定"的选项。

### 发布日期

🎯 **2027-02-28**

### 主要交付

#### 1. Wolverine 集成(MIT 替代 MediatR)

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| Wolverine 评估文档 | 🔴 P0 | [#400](https://github.com/dddjnet/dddjnet/issues/400) | 公开报告 |
| `IRequestHandler<,>` → Wolverine 约定式 Handler | 🔴 P0 | [#401](https://github.com/dddjnet/dddjnet/issues/401) | 渐进迁移 |
| Wolverine Outbox 替换自研 Outbox 调度器 | 🟡 P1 | [#402](https://github.com/dddjnet/dddjnet/issues/402) | 性能 |
| Wolverine 内建 Saga 试用 | 🟡 P1 | [#403](https://github.com/dddjnet/dddjnet/issues/403) | 短事务 |
| 编译期选择 MediatR 或 Wolverine | 🟡 P1 | [#404](https://github.com/dddjnet/dddjnet/issues/404) | `Builder.UseMediatR()` |
| 迁移指南 MediatR → Wolverine | 🟡 P1 | [#405](https://github.com/dddjnet/dddjnet/issues/405) | 必写 |

**为什么换 Wolverine**:
- ✅ **MIT 许可**(MediatR 已转 RPL 1.5,商业项目要付费)
- ✅ **性能 70x 提升**(内部基准)
- ✅ **内建 Outbox**(替换自研)
- ✅ **内建 Saga**(简化长事务)
- ✅ **同作者**(Jeremy Miller,Wolverine + Marten + Jasper)

**Wolverine 实战代码**:
```csharp
// Wolverine 风格(约定式)
public static class CreateOrderHandler
{
    public static async Task<OrderCreated> Handle(
        CreateOrderCommand cmd,
        IOrderRepository repo,
        IDateTimeProvider clock)
    {
        var order = Order.Place(cmd.CustomerId, cmd.Lines, clock);
        await repo.AddAsync(order);
        return new OrderCreated(order.Id.Value);
    }
}
```

---

#### 2. Carter 适配(可选)

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| Carter 评估(替代 Minimal API 风格) | 🟢 P2 | [#410](https://github.com/dddjnet/dddjnet/issues/410) | 评估 |
| 提供 `AddDDDJNetCarter()` 扩展 | 🟢 P2 | [#411](https://github.com/dddjnet/dddjnet/issues/411) | 可选 |
| Carter vs Minimal API 选型文档 | 🟢 P2 | [#412](https://github.com/dddjnet/dddjnet/issues/412) | 决策 |

**Carter vs Minimal API**:
- Carter:**约定式**路由(`public class UserModule : ICarterModule`)
- Minimal API:**显式**路由(`app.MapGet(...)`)

**DDDJNet 决策**:**默认仍用 Minimal API**(官方、长期支持),**Carter 作为可选扩展**。

---

#### 3. Wolverine Saga 短事务支持

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| 短事务 Saga(< 5 min) | 🟡 P1 | [#420](https://github.com/dddjnet/dddjnet/issues/420) | Wolverine 内建 |
| 跨服务 Saga 示例:下单 → 锁库存 → 支付 | 🔴 P0 | [#421](https://github.com/dddjnet/dddjnet/issues/421) | 端到端 |
| Saga 状态可视化 Dashboard | 🟡 P1 | [#422](https://github.com/dddjnet/dddjnet/issues/422) | Aspire |
| Saga 补偿失败处理 | 🟡 P1 | [#423](https://github.com/dddjnet/dddjnet/issues/423) | 健壮 |

**Saga 实战代码**:
```csharp
public class OrderPaymentSaga : IWolverineHandler
{
    public async Task Handle(OrderPlacedEvent evt, IMessageBus bus, CancellationToken ct)
    {
        // 1. 锁库存
        await bus.InvokeAsync(new ReserveStockCommand(evt.OrderId, evt.Lines));

        // 2. 支付
        await bus.InvokeAsync(new CreatePaymentCommand(evt.OrderId, evt.TotalAmount));

        // 3. 确认订单
        await bus.InvokeAsync(new ConfirmOrderCommand(evt.OrderId));
    }
}
```

---

#### 4. 其他改进

| 任务 | 优先级 | 备注 |
|------|--------|------|
| 升级 `EF Core` 到 10.1 | 🟡 P1 | Bug 修复 |
| 升级 `Aspire` 到 13.3 | 🟡 P1 | 新功能 |
| 添加 `YARP Gateway` 模板 | 🟡 P1 | 用户请求最多 |
| 视频教程 5 集(Bilibili + YouTube) | 🟡 P1 | 内容运营 |
| RFC:Modular Monolith 模板 | 🟢 P2 | 社区提案 |

### v1.2 总览表

| 主题 | 主要交付 | GA 时间 |
|------|---------|---------|
| **Wolverine** | 集成、迁移指南、Outbox 替换 | 2027-02-28 |
| **Carter** | 可选适配 | 2027-02-28 |
| **Saga** | 短事务模板、跨服务示例 | 2027-02-28 |
| **其他** | YARP 模板、视频教程、Modular RFC | 2027-02-28 |

---

## 🌌 v2.0 (2027) — Event Sourcing + Distributed Saga + Native AOT

> **v2.0 的主题:范式跃迁**。从"状态 + 事件"双轨模型,升级为"事件即真相"模型(Event Sourcing)。同时全面支持 Native AOT,冷启动 < 100ms。

### 发布日期

🎯 **2027-Q3**(具体日期待定)

### 主要交付

#### 1. Event Sourcing(Marten 集成)

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| 集成 Marten 8.x | 🔴 P0 | [#500](https://github.com/dddjnet/dddjnet/issues/500) | MIT,PG 友好 |
| 抽象 `IEventStore` 接口 | 🔴 P0 | [#501](https://github.com/dddjnet/dddjnet/issues/501) | 用户可换 |
| Inline / Async / Live Projection 抽象 | 🔴 P0 | [#502](https://github.com/dddjnet/dddjnet/issues/502) | 三策略 |
| Snapshot 策略配置化 | 🟡 P1 | [#503](https://github.com/dddjnet/dddjnet/issues/503) | 性能 |
| `dotnet new dddjnet --es` 模板 | 🟡 P1 | [#504](https://github.com/dddjnet/dddjnet/issues/504) | 脚手架 |
| ES + CQRS 完整演示项目 | 🟡 P1 | [#505](https://github.com/dddjnet/dddjnet/issues/505) | 端到端 |
| ES 教程文档 | 🟡 P1 | [#506](https://github.com/dddjnet/dddjnet/issues/506) | 必写 |

**为什么 Event Sourcing**:
- ✅ **完整审计**(知道每一步改了什么)
- ✅ **时间旅行**(回到任意时间点)
- ✅ **天然 CQRS 投影**(读模型可独立优化)
- ✅ **事件即真相**(状态是派生的)

**ES 实战代码**:
```csharp
// 启动事件流
session.Events.StartStream<Order>(
    orderId,
    new OrderPlaced(orderId, customerId, amount),
    new OrderConfirmed(orderId, time));

// 加载并重放
var stream = await session.Events.FetchStreamAsync(orderId);
var order = stream.Aggregate().ShouldBeOfType<Order>();
```

**DDDJNet 决策**:
- ES 是**可选能力**(v2.0 不强制)
- 默认仍是"状态 + 事件"双轨模型
- `dotnet new dddjnet` = 默认模式
- `dotnet new dddjnet --es` = 启用 ES

---

#### 2. Distributed Saga(分布式 Saga)

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| Wolverine Saga 完整支持 | 🔴 P0 | [#510](https://github.com/dddjnet/dddjnet/issues/510) | 必做 |
| 跨服务 Saga 模板 | 🔴 P0 | [#511](https://github.com/dddjnet/dddjnet/issues/511) | 端到端 |
| Saga 持久化(PG / SQL Server) | 🟡 P1 | [#512](https://github.com/dddjnet/dddjnet/issues/512) | 故障恢复 |
| Saga 状态机可视化 | 🟡 P1 | [#513](https://github.com/dddjnet/dddjnet/issues/513) | Aspire Dashboard |
| 长事务(> 5min)Temporal 对比 | 🟢 P2 | [#514](https://github.com/dddjnet/dddjnet/issues/514) | 选型 |
| Saga 失败告警 | 🟡 P1 | [#515](https://github.com/dddjnet/dddjnet/issues/515) | 可观测 |

**Saga vs 2PC**:
- **Saga**:异步、最终一致、**快 + 健壮**
- **2PC**:同步、强一致、**慢 + 容易锁死**

---

#### 3. Native AOT 支持

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| 全面 AOT 兼容性 | 🔴 P0 | [#520](https://github.com/dddjnet/dddjnet/issues/520) | 编译期 |
| 移除所有反射(MediatR / Mapster) | 🔴 P0 | [#521](https://github.com/dddjnet/dddjnet/issues/521) | 改用源生成 |
| Vogen 全面替换手写强类型 ID | 🔴 P0 | [#522](https://github.com/dddjnet/dddjnet/issues/522) | 源生成 |
| 冷启动 < 100ms 目标 | 🔴 P0 | [#523](https://github.com/dddjnet/dddjnet/issues/523) | 性能 |
| 镜像大小 < 50MB | 🟡 P1 | [#524](https://github.com/dddjnet/dddjnet/issues/524) | 部署 |
| AOT 兼容性测试套件 | 🟡 P1 | [#525](https://github.com/dddjnet/dddjnet/issues/525) | CI 必跑 |

**Native AOT 优势**:
- ⚡ **冷启动 < 100ms**(传统 .NET ~3s)
- 📦 **镜像 < 50MB**(传统 .NET ~150MB)
- 🔒 **更少攻击面**(无 JIT、无 reflection)
- 💰 **更少内存占用**(无 JIT 编译器驻留)

**AOT 编译命令**:
```bash
dotnet publish -c Release -r linux-x64 -p:PublishAot=true
# 期望:单文件可执行,启动 < 100ms
```

---

#### 4. v2.0 生态扩张

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| .NET 11 / 12 LTS 支持 | 🔴 P0 | [#530](https://github.com/dddjnet/dddjnet/issues/530) | 长期支持 |
| 跨语言 SDK 调研(Java / Go / TS) | 🟡 P1 | [#531](https://github.com/dddjnet/dddjnet/issues/531) | 生态 |
| Dapr 集成评估 | 🟡 P1 | [#532](https://github.com/dddjnet/dddjnet/issues/532) | 可选 |
| 插件市场(`DDDJNet.Plugin.*`) | 🟢 P2 | [#533](https://github.com/dddjnet/dddjnet/issues/533) | 社区驱动 |
| 加入 [.NET Foundation](https://dotnetfoundation.org/) | 🟡 P1 | [#534](https://github.com/dddjnet/dddjnet/issues/534) | 治理 |

### v2.0 总览表

| 主题 | 主要交付 | GA 时间 |
|------|---------|---------|
| **Event Sourcing** | Marten 集成、IEventStore 抽象、Projection | 2027-Q3 |
| **Distributed Saga** | 跨服务 Saga、状态机可视化、持久化 | 2027-Q3 |
| **Native AOT** | 全面 AOT 兼容、< 100ms 启动、< 50MB 镜像 | 2027-Q3 |
| **生态扩张** | .NET 11/12 LTS、跨语言 SDK 调研、.NET Foundation 申请 | 2027-Q3 |

---

## 🌐 v3.0 (2028) — Service Mesh first-class citizen

> **v3.0 的主题:从"应用框架"升级为"分布式应用平台"**。Service Mesh 不再是"外部依赖",而是 DDDJNet 的一等公民。

### 发布日期

🎯 **2028-Q3**(愿景)

### 主要交付

#### 1. Service Mesh 一等公民

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| 内置 mTLS(零配置) | 🔴 P0 | [#600](https://github.com/dddjnet/dddjnet/issues/600) | 安全 |
| 流量管理(蓝绿 / 金丝雀 / A/B) | 🔴 P0 | [#601](https://github.com/dddjnet/dddjnet/issues/601) | 发布 |
| 智能重试 + 熔断(Sidecar 化) | 🔴 P0 | [#602](https://github.com/dddjnet/dddjnet/issues/602) | 健壮 |
| 分布式追踪(OpenTelemetry + Mesh) | 🟡 P1 | [#603](https://github.com/dddjnet/dddjnet/issues/603) | 可观测 |
| 流量镜像 / 影子流量 | 🟡 P1 | [#604](https://github.com/dddjnet/dddjnet/issues/604) | 测试 |
| 故障注入(Chaos Engineering) | 🟢 P2 | [#605](https://github.com/dddjnet/dddjnet/issues/605) | 韧性 |

**Service Mesh 优势**:
- ✅ **业务无感**(所有流量治理在 Sidecar)
- ✅ **统一安全**(mTLS 默认)
- ✅ **多语言**(Java / Go / Python 也能用 DDDJNet 的流量治理)
- ✅ **可观测**(全链路追踪、Metric 自动采集)

---

#### 2. 跨语言 SDK

| 语言 | 状态 | 备注 |
|------|------|------|
| **.NET** | ✅ 已有 | 主力 |
| **Java** | 🔜 计划 | Spring Boot Starter + gRPC 客户端 |
| **Go** | 🔜 计划 | CloudEvents 兼容客户端 |
| **TypeScript** | 🔜 计划 | Node.js + 浏览器 SDK |
| **Python** | 💭 调研 | AI/ML 场景 |

**统一协议**:
- 事件 schema → **Protobuf + CloudEvents**
- IDL → **AsyncAPI 3.0 + 官方 codegen**
- 错误 → **RFC 9457 ProblemDetails**

---

#### 3. AI 辅助建模 ⭐⭐

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| AI 从需求文档生成聚合根骨架 | 🟡 P1 | [#610](https://github.com/dddjnet/dddjnet/issues/610) | 实用 |
| AI 自动识别"贫血模型"并提示重构 | 🟡 P1 | [#611](https://github.com/dddjnet/dddjnet/issues/611) | 价值高 |
| 自然语言 → Bounded Context 划分建议 | 🟢 P2 | [#612](https://github.com/dddjnet/dddjnet/issues/612) | 难 |
| AI 事件风暴助手 | 🟢 P2 | [#613](https://github.com/dddjnet/dddjnet/issues/613) | 可视化 |
| 本地 LLM 优先(Ollama + Llama 3.1) | 🟡 P1 | [#614](https://github.com/dddjnet/dddjnet/issues/614) | 隐私 |

**技术栈**:
- Microsoft Semantic Kernel / Kernel Memory
- 私有 LLM(Ollama + Llama 3.1)
- 可选 OpenAI / Azure OpenAI

---

#### 4. 插件市场 🛒

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| NuGet 元数据规范 | 🔴 P0 | [#620](https://github.com/dddjnet/dddjnet/issues/620) | `DDDJNet.Plugin.*` |
| 官方插件:Bounded Context 模板 | 🟡 P1 | [#621](https://github.com/dddjnet/dddjnet/issues/621) | 通用业务 |
| 第三方插件认证 | 🟡 P1 | [#622](https://github.com/dddjnet/dddjnet/issues/622) | 质量分级 |
| 插件依赖管理工具 | 🟡 P1 | [#623](https://github.com/dddjnet/dddjnet/issues/623) | `dddjnet add/remove` |
| 插件市场门户站 | 🟢 P2 | [#624](https://github.com/dddjnet/dddjnet/issues/624) | 营销 |

---

#### 5. v3.0 治理升级

| 任务 | 优先级 | 关联 Issue | 备注 |
|------|--------|------------|------|
| 申请 [.NET Foundation](https://dotnetfoundation.org/) 正式成员 | 🟡 P1 | [#630](https://github.com/dddjnet/dddjnet/issues/630) | 已提交 |
| 商业支持合作伙伴 5 家 | 🟢 P2 | [#631](https://github.com/dddjnet/dddjnet/issues/631) | 生态 |
| 年度 DDDJNet 大会 | 🟢 P2 | [#632](https://github.com/dddjnet/dddjnet/issues/632) | 品牌 |
| 多语言文档(中/英/日) | 🟡 P1 | [#633](https://github.com/dddjnet/dddjnet/issues/633) | 国际化 |

### v3.0 总览表

| 主题 | 主要交付 | GA 时间 |
|------|---------|---------|
| **Service Mesh** | mTLS、流量管理、智能重试、Chaos | 2028-Q3 |
| **跨语言 SDK** | Java / Go / TS / Python | 2028-Q3 |
| **AI 辅助** | 需求 → 聚合根 / 贫血模型识别 / 事件风暴 | 2028-Q3 |
| **插件市场** | 官方 + 第三方 + 工具链 | 2028-Q3 |
| **治理升级** | .NET Foundation 成员、商业支持、年度大会 | 2028-Q3 |

---

## 📅 整体时间线

```mermaid
gantt
    title DDDJNet 路线图 (2026 Q3 - 2028 Q3)
    dateFormat  YYYY-MM
    axisFormat  %Y-%m

    section v1.0 (已发布)
    v1.0.0 稳定基线                :milestone, 2026-08, 0d

    section v1.1 (Q4 2026)
    HybridCache                    :2026-09, 60d
    多租户统一抽象                  :2026-09, 60d
    Inbox Pattern                  :2026-10, 45d
    v1.1.0 GA                      :milestone, 2026-11, 0d

    section v1.2 (Q1 2027)
    Wolverine 集成                 :2026-12, 90d
    Carter 适配                    :2027-01, 30d
    Saga 短事务                    :2027-01, 45d
    v1.2.0 GA                      :milestone, 2027-02, 0d

    section v2.0 (2027 Q3)
    Event Sourcing (Marten)        :2027-03, 120d
    Distributed Saga               :2027-04, 90d
    Native AOT 支持                :2027-05, 90d
    v2.0.0 GA                      :milestone, 2027-08, 0d

    section v2.x 维护
    v2.0.x 补丁                    :2027-08, 365d

    section v3.0 (2028 Q3)
    Service Mesh                   :2027-09, 270d
    跨语言 SDK                     :2027-12, 180d
    AI 辅助建模                    :2028-01, 180d
    插件市场                       :2028-02, 180d
    v3.0.0 GA                      :milestone, 2028-08, 0d
```

### 关键里程碑一览

| 里程碑 | 目标日期 | 状态 |
|--------|---------|------|
| ✅ **v1.0 GA** | **2026-08-08** | **已发布** 🎉 |
| 🎯 v1.1 GA | 2026-11-15 | 计划 |
| 🎯 v1.2 GA | 2027-02-28 | 计划 |
| 🎯 v1.3 / v1.4 | 2027-Q2 | 计划 |
| 🎯 **v2.0 GA** | **2027-Q3** | **目标** |
| 🎯 v2.x 维护 | 2027-Q3 ~ 2028-Q3 | 持续 |
| 🔮 **v3.0 GA** | **2028-Q3** | 愿景 |

---

## 🏛️ 战略方向

### 三大原则

1. **稳定优先** — v1.0 起公开 API 锁定,只追加不破坏
2. **社区驱动** — 重大决策 GitHub Discussions 投票
3. **MIT 永久** — 永不商业化,100% 开源

### 三大能力

| 能力 | v1.0 | v1.1 | v1.2 | v2.0 | v3.0 |
|------|------|------|------|------|------|
| **DDD 战术模式** | ✅ 全集 | + 完善 | + 完善 | + ES | + AI |
| **微服务能力** | ✅ Aspire | + 多租户 | + Saga | + 分布式 Saga | + Service Mesh |
| **可观测性** | ✅ OpenTelemetry | + 完善 | + 完善 | + 完善 | + Mesh Tracing |
| **性能** | .NET 10 | + HybridCache | + Wolverine | + Native AOT | + 极致优化 |
| **AI 辅助** | MCP Server | + 完善 | + 完善 | + AI 建模 | + 完整 AI |

### 三大用户承诺

| 承诺 | 说明 |
|------|------|
| 🔒 **API 稳定** | v1.0 起的公开 API 在 1.x 内不破坏 |
| 🛡 **LTS 支持** | 每个 v1.x / v2.x / v3.x 维护 12+ 个月 |
| 🤝 **社区公平** | 任何贡献者都能成为 Maintainer |

---

## ❌ 已经决定不做的事

> "**不做**"与"**做**"同样重要。下面这些方案经过社区充分讨论后被**明确放弃**:

| 方案 | 不做的原因 | 替代方案 |
|------|------------|----------|
| ❌ **集成 MassTransit** | 生态太重(v9 还要商业化);与 Wolverine 功能重叠 | Wolverine 承担"消息总线 + Outbox + Saga" |
| ❌ **集成 CAP** | 与 Wolverine Outbox 功能重复 | 用户如需 CAP 可独立引入 |
| ❌ **绑定 RabbitMQ** | 强绑定会限制用户选型 | 提供 `IMessageBus` 抽象,让用户选 RabbitMQ / Kafka / SQS / ASB |
| ❌ **做工作流引擎** | 业务复杂度高;Saga 已能覆盖 80% 场景 | 用 Saga + Wolverine 状态机 + 外部 Temporal/Step Functions |
| ❌ **做 UI 框架** | 偏离"后端 DDD 框架"定位 | 推荐 Blazor / Razor / React,用户自选 |
| ❌ **ORM 抽象层** | 强制用户接受"最小公分母" | 明确推荐 EF Core 10(唯一主线) |
| ❌ **自研 ID 生成器** | UUIDv7 已足够好 | .NET 9+ `Guid.CreateVersion7()` |
| ❌ **支持 .NET Framework** | .NET Framework 4.8 已停止功能更新 | 仅支持 .NET 10+ |
| ❌ **支持 .NET Standard 2.0** | 阻碍 C# 14 / .NET 10 新特性 | 仅支持 .NET 10+ |
| ❌ **强制 Wolverine** | 用户可能想用 MediatR | 编译期选择 `UseMediatR()` 或 `UseWolverine()` |
| ❌ **强制 Event Sourcing** | 不是所有项目都适合 | ES 是可选能力,默认仍是"状态 + 事件" |
| ❌ **做商业版** | 违背 MIT 承诺 | 通过商业支持合作伙伴提供咨询 |

**如何提出"不做"的提案**:
- 在 [GitHub Discussions](https://github.com/dddjnet/dddjnet/discussions/categories/rfcs) 发起 RFC
- 至少 3 位核心维护者 + 1 个月社区讨论期
- 通过后写进本节"已经决定不做的事",避免反复讨论

---

## 🤝 如何参与

### 1. 投票决定优先级 🗳️

- 在 [GitHub Discussions · 投票](https://github.com/dddjnet/dddjnet/discussions/categories/polls) 区发起或参与投票
- 每个投票至少开放 14 天
- 投票结果由核心团队评审后纳入下一个版本

### 2. RFC 流程 📜

**RFC(Request for Comments)** 用于提出"破坏性变更"或"重大功能"。

| 阶段 | 时间 | 动作 |
|------|------|------|
| **Stage 0** | 第 1 周 | 在 Discussions · RFCs 发起提案 |
| **Stage 1** | 第 2-3 周 | 社区讨论、修订 |
| **Stage 2** | 第 4 周 | 核心团队评审 |
| **Stage 3** | 第 5 周 | 最终投票(≥ 3 位核心维护者同意) |
| **Stage 4** | 实施 | 写进 Milestone + 分配 Owner |

### 3. 月度 Office Hours 🎙️

| 项 | 详情 |
|----|------|
| **时间** | 每月最后一个周三 20:00 (UTC+8) |
| **平台** | 腾讯会议 + Bilibili 直播 |
| **议程** | 上月进展 + 本月计划 + 社区问答 + Live Coding |
| **纪要** | 发布到 [Discussions · Office Hours](https://github.com/dddjnet/dddjnet/discussions/categories/office-hours) |

### 4. 贡献者等级 🏅

| 等级 | 标准 | 权益 |
|------|------|------|
| 🌱 **Contributor** | 1+ PR merged | GitHub 仓库 Collaborator |
| 🌿 **Regular** | 5+ PR merged / 3 个月内活跃 | `@Regular` 标签、Office Hours 邀请 |
| 🌳 **Maintainer** | 核心维护者提名 + 投票 | 合并权限、RFC 投票权 |
| 🏆 **Steering Committee** | 长期战略决策 | 项目方向决策权 |

详见 [CONTRIBUTING-GUIDE.md](./CONTRIBUTING-GUIDE.md)。

### 5. 行为准则 📋

- 遵守 [Contributor Covenant 2.1](https://www.contributor-covenant.org/zh-cn/version/2/1/code_of_conduct/)
- 友好、包容、专业
- 任何违规 → 核心团队 7 天内处理

---

## 📎 附录

### A. 已发布版本表

| 版本 | 发布时间 | 类型 | 关键变更 |
|------|---------|------|---------|
| v0.1.0 | 2025-09 | 内测 | DDD 基础积木 |
| v0.2.0 | 2025-12 | 集成 | .NET Aspire 编排 |
| v0.3.0 | 2026-04 | 微服务 | 多服务模板、YARP 网关初版 |
| v0.4.0 | 2026-07 | 事件 | Outbox 模式、领域事件自动派发 |
| **v1.0.0** | **2026-08-08** | **GA 🎉** | **稳定基线、6 个教程、MCP Server** |

### B. 当前在做的功能(GitHub Projects)

| 项目板 | 链接 | 状态 |
|--------|------|------|
| 🎯 [v1.1 HybridCache + 多租户 + Inbox](https://github.com/dddjnet/dddjnet/projects/8) | — | 计划 |
| 🔧 [v1.2 Wolverine + Carter](https://github.com/dddjnet/dddjnet/projects/9) | — | 计划 |
| 🌌 [v2.0 Event Sourcing + Saga + AOT](https://github.com/dddjnet/dddjnet/projects/10) | — | 计划 |
| 🌐 [v3.0 Service Mesh + AI](https://github.com/dddjnet/dddjnet/projects/11) | — | 愿景 |
| 🐛 [Bug Triage](https://github.com/dddjnet/dddjnet/projects/6) | — | 持续 |
| 💡 [Backlog](https://github.com/dddjnet/dddjnet/projects/7) | — | 持续 |

### C. 长期 Backlog(按主题)

#### C.1 性能与基准

- ⚡ [BL-001] Wolverine 性能基准(与 MediatR / MassTransit 对比)
- ⚡ [BL-002] 冷启动时间(NativeAOT 目标 < 100ms)
- ⚡ [BL-003] P99 延迟基准报告

#### C.2 安全

- 🔒 [BL-010] OWASP API Top 10 自检
- 🔒 [BL-011] CVE 自动扫描集成(Dependabot + CodeQL)
- 🔒 [BL-012] 安全公告 RSS 订阅

#### C.3 文档与社区

- 📚 [BL-020] 中文文档站 SEO 优化
- 📚 [BL-021] 英文文档 100% 翻译
- 📚 [BL-022] 视频教程季度更新计划
- 📚 [BL-023] 年度 DDDJNet 大会

#### C.4 工具链

- 🛠 [BL-030] VS 扩展(聚合根 / 值对象生成器)
- 🛠 [BL-031] Rider 插件
- 🛠 [BL-032] `dotnet new dddjnet-*` 模板完整化
- 🛠 [BL-033] Architecture 验证 CLI(NetArchTest + ArchUnitNET)

#### C.5 集成与生态

- 🔌 [BL-040] Kubernetes Helm Chart 完整化
- 🔌 [BL-041] Terraform / Pulumi 模块
- 🔌 [BL-042] GitHub Actions / GitLab CI 模板
- 🔌 [BL-043] ArgoCD Application Set
- 🔌 [BL-044] Service Mesh 集成(Linkerd / Istio)

#### C.6 高级模式

- 🧠 [BL-050] Process Manager 模式示例
- 🧠 [BL-051] Choreography Saga 示例
- 🧠 [BL-052] BFF(Backend for Frontend)模式
- 🧠 [BL-053] Sidecar 模式
- 🧠 [BL-054] Bulkhead 模式库

### D. 关键链接

- 📦 **NuGet**：[nuget.org/profiles/dddjnet](https://www.nuget.org/profiles/dddjnet)
- 💻 **GitHub**：[github.com/dddjnet/dddjnet](https://github.com/dddjnet/dddjnet)
- 📖 **文档站**：[docs.dddjnet.dev](https://docs.dddjnet.dev)(计划中)
- 💬 **Discussions**：[github.com/dddjnet/dddjnet/discussions](https://github.com/dddjnet/dddjnet/discussions)
- 🐛 **Issues**：[github.com/dddjnet/dddjnet/issues](https://github.com/dddjnet/dddjnet/issues)
- 🎙 **Office Hours**:每月最后周三 20:00 (UTC+8)
- 📺 **Bilibili**:[space.bilibili.com/dddjnet](https://space.bilibili.com/dddjnet)(计划中)
- 🐦 **X / Twitter** :[@dddjnet](https://twitter.com/dddjnet)
- 💼 **商业支持**:[enterprise@dddjnet.dev](mailto:enterprise@dddjnet.dev)

### E. 关键里程碑一览

| 里程碑 | 目标日期 | 状态 |
|--------|---------|------|
| ✅ v0.1 DDD 基础 | 2025-09 | 完成 |
| ✅ v0.2 Aspire 集成 | 2025-12 | 完成 |
| ✅ v0.3 多服务 | 2026-04 | 完成 |
| ✅ v0.4 事件总线 | 2026-07 | 完成 |
| ✅ **v1.0 GA** | **2026-08-08** | **完成** 🎉 |
| 🎯 v1.1 HybridCache + 多租户 | 2026-11 | 计划 |
| 🎯 v1.2 Wolverine + Saga | 2027-02 | 计划 |
| 🎯 **v2.0 ES + Saga + AOT** | **2027-Q3** | **目标** |
| 🔮 **v3.0 Service Mesh** | **2028-Q3** | 愿景 |

---

## 📜 变更策略

- **次版本号**(1.x.0 → 1.x+1.0):可能引入新功能,但**不破坏公开 API**
- **修订号**(1.0.x → 1.0.x+1):仅 bug 修复、文档更新,不改公开 API
- **预发布版本**(1.1.0-preview.1):可在 NuGet 订阅 `*-prerelease` 获取最新特性
- **v1.0 之后**:严格遵守 [SemVer 2.0.0](https://semver.org/lang/zh-CN/),**仅追加**不破坏

详细变更记录:[CHANGELOG.md](../CHANGELOG.md)

---

## 📄 许可

本路线图文档采用 [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/deed.zh) 协议,欢迎转载、引用、演绎。

DDDJNet 框架本体采用 [MIT](https://opensource.org/licenses/MIT) 协议,永久免费。

---

<div align="center">

**路线图随社区反馈持续调整** · 最后更新 2026-08-08

---

## 🎯 2026-08-08 战略刷新(基于 4 份深度研究报告)

> 本节汇总 2026-08-08 完成的 4 份深度研究(共 5.7 万字)对路线图的影响。详见:
> - [📊 框架竞争性研究](./2026-DDDJNet-Framework-Competitive-Research.md)
> - [📊 .NET 10 + Aspire 13 最佳实践](./2026-NET10-Aspire-Best-Practices-Research.md)
> - [📊 微服务 / 分布式系统研究](./2026-Microservices-Distributed-Systems-Research.md)
> - [📊 GitHub Star 增长研究](./2026-GitHub-Star-Growth-Research.md)

### P0 紧急行动(本周-本月,所有贡献者聚焦)

| 行动 | 来源 | 预期收益 |
|------|------|---------|
| 🔴 **实现 Wolverine 适配器**(`WolverineHandlerAdapter` + `IMediator` 抽象) | 竞争研究 §6 | 化解 MediatR RPL 1.5 商业化风险,提供 70× 性能选项 |
| 🔴 **EF Core 10 `ComplexProperty().ToJson()` 重构 ValueObject** | .NET 10 研究 §4 | 持久化代码减半,性能提升 |
| 🔴 **Show HN 发布 + 中文社区 5 篇长文** | Star 增长研究 §3 | 推动 Star 0 → 1K |
| 🔴 **CapDashboard 风格的 Outbox 监控仪表盘**(挂载 Scalar) | 竞争研究 §6 | 解决"Outbox 看不到"运维痛点 |

### P1 重要改进(下季度,2026 Q4 ~ 2027 Q1)

| 行动 | 来源 | 预期收益 |
|------|------|---------|
| 🟡 **Vertical Slice Architecture 项目模板**(`dddjnet new slice -n Order`) | 竞争研究 §6 | 覆盖"特性团队"场景,与 ABP 拉开差异 |
| 🟡 **Saga 模式(SagaStateMachine + Choreography 两种风格)** | 微服务研究 §4 | 分布式事务标准方案 |
| 🟡 **C# 14 `field` 关键字 + extension block 重构 ValueObject/Maybe/Result** | .NET 10 研究 §3 | 代码量 -30% |
| 🟡 **OpenTelemetry 1.10+ 完整集成**(OTel Collector + Tempo + Grafana 模板) | 微服务研究 §6 | 生产可观测性标准化 |
| 🟡 **HybridCache 全面替换 IMemoryCache + IDistributedCache** | .NET 10 研究 §5 | 防雪崩 + 70% 性能提升 |
| 🟡 **多租户:Schema-per-tenant 模式** + 迁移工具 | 竞争研究 §6 | 满足中型 SaaS 需求 |

### P2 长期演进(2027 整年)

| 行动 | 来源 | 预期收益 |
|------|------|---------|
| 🟢 **Event Sourcing 框架**(MartenDB 风格 + Snapshot) | 微服务研究 §6 | 完整 ES 能力 |
| 🟢 **NativeAOT 容器镜像**(12MB / 38ms 启动) | 微服务研究 §7 | K8s Serverless 部署 |
| 🟢 **20 位 .NET KOL 1v1 合作** | Star 增长研究 §5 | 推动 Star 1K → 5K |
| 🟢 **awesome-* 收录 10 个 List** | Star 增长研究 §4 | 长期 SEO 流量 |
| 🟢 **Service Mesh 适配**(Linkerd + Dapr) | 微服务研究 §3 | v3.0 核心 |
| 🟢 **多语言 SDK**(TypeScript / Go) | 竞争研究 §6 | 跨语言生态 |

### 关键结论

- **DDDJNet 已具备"第一梯队基线"**:AggregateRoot / ValueObject / Result / Outbox / NetArchTest / 强类型 ID / 缓存 / 限流 / 多租户骨架 / API 版本控制 / Scalar 文档 / MCP 工具。
- **最大短板**:可观测性仪表盘、ABP 级模块化、Wolverine 级编译期优化、中文社区运营。
- **最大机会**:2025-07 MediatR 商业化 + .NET 10 GA + Aspire 13 GA 三重利好,DDDJNet 有机会吃下 5-10% 的"逃离 MediatR/ABP" 流量。
- **最大风险**:Wolverine 等更轻量框架抢占"超轻 DDD 模板"心智 → DDDJNet 必须明确定位"中等规模生产可用 DDD 框架"。

---

📮 任何建议 → [Discussions](https://github.com/dddjnet/dddjnet/discussions) 或邮件 [roadmap@dddjnet.dev](mailto:roadmap@dddjnet.dev)

[⬅️ 返回 README](../README.md) · [📚 架构详解](./ARCHITECTURE.md) · [🏃 快速上手](./GETTING-STARTED.md) · [🤝 贡献指南](./CONTRIBUTING-GUIDE.md)

⭐ **你的 Star 是 DDDJNet 持续演进的最大动力** ⭐

</div>
