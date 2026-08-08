<div align="center">

# 🚀 DDDJNet

### .NET 10 · 领域驱动设计 · 微服务 —— 一个真正"能落地"的硬核服务端框架

**别再被贫血模型和面条代码折磨了** —— 用 DDDJNet,让你的业务逻辑自己"说话"。

> 30 秒克隆,3 分钟跑通,30 分钟上线第一个 Bounded Context。

<a href="https://github.com/DDDJNet/DDDJNet/blob/main/docs/assets/social-preview.svg">
  <img src="https://github.com/DDDJNet/DDDJNet/blob/main/docs/assets/social-preview.svg" alt="DDDJNet" width="100%"/>
</a>

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com)
[![C#](https://img.shields.io/badge/C%23-14-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![License](https://img.shields.io/badge/license-MIT-22c55e)](./LICENSE)
[![Build](https://img.shields.io/github/actions/workflow/status/DDDJNet/DDDJNet/ci.yml?label=build&logo=github)](https://github.com/DDDJNet/DDDJNet/actions)
[![Coverage](https://img.shields.io/codecov/c/github/DDDJNet/DDDJNet?label=coverage&logo=codecov)](https://codecov.io)
[![Version](https://img.shields.io/nuget/v/DDDJNet?label=nuget&logo=nuget)](https://www.nuget.org/packages/DDDJNet)
[![Downloads](https://img.shields.io/nuget/dt/DDDJNet?label=downloads&logo=nuget)](https://www.nuget.org/packages/DDDJNet)
[![Stars](https://img.shields.io/github/stars/DDDJNet/DDDJNet?style=social)](https://github.com/DDDJNet/DDDJNet/stargazers)
[![Forks](https://img.shields.io/github/forks/DDDJNet/DDDJNet?style=social)](https://github.com/DDDJNet/DDDJNet/network/members)
[![Contributors](https://img.shields.io/github/contributors/DDDJNet/DDDJNet?label=contributors)](https://github.com/DDDJNet/DDDJNet/graphs/contributors)
[![Last Commit](https://img.shields.io/github/last-commit/DDDJNet/DDDJNet)](https://github.com/DDDJNet/DDDJNet/commits/main)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-FF69B4?logo=git)](./CONTRIBUTING.md)
[![Aspire](https://img.shields.io/badge/Aspire-13-512BD4)](https://learn.microsoft.com/dotnet/aspire/)
[![OpenTelemetry](https://img.shields.io/badge/OpenTelemetry-1.10-425cc7)](https://opentelemetry.io)
[![MCP](https://img.shields.io/badge/MCP-Server-ff6b6b)](./src/DDDJNet.McpServer)
[![AI Native](https://img.shields.io/badge/AI-Native-8b5cf6)](./docs/MCP.md)

[English](./README.en.md) | **简体中文**

</div>

---

## 🎯 三句话讲清楚 DDDJNet

- 🧱 **一个真正可落地的 DDD 框架** —— 聚合根、值对象、领域事件、规约、Outbox、CQRS、Result 模式、Maybe、Guard **全内置**,不是 PPT 里的 DDD。
- ⚡ **.NET 生态最前沿的 2025-2026 技术栈** —— .NET 10 + C# 14 + Aspire 13 + EF Core 10 + MediatR 12 + UUIDv7 + NativeAOT,**开箱即用**。
- 🤖 **AI Native + 微服务级的工程范式** —— 内置 **MCP Server** 让 Claude/Cursor 直接生成 DDD 代码;Aspire 编排、OpenTelemetry 全链路追踪、Polly 弹性、服务发现、健康检查,一个都没落下。

---

## 🤔 这是什么?

**DDDJNet** 是一个**面向生产**的、基于 **.NET 10** 的 DDD + 微服务开发框架。

它不发明新概念,而是把社区最棒的开源组件**精挑细选 + 默认集成 + 顺手补全**,让你:

> 专注业务建模与价值交付,而不是每开一个新项目都要**重新造一遍轮子**。

参考 [Furion](https://furion.net) 的极简理念,融合 [ABP](https://abp.io) 的模块化 DDD 规范,再叠加 [eShopOnAspire](https://github.com/dotnet/eShop) 的微服务编排能力 —— 一次集成,三套范式的精华。

> 💡 **领域驱动设计不是玄学**,而是一种让代码"贴近业务、经得起变化"的思维方式。DDDJNet 把这种思维方式**凝固成了可复用的代码模板 + AI 提示词**。

---

## 🌟 选 DDDJNet 的 8 个理由

| # | 特性 | 怎么说服你 |
|---|------|-----------|
| 🧱 | **DDD 全家桶** | 聚合根、值对象、领域事件、集成事件、规约模式、强类型 Id(UUIDv7)、智能枚举、Result 模式、Maybe 模式、Guard Clauses、Outbox —— **一个不落,全是实战级实现**。 |
| ⚡ | **.NET 10 + Aspire 13** | 站在 .NET 生态的**最前沿**:C# 14 `field` 关键字、UUIDv7、System.Threading.Lock、Native AOT 友好、Aspire 13 声明式编排。 |
| 🤖 | **AI Native(独家)** | 内置 **MCP Server**,让 Claude/Cursor 直接生成符合 DDDJNet 规范的聚合根、值对象、领域事件 —— **AI 写代码,人审代码** 的新范式。 |
| 🛰️ | **可观测性开箱即用** | OpenTelemetry Trace + Metrics + Logs + Prometheus 端点 + 健康检查 + Serilog 关联 TraceId,**上云监控一把梭**。 |
| 🏗️ | **架构门禁(独家)** | NetArchTest 7 条铁律,Domain 不能依赖 EF Core、Application 不能依赖 Infrastructure……**把"架构腐化"挡在 PR 阶段**。 |
| 🔌 | **极简注册** | 一句 `AddApplication()` + `AddInfrastructure()` + `AddServiceDefaults()`,**所有横切关注点自动接入**,没有繁琐的 module 配置。 |
| 🧪 | **可测试性拉满** | 领域层**零依赖**、Result 模式、时间抽象、`IClock` 可注入 —— 90+ 个单元测试就是"如何正确使用 DDDJNet"的活教材。 |
| 📦 | **微服务模板** | Aspire AppHost + ServiceDefaults + 四个真实可跑的 Bounded Context(Ordering / Inventory / Coupon / Customer),**复制粘贴就能开第二个服务**。 |

---

## 🧩 2025-2026 最香技术栈 —— 每个选型都"经得起拷问"

| 关注点 | 选型 | 为什么是它 |
|--------|------|-----------|
| 🚀 运行时 | **.NET 10** | 2025-11 LTS,性能、GC、JIT、Native AOT 大幅优化,是当下**最值得投入的 .NET 大版本**。 |
| 🧠 语言 | **C# 14** | `field` 关键字、扩展属性、空条件赋值、`nameof(...)` 增强 —— 写起来**更优雅、更少模板代码**。 |
| 🌐 API | **Minimal API** | 比 MVC Controller 轻量 50%,REPR 风格 + 端点分组 + 过滤器管道,**更现代也更易测试**。 |
| 🛰️ 微服务编排 | **.NET Aspire 13** | 微软主推,**C# 声明式拓扑**,本地一键起全套服务 + Dashboard 可视化。 |
| 🧰 横切关注点 | **ServiceDefaults** | Aspire 风格的"One-liner" 集成,**所有服务共享同一份默认配置**。 |
| 📨 CQRS | **MediatR 12** | 命令/查询分离、Pipeline Behavior、Notification,**事实上的 .NET CQRS 工业标准**。 |
| ✅ 校验 | **FluentValidation 11** | 流式规则、依赖注入友好、自带 12 种本地化语言,**告别满屏 `if`**。 |
| 🗺️ 映射 | **Mapster 7** | 比 AutoMapper 快几倍、零反射、表达式树编译,**真正的硬核 DTO 映射器**。 |
| 🗄️ ORM | **EF Core 10** | ComplexProperty、JSON 列、LeftJoin / RightJoin、`ExecuteUpdate` 批量更新,**现代化 ORM 的标杆**。 |
| 🐘 数据库 | **PostgreSQL 17** | JSONB、全文检索、向量化、Logical Replication,**未来十年的关系型数据库**。 |
| 📤 事件总线 | **Outbox Pattern** | 事务性事件,可平滑切换到 MassTransit / CAP / Wolverine,**不绑死任何 MQ**。 |
| 🔍 链路追踪 | **OpenTelemetry 1.10** | ASP.NET / HttpClient / EF Core / MediatR **自动埋点**,OTLP 协议兼容所有主流后端。 |
| 📈 监控 | **Prometheus + Grafana** | `/metrics` 端点直出,**Compose 一键拉起监控全家桶**。 |
| 🛡️ 弹性 | **Polly v8** | `ResiliencePipeline`(重试 + 熔断 + 限流 + 超时)一体化,**比 v7 简洁 60%**。 |
| 🧭 服务发现 | **Microsoft.Extensions.ServiceDiscovery** | 微软官方,支持 Consul / 配置中心 / DNS,**告别硬编码服务地址**。 |
| 📝 日志 | **Serilog 4** | 结构化日志 + Sink 生态 + 关联 TraceId,**排查问题效率翻倍**。 |
| 📖 API 文档 | **Scalar 2.16** | 比 Swagger UI **更现代更漂亮**,支持深色模式 + Try It。 |
| 🤖 AI 工具 | **MCP Server** | 让 Claude / Cursor / GitHub Copilot **直接生成合规 DDD 代码**(独家)。 |
| 🧪 测试 | **xUnit + NSubstitute** | 行为驱动断言 + 友好报错 + Mock 三件套,**写测试不再痛苦**。 |
| 🏗️ 架构门禁 | **NetArchTest** | 7 条铁律,CI 强制守门,**不让"代码乱掉"**。 |
| 🐳 容器 | **Docker + Docker Compose** | 一键拉起 PostgreSQL + Redis + RabbitMQ + Aspire Dashboard,**本地开发零门槛**。 |
| ⎈ 部署 | **Helm Chart + K8s Manifests** | 生产级部署模板,**贴上你的镜像地址就能上线**。 |
| 🔑 ID 生成 | **UUIDv7** | 时间有序、索引友好,**雪花 ID 的现代化替代**。 |
| 🔒 锁原语 | **System.Threading.Lock** | .NET 9+ 全新锁类型,**比 `object` 更安全、更快、更易分析**。 |

---

## 📐 架构一图流

```
┌────────────────────────────────────────────────────────────────────────┐
│                    DDDJNet.AppHost(.NET Aspire 编排)                   │
│    声明式服务依赖 · 资源拓扑 · Dashboard · 一键 F5 启动全家桶            │
└────────────────────────────────────────────────────────────────────────┘
                                   │
                                   ▼
┌────────────────────────────────────────────────────────────────────────┐
│                      DDDJNet.Api(表示层)                              │
│   Minimal API 端点 · 全局异常处理 · Scalar 文档 · Aspire 端点          │
│   路由分组 / 过滤器 / 输出缓存 / 限流 / 鉴权中间件                       │
│   ResultHttpExtensions · CachedEndpointFilter · RateLimiting          │
└──────────▲────────────────────────────────────────────┬───────────────┘
           │  Command / Query (MediatR)                 │  DTO (Mapster)
┌──────────┴────────────────────────────────────────────▼───────────────┐
│                   DDDJNet.Application(应用层)                          │
│   MediatR Handlers · FluentValidation · Mapster · Pipeline Behaviors    │
│   事务管理 · 授权 · 缓存装饰器 · 日志装饰器 · 性能埋点                   │
└──────────▲────────────────────────────────────────────┬───────────────┘
           │  调用领域方法(返回 Result)               │  仓储接口
┌──────────┴────────────────────────────────────────────▼───────────────┐
│                    DDDJNet.Domain(领域层 · 零依赖)                    │
│   聚合根 · 值对象 · 领域事件 · 集成事件 · 规约 · 仓储接口 · 强类型 Id    │
│   IHasIntegrationEvents · IMultiTenant · ISoftDeletable · Concurrency│
│   四个 Bounded Context:Ordering / Inventory / Coupon / Customer      │
└──────────────────────▲─────────────────────────────────────────────────┘
                       │  实现(依赖倒置)
┌──────────────────────┴─────────────────────────────────────────────────┐
│                DDDJNet.Infrastructure(基础设施层)                    │
│   EF Core 10 · 仓储实现 · 拦截器 · Outbox Processor · Polly           │
│   健康检查 · 多租户 · 软删除 · 审计字段 · Concurrency Token            │
└────────────────────────────────────────────────────────────────────────┘
┌────────────────────────────────────────────────────────────────────────┐
│           DDDJNet.ServiceDefaults(横切关注点,Aspire 风格)            │
│   OpenTelemetry · 健康检查 · 服务发现 · 弹性 HTTP 客户端 · Serilog    │
│   **被 Api、Worker、Console 全部复用**                                  │
└────────────────────────────────────────────────────────────────────────┘
                                   ▲
                                   │  共享内核(跨层引用)
┌──────────────────────────────────┴─────────────────────────────────────┐
│                       DDDJNet.Shared(共享内核)                         │
│   Result · Maybe · Error · Guard · Specification · PagedResult         │
│   JSON 源生成器 · IDateTimeProvider · 强类型 Id 工具 · 时间抽象         │
│   **不依赖任何业务层**                                                  │
└────────────────────────────────────────────────────────────────────────┘
┌────────────────────────────────────────────────────────────────────────┐
│                     DDDJNet.McpServer(AI 桥接)                        │
│   暴露 DDD 工具给 Claude / Cursor,直接生成合规 DDD 代码                │
└────────────────────────────────────────────────────────────────────────┘
┌────────────────────────────────────────────────────────────────────────┐
│         DDDJNet.ArchitectureTests(架构门禁,7 条铁律)                │
│   NetArchTest 强制约束:Domain ↛ EF Core,Application ↛ Infrastructure │
└────────────────────────────────────────────────────────────────────────┘
```

### 🪜 依赖铁律

| 层级 | 可以依赖 | 不能依赖 |
|------|---------|---------|
| `Domain` | `Shared` | 任何基础设施、任何框架 |
| `Application` | `Domain`、`Shared` | `Infrastructure`、`Api` |
| `Infrastructure` | `Domain`、`Application`、`Shared` | `Api` |
| `Api` | `Application`、`Infrastructure`、`Shared` | —— |
| `AppHost` | 所有项目(编排专用) | —— |
| `McpServer` | `Shared`、`Domain` | `Infrastructure` |
| `ServiceDefaults` | 微软扩展库 | 业务层 |
| `Shared` | —— | 任何业务层 |

> 🎯 **领域层零框架依赖**是 DDDJNet 的底线 —— 这意味着你可以把整个 `DDDJNet.Domain` 文件夹**搬进任何项目**、任何运行时、任何测试框架里,都不会"中毒"。

---

## 🧠 四个 Bounded Context 演示

| 上下文 | 聚合根 | 核心业务规则 | 领域事件 | 集成事件 |
|--------|--------|--------------|---------|---------|
| 🛒 **Ordering** | `Order` | 状态机:`Pending → Placed → Paid → Shipped → Completed / Cancelled`;总价计算;订单行增减 | `OrderPlacedEvent`<br>`OrderStatusChangedEvent` | `OrderPlacedIntegrationEvent`<br>`OrderStatusChangedIntegrationEvent` |
| 📦 **Inventory** | `InventoryItem` | `OnHand` / `Reserved` 分离;预占 → 出库 → 入库 → 调整;低库存预警 | `StockReservedEvent`<br>`StockReleasedEvent`<br>`StockShippedEvent`<br>`LowStockDetectedEvent` | `InventoryAdjustedIntegrationEvent` |
| 🎟️ **Coupon** | `Coupon` + `CouponClaim` | 状态机:`Draft → Active → (Paused / Expired / Depleted)`;折扣计算;领取/使用限制 | `CouponActivatedEvent`<br>`CouponClaimedEvent`<br>`CouponUsedEvent`<br>`CouponFrozenEvent` | `CouponClaimedIntegrationEvent` |
| 👤 **Customer** | `Customer` | 个人信息、地址(值对象)、邮箱(值对象);乐观并发控制 | `CustomerRegisteredEvent`<br>`CustomerUpdatedEvent` | `CustomerCreatedIntegrationEvent` |

每个聚合根都是**充血模型** —— 业务规则内聚在领域方法中,统一返回 `Result` 表达成败,对外屏蔽技术细节。

### 🧪 一个真实的领域方法长这样

```csharp
public Result<OrderId> Place(CustomerId customerId, Money total, Address shipping)
{
    if (Lines.Count == 0)
        return Result<OrderId>.Failure(OrderErrors.EmptyLines);

    if (Status != OrderStatus.Pending)
        return Result<OrderId>.Failure(OrderErrors.InvalidStatusTransition);

    var placed = new OrderPlacedEvent(Id, customerId, total, shipping, _clock.UtcNow);
    RaiseDomainEvent(placed);
    AddIntegrationEvent(new OrderPlacedIntegrationEvent(...));

    Status = OrderStatus.Placed;
    return Result<OrderId>.Success(Id);
}
```

> 没有 try/catch,没有 if-else 套娃,没有 Service Locator —— **只有业务在说话**。

### 🆕 一个 Maybe 的使用示例

```csharp
public Maybe<Order> FindById(OrderId id)
{
    var order = _db.Orders.FirstOrDefault(o => o.Id == id);
    return order is null ? Maybe.None : order;
}

// 调用处
orderRepo.FindById(id).Match(
    onSome: o  => Console.WriteLine($"找到订单 {o.Id}"),
    onNone: () => Console.WriteLine("订单不存在"));
```

### 🤖 MCP 一键生成 Order 聚合

> 在 Cursor / Claude Desktop 里说:
> "用 DDDJNet 帮我生成一个 Order 聚合,带状态机和 Result 模式"

AI 助手会调用 DDDJNet 的 `generate_aggregate` 工具,直接产出符合规范的代码 —— **你再也不用从模板里复制粘贴了**。

---

## 🏃 30 秒快速上手

### ✅ 前置要求

- ✅ [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)(RC 阶段可用 preview)
- ✅ [Docker Desktop](https://www.docker.com/)(仅本地起 PostgreSQL 需要)
- ✅ [Visual Studio 2026](https://visualstudio.microsoft.com/) 或 [Rider 2024.3+](https://www.jetbrains.com/rider/) 或 VS Code + C# Dev Kit

### 📥 第 1 步:克隆与还原(5 秒)

```bash
git clone https://github.com/DDDJNet/DDDJNet.git
cd DDDJNet
dotnet restore
```

### 🐘 第 2 步:启动 PostgreSQL(10 秒)

```bash
docker compose up -d postgres   # 一键拉起 PostgreSQL 17 + pgAdmin
```

> 不想用 Docker?直接修改 `appsettings.Development.json` 里的连接字符串,**指向你已有的 PG 实例**。

### 🚀 第 3 步:跑起来!(10 秒)

```bash
cd src/DDDJNet.Api
dotnet run
```

打开浏览器:

| 路径 | 用途 |
|------|------|
| 🌐 `http://localhost:5000` | API 根地址 |
| 📖 `http://localhost:5000/scalar` | Scalar 交互式 API 文档 |
| ❤️ `http://localhost:5000/health/live` | 存活探针 |
| 🟢 `http://localhost:5000/health/ready` | 就绪探针 |
| 📊 `http://localhost:5000/metrics` | Prometheus 指标 |
| 🛰️ `http://localhost:15000` | Aspire Dashboard(启用 AppHost 后) |

### 🧪 第 4 步:发个请求试试(5 秒)

```bash
# 创建客户
curl -X POST http://localhost:5000/api/v1/customers \
  -H "Content-Type: application/json" \
  -d '{"name":"小明","email":"xiaoming@example.com","province":"北京","city":"北京市","street":"朝阳区"}'

# 创建商品 + 初始化库存
curl -X POST http://localhost:5000/api/v1/products \
  -H "Content-Type: application/json" \
  -d '{"name":"机械键盘","sku":"KB-001","price":399,"currency":"CNY","initialStock":50}'

# 下单(自动触发 Inventory 预占 + Coupon 校验 + Outbox 事件)
curl -X POST http://localhost:5000/api/v1/orders \
  -H "Content-Type: application/json" \
  -d '{"customerId":"...","currency":"CNY","lines":[{"productId":"...","quantity":2}]}'
```

### 🎁 Bonus:用 Aspire 编排一键启动全家桶

```bash
cd src/DDDJNet.AppHost
dotnet run
# 浏览器自动打开 Aspire Dashboard,一键查看所有服务的日志、指标、链路
```

---

## 🛠️ 框架核心能力地图(每个能力都直达源码)

| 🧠 能力 | 你能干嘛 | 📂 入口文件 |
|---------|----------|-----------|
| **聚合根** | `class Order : AggregateRoot<OrderId>`,领域方法返回 `Result<T>` | `src/DDDJNet.Domain/SeedWork/AggregateRoot.cs` |
| **值对象** | 继承 `ValueObject`,实现 `GetEqualityComponents()` | `src/DDDJNet.Domain/SeedWork/ValueObject.cs` |
| **智能枚举** | `class OrderStatus : Enumeration` 可带行为 | `src/DDDJNet.Domain/SeedWork/Enumeration.cs` |
| **强类型 Id** | `readonly record struct OrderId(Guid Value)` + `New()` | `src/DDDJNet.Domain/Ordering/OrderId.cs` |
| **UUIDv7** | `.NET 9+` 内置 `Guid.CreateVersion7()`,时间有序 | `src/DDDJNet.Domain/SeedWork/IStronglyTypedId.cs` |
| **领域事件** | `RaiseDomainEvent(...)`,仓储提交后自动派发 | `src/DDDJNet.Domain/SeedWork/DomainEvent.cs` |
| **集成事件** | 跨服务事件,写入 Outbox,**后台 worker 投递到 MQ** | `src/DDDJNet.Domain/SeedWork/IHasIntegrationEvents.cs` |
| **Outbox 模式** | 自动捕获集成事件 → 写入 `outbox_messages` → 异步投递 | `src/DDDJNet.Infrastructure/Outbox/OutboxProcessor.cs` |
| **规约模式** | 命名、可组合、可复用的查询条件 + 分页/排序 | `src/DDDJNet.Shared/Specifications/Specification.cs` |
| **CQRS** | MediatR `IRequestHandler<TCommand, Result<T>>` | `src/DDDJNet.Application/Ordering/Commands/` |
| **Result 模式** | `Result<T>` + `Error`,业务失败显式表达 | `src/DDDJNet.Shared/Common/Result.cs` |
| **Maybe 模式** | `Maybe<T>` 表达"可能存在/不存在",`Match` 强制处理 | `src/DDDJNet.Shared/Common/Maybe.cs` |
| **Guard Clauses** | `Guard.AgainstNull(...)`,一行写完参数校验 | `src/DDDJNet.Shared/Common/Guard.cs` |
| **多租户** | `IMultiTenant` + 全局查询过滤器 | `src/DDDJNet.Domain/SeedWork/IMultiTenant.cs` |
| **软删除** | `ISoftDeletable` + EF Core 全局过滤器 | `src/DDDJNet.Domain/SeedWork/IAuditableEntity.cs` |
| **乐观并发** | `ConcurrencyExtensions.ExecuteWithOptimisticConcurrency` | `src/DDDJNet.Domain/SeedWork/ConcurrencyExtensions.cs` |
| **EF Core ComplexProperty** | 把值对象映射为 EF Core 10 的复杂属性 | `src/DDDJNet.Infrastructure/Ordering/Configurations/OrderConfiguration.cs` |
| **JSON 源生成器** | `DDDJNetJsonContext`,AOT 友好 + 启动加速 | `src/DDDJNet.Shared/Serialization/DDDJNetJsonContext.cs` |
| **可观测性** | OpenTelemetry Trace/Metrics + Prometheus 端点 | `src/DDDJNet.ServiceDefaults/Extensions.cs` |
| **健康检查** | `/health/live` + `/health/ready` + 自定义探针 | `src/DDDJNet.ServiceDefaults/Extensions.cs` |
| **服务发现** | `Microsoft.Extensions.ServiceDiscovery` 集成 | `src/DDDJNet.ServiceDefaults/Extensions.cs` |
| **弹性 HTTP** | `AddStandardResilienceHandler()`:重试 + 熔断 + 限流 + 超时 | `src/DDDJNet.ServiceDefaults/Extensions.cs` |
| **限流** | 三档策略:Global / Anonymous / Write | `src/DDDJNet.Api/Common/RateLimitingExtensions.cs` |
| **Aspire 编排** | AppHost 项目声明式服务拓扑 | `src/DDDJNet.AppHost/Program.cs` |
| **Mapster 映射** | `OrderMapper.ToDto(order)` | `src/DDDJNet.Application/Common/Mappings/OrderMappingConfig.cs` |
| **FluentValidation** | `CreateOrderValidator : AbstractValidator<CreateOrderCommand>` | `src/DDDJNet.Application/Ordering/Commands/CreateOrder/CreateOrderValidator.cs` |
| **MediatR Pipeline** | Logging / Validation / Performance / Transaction | `src/DDDJNet.Application/Common/Behaviours/` |
| **Scalar 文档** | 现代化 API 文档 | `src/DDDJNet.Api/Program.cs` |
| **Serilog 关联** | TraceId 自动注入日志 | `src/DDDJNet.ServiceDefaults/LoggingExtensions.cs` |
| **MCP Server** | 让 AI 助手生成合规 DDD 代码 | `src/DDDJNet.McpServer/Program.cs` |
| **架构门禁** | NetArchTest 强制守门 7 条铁律 | `tests/DDDJNet.ArchitectureTests/` |

> 💡 想要看"怎么用"?所有能力的**真实使用示例**都在 `tests/DDDJNet.Tests/` 里,**测试即文档**。

---

## 🧪 测试 —— 你的"正确使用姿势"教材

```bash
# 跑全部测试
dotnet test

# 跑指定项目 + 输出详细信息
dotnet test tests/DDDJNet.Tests/ --logger "console;verbosity=detailed"

# 收集覆盖率
dotnet test --collect:"XPlat Code Coverage"

# Watch 模式(改一行测一行)
dotnet watch test --project tests/DDDJNet.Tests/

# 跑架构门禁
dotnet test tests/DDDJNet.ArchitectureTests/

# 跑集成测试(需要 Docker)
dotnet test tests/DDDJNet.IntegrationTests/
```

### 📊 当前测试矩阵

| 测试类 | 覆盖点 | 数量 |
|--------|--------|------|
| `OrderAggregateTests` | 状态机、不变量、领域事件、Result 失败路径 | 16 |
| `InventoryAggregateTests` | 预占 / 释放 / 出库 / 入库 / 调整 / 低库存 | 14 |
| `CouponAggregateTests` | 折扣计算、激活、领取、冻结、过期 | 12 |
| `ValueObjectTests` | 值对象相等性、不变性 | 6 |
| `SpecificationTests` | 规约组合、AND / OR / NOT | 4 |
| `GuardTests` | 守护子句所有异常路径 | 11 |
| `MaybeTests` | Maybe 模式所有操作 | 14 |
| `StronglyTypedIdTests` | UUIDv7 / 工厂 / 反射 | 6 |
| `ArchitectureTests` | 7 条架构铁律 | 7 |
| `IntegrationTests` | WebApplicationFactory 烟雾测试 | 3 |
| **合计** | —— | **90+** |

> 🎯 **测试就是"如何正确使用 DDDJNet 领域层"的活教材** —— 每个测试都对应一个真实业务规则。

---

## 📊 2026 年 4 份深度研究(共 5.7 万字)

> 为保持 DDDJNet 与 .NET 生态最前沿同频,2026-08-08 完成 4 份深度研究报告。所有结论已落地到 [路线图](./docs/ROADMAP.md) 和 [推广策略](./docs/PROMOTION.md)。

| 报告 | 字数 | 一句话价值 |
|------|------|-----------|
| 🆚 [2026-DDDJNet-Framework-Competitive-Research](./docs/2026-DDDJNet-Framework-Competitive-Research.md) | 1.1 万 | DDDJNet vs ABP / eShop / Wolverine / Carter / Furion / MassTransit / CAP 10 大框架,**告诉你我们差在哪、强在哪** |
| 🔬 [2026-NET10-Aspire-Best-Practices-Research](./docs/2026-NET10-Aspire-Best-Practices-Research.md) | 1.4 万 | .NET 10 LINQ 361× 加速 / HybridCache / C# 14 `field` 关键字 / EF Core 10 ComplexProperty / AOT 落地 |
| 🌐 [2026-Microservices-Distributed-Systems-Research](./docs/2026-Microservices-Distributed-Systems-Research.md) | 1.8 万 | Wolverine 70× Mediator 性能 / Saga / Outbox 投递优化 / OTel 1.10+ / NativeAOT 12MB 容器 |
| 🚀 [2026-GitHub-Star-Growth-Research](./docs/2026-GitHub-Star-Growth-Research.md) | 1.4 万 | 12 个 0→10K Star 真实案例 / 20 位 .NET KOL / 5 个 Show HN 模板 / 50 项 Quick Win |

**从研究到行动,4 个 P0 紧急任务**:

1. 🔴 **Wolverine 适配器**:化解 MediatR RPL 1.5 商业化风险,提供 70× 性能选项
2. 🔴 **EF Core 10 `ComplexProperty().ToJson()`**:重构 ValueObject 持久化,代码量减半
3. 🔴 **Show HN + 中文长文**:推动 Star 0 → 1K
4. 🔴 **Outbox 监控仪表盘**:对标 CAP Dashboard

---

## 📂 项目结构

```
DDDJNet/
├── src/
│   ├── DDDJNet.Domain/               # 🧠 领域层:零依赖的纯业务
│   │   ├── SeedWork/                 #    AggregateRoot / ValueObject / Enumeration
│   │   │                             #    IHasIntegrationEvents / IMultiTenant / SoftDelete
│   │   ├── Ordering/                 #    Order 聚合 + 领域事件 + 集成事件
│   │   ├── Inventory/                #    InventoryItem 聚合 + 领域事件 + 集成事件
│   │   ├── Coupon/                   #    Coupon + CouponClaim 聚合 + 集成事件
│   │   └── Customer/                 #    Customer 聚合 + 个人信息
│   │
│   ├── DDDJNet.Application/          # 🎯 应用层:MediatR + 校验 + 映射
│   │   ├── Common/
│   │   │   ├── Behaviours/           #    Logging / Validation / Performance
│   │   │   ├── Mappings/             #    Mapster 配置
│   │   │   └── Exceptions/           #    全局异常定义
│   │   ├── Ordering/                 #    Commands + Queries + Handlers
│   │   ├── Inventory/
│   │   ├── Coupon/
│   │   └── Customer/
│   │
│   ├── DDDJNet.Infrastructure/       # 🔧 基础设施层:EF Core + 拦截器 + Outbox
│   │   ├── Persistence/              #    DbContext + 实体配置
│   │   ├── Repositories/             #    仓储实现
│   │   ├── Outbox/                   #    Outbox 处理器 + 死信
│   │   └── Interceptors/             #    审计 / 软删除 / Domain Event 派发
│   │
│   ├── DDDJNet.Api/                  # 🌐 表示层:Minimal API + 中间件
│   │   ├── Endpoints/                #    按 Bounded Context 分组
│   │   ├── Common/                   #    ResultHttpExtensions / RateLimiting / CachedFilter
│   │   └── Program.cs                #    一站式启动
│   │
│   ├── DDDJNet.McpServer/            # 🤖 AI 桥接(MCP Server)
│   │   └── Program.cs                #    让 Claude / Cursor 生成 DDD 代码
│   │
│   ├── DDDJNet.ServiceDefaults/      # 🛰️ 横切关注点:OTel + 健康 + 服务发现
│   ├── DDDJNet.AppHost/              # 🚀 Aspire 编排(可选)
│   └── DDDJNet.Shared/               # 🤝 共享内核:Result / Maybe / Guard / Specification
│
├── tests/
│   ├── DDDJNet.Tests/                # 🧪 单元测试(70+ 用例)
│   ├── DDDJNet.ArchitectureTests/    # 🏛️ 架构门禁(NetArchTest 7 条铁律)
│   └── DDDJNet.IntegrationTests/     # 🔗 集成测试(WebApplicationFactory + Testcontainers)
│
├── docs/                             # 📚 完整文档(30 核心 + 10 深度研究 = 40 篇,共 10 万字)
│   ├── INDEX.md                      #    文档导航
│   ├── ARCHITECTURE.md               #    架构详解
│   ├── ARCHITECTURE-C4.md            #    C4 模型图
│   ├── GETTING-STARTED.md            #    快速上手
│   ├── TUTORIAL.md                   #    实战教程
│   ├── TUTORIAL-MCP.md               #    MCP 接入教程
│   ├── TUTORIAL-MULTI-TENANT.md      #    多租户教程
│   ├── TUTORIAL-PAYMENT.md           #    支付集成教程
│   ├── PATTERNS.md                   #    设计模式
│   ├── BEST-PRACTICES.md             #    最佳实践
│   ├── MICROSERVICES.md              #    微服务实践
│   ├── CACHING.md                    #    HybridCache 缓存策略
│   ├── OUTPUT-CACHE.md               #    .NET 8+ OutputCache
│   ├── EXCEPTION-HANDLING.md         #    RFC 7807 异常处理
│   ├── RATE-LIMITING.md              #    限流策略
│   ├── STRONG-TYPED-ID.md            #    强类型 ID 指南
│   ├── MAYBE-PATTERN.md              #    Maybe 模式
│   ├── OUTBOX.md                     #    Outbox/Inbox/DLQ
│   ├── MULTI-TENANCY.md              #    多租户三种模式
│   ├── MCP.md                        #    MCP Server 规划
│   ├── TESTING.md                    #    测试策略
│   ├── OBSERVABILITY.md              #    可观测性
│   ├── PERFORMANCE.md                #    性能优化
│   ├── SECURITY.md                   #    安全最佳实践
│   ├── COMPARISON.md                 #    横向对比
│   ├── MIGRATION-GUIDE.md            #    迁移指南
│   ├── CASE-STUDIES.md               #    案例研究
│   ├── CONTRIBUTING-GUIDE.md         #    贡献指南
│   ├── COMMUNITY.md                  #    社区指南
│   ├── SPONSOR.md / SPONSOR-TIERS.md #    赞助
│   ├── PHILOSOPHY.md                 #    设计哲学
│   ├── ROADMAP.md                    #    路线图
│   ├── FAQ.md                        #    常见问题
│   ├── GLOSSARY.md                   #    术语表
│   ├── TROUBLESHOOTING.md            #    故障排查
│   ├── PROMOTION.md                  #    推广策略
│   ├── STAR-GROWTH-PLAYBOOK.md       #    Star 增长剧本
│   ├── MARKETING-CONTENT.md          #    营销内容
│   ├── LAUNCH-CHECKLIST.md           #    发布清单
│   ├── BRANDING.md                   #    品牌指南
│   ├── 2026-DDDJNet-Framework-Competitive-Research.md   # 10 框架对比
│   ├── 2026-NET10-Aspire-Best-Practices-Research.md     # .NET 10 平台特性
│   ├── 2026-Microservices-Distributed-Systems-Research.md  # 微服务研究
│   ├── 2026-GitHub-Star-Growth-Research.md              # Star 增长研究
│   ├── DDDJNet-Best-Practices-Research-2026.md          # 10 框架 + 3 阶段
│   ├── DDDJNet-Popular-Frameworks-Research-2026.md      # 8 框架对比
│   ├── DDD-Best-Practices-and-Patterns-Report.md        # DDD 战术
│   ├── DDDJNet-Framework-Research-Report.md             # 自身能力盘点
│   └── assets/                       #    logo + social-preview
│
├── docker/                           # 🐳 Dockerfile(多阶段构建)
├── helm/                             # ⎈ K8s Helm Chart
├── .github/                          # 🤖 Issue/PR 模板 + CI/CD Workflows
│   ├── workflows/                    #    build.yml / release.yml / codeql.yml
│   ├── ISSUE_TEMPLATE/
│   └── PULL_REQUEST_TEMPLATE.md
│
├── docker-compose.yml                # 🐳 PostgreSQL + Redis + RabbitMQ + Aspire Dashboard
├── DDDJNet.slnx                      # 解决方案文件(XML 格式,VS 2026 默认)
├── Directory.Packages.props          # 📦 集中包版本管理
├── Directory.Build.props             # ⚙️ 集中 MSBuild 属性
├── global.json                       # 🎯 锁定 SDK 版本
├── .editorconfig                     # ✏️ 代码风格
├── .gitignore
├── LICENSE                           # 📄 MIT
├── README.md                         # 🇨🇳 你正在看
├── README.en.md                      # 🇺🇸 English
└── CHANGELOG.md                      # 📝 更新日志
```

---

## 📚 完整文档导航(40 篇,10 万字)

### 🌟 核心文档(30 篇)

| 文档 | 适合谁 | 一句话介绍 |
|------|--------|----------|
| [📑 文档导航](./docs/INDEX.md) | 所有人 | 按角色 / 场景找文档的入口页 |
| [🏛️ 设计哲学](./docs/PHILOSOPHY.md) | 架构师 | 7 条核心原则:领域优先、显式优于隐式…… |
| [📐 架构详解](./docs/ARCHITECTURE.md) | 架构师 | 分层职责、依赖方向、DDD 积木深度解读 |
| [📐 C4 架构图](./docs/ARCHITECTURE-C4.md) | 架构师 | Context / Container / Component / Code 四层图 |
| [🚀 快速上手](./docs/GETTING-STARTED.md) | 新人 | 从零到跑通的保姆级教程 |
| [🎓 实战教程](./docs/TUTORIAL.md) | 开发者 | 30 分钟实现一个 Payment Bounded Context |
| [🤖 MCP 教程](./docs/TUTORIAL-MCP.md) | AI 先行者 | 5 分钟接入 MCP Server |
| [🏢 多租户教程](./docs/TUTORIAL-MULTI-TENANT.md) | SaaS 开发者 | 15 分钟接入多租户 |
| [💳 支付集成教程](./docs/TUTORIAL-PAYMENT.md) | 后端工程师 | 30 分钟集成支付 BC |
| [🎨 设计模式](./docs/PATTERNS.md) | 开发者 | 常见 DDD 模式的标准实现 |
| [⚖️ 最佳实践](./docs/BEST-PRACTICES.md) | 团队 Lead | DDD 编码规范、命名约定、常见陷阱 |
| [🌐 微服务实践](./docs/MICROSERVICES.md) | 架构师 | Aspire / YARP / 服务发现 / 弹性 / Saga / 可观测性 / K8s |
| [💾 缓存策略](./docs/CACHING.md) | 后端工程师 | HybridCache / 防雪崩 / Tag 失效 |
| [⚡ OutputCache](./docs/OUTPUT-CACHE.md) | 后端工程师 | .NET 8+ 整页响应缓存 / Tag 失效 |
| [🛡️ 异常处理](./docs/EXCEPTION-HANDLING.md) | 后端工程师 | RFC 7807 / ProblemDetails 全解 |
| [🚦 限流策略](./docs/RATE-LIMITING.md) | 后端工程师 | 三档策略 + 分布式限流 |
| [🆔 强类型 ID](./docs/STRONG-TYPED-ID.md) | 开发者 | UUIDv7 / 编译期安全 |
| [❓ Maybe 模式](./docs/MAYBE-PATTERN.md) | 开发者 | Maybe 单子 + 链式操作 |
| [📬 Outbox 模式](./docs/OUTBOX.md) | 微服务开发者 | 分布式双写 / Inbox 幂等 / DLQ |
| [🏢 多租户指南](./docs/MULTI-TENANCY.md) | SaaS 架构师 | 解析 / 隔离 / 迁移 / 实战 |
| [🧪 测试策略](./docs/TESTING.md) | 开发者 | 单元 / 集成 / 架构 / E2E |
| [📡 可观测性](./docs/OBSERVABILITY.md) | 运维 | OTel 三支柱 + Grafana + 业务指标 |
| [⚡ 性能优化](./docs/PERFORMANCE.md) | 架构师 | 8 大类优化清单 + AOT 友好代码 |
| [🛡️ 安全最佳实践](./docs/SECURITY.md) | 安全 / 架构师 | OAuth2.1 / JWT / mTLS / OWASP |
| [🛠️ 故障排查](./docs/TROUBLESHOOTING.md) | 所有人 | 常见问题速查表 |
| [📊 横向对比](./docs/COMPARISON.md) | 技术选型 | vs ABP / Furion / CleanArch / eShop / MASA / NetCorePal |
| [📜 迁移指南](./docs/MIGRATION-GUIDE.md) | 迁移者 | 从 ABP / Furion / eShop 迁移 |
| [🗺️ 路线图](./docs/ROADMAP.md) | 所有人 | 即将到来的功能与里程碑 |
| [📚 案例研究](./docs/CASE-STUDIES.md) | 用户 + 布道师 | 谁在用 DDDJNet |
| [📣 推广策略](./docs/PROMOTION.md) | 布道师 | 如何让更多人认识 DDDJNet |

### 📊 深度研究(10 篇,9.5 万字)

| 报告 | 字数 | 价值 |
|------|------|------|
| 🆚 [2026 框架竞争性研究](./docs/2026-DDDJNet-Framework-Competitive-Research.md) | 1.1 万 | DDDJNet vs 10 大框架 + 25 条改进建议 |
| 🔬 [.NET 10 + Aspire 13 最佳实践](./docs/2026-NET10-Aspire-Best-Practices-Research.md) | 1.4 万 | LINQ 361× 加速 / HybridCache / AOT |
| 🌐 [微服务 / 分布式系统 2026](./docs/2026-Microservices-Distributed-Systems-Research.md) | 1.8 万 | Wolverine 70× / Saga / OTel / NativeAOT |
| 🚀 [GitHub Star 增长实战](./docs/2026-GitHub-Star-Growth-Research.md) | 1.4 万 | 12 案例 / 20 KOL / Show HN 模板 |
| [DDDJNet-Best-Practices-Research-2026](./docs/DDDJNet-Best-Practices-Research-2026.md) | 1.5 万 | 10 框架对比 + 3 阶段路线图 |
| [DDDJNet-Popular-Frameworks-Research-2026](./docs/DDDJNet-Popular-Frameworks-Research-2026.md) | 7000+ | 8 框架横向对比 + 18 条建议 |
| [DDD-Best-Practices-and-Patterns-Report](./docs/DDD-Best-Practices-and-Patterns-Report.md) | 1.6 万 | DDD 战术模式全解析 |
| [DDDJNet-Framework-Research-Report](./docs/DDDJNet-Framework-Research-Report.md) | 9600+ | 自身框架能力盘点 |
| [📣 推广 / 📈 Star 增长 / 🚀 发布清单](./docs/STAR-GROWTH-PLAYBOOK.md) | 7000+ | 12 周 0→5K 实战手册 |

> 💡 **找不到想要的?** 用文档顶部搜索框(按 `/` 即可),或直接看 [📑 INDEX.md](./docs/INDEX.md) 的"按角色 / 场景"导航。

---

## 🤝 贡献与社区

我们欢迎所有形式的贡献:**提 Issue、写 PR、写文档、做翻译、做视频教程、写博客……**

| 类型 | 入口 |
|------|------|
| 📜 [贡献指南](./CONTRIBUTING.md) | 提 PR 之前必读 |
| 📜 [行为准则](./CODE_OF_CONDUCT.md) | 社区公约 |
| 🔒 [安全策略](./SECURITY.md) | 报告安全漏洞 |
| 🐛 [Issue 模板](./.github/ISSUE_TEMPLATE/) | 提一个好问题 |
| 🔧 [PR 模板](./.github/PULL_REQUEST_TEMPLATE.md) | 提一个高质量 PR |
| 💬 Discussions | 想法、问题、Show & Tell |
| 💬 Discord | 即将上线 |
| 📺 B 站 / YouTube | 期待你的投稿 |
| 🐦 微信公众号 | `DDDJNet`(搜索关注) |

### 🌱 贡献者等级

| 等级 | 要求 | 福利 |
|------|------|------|
| 🌱 **Newcomer** | 第一次提 PR | 上 Contributors 墙 |
| 🌿 **Regular** | 5+ 个合并的 PR | 仓库 Triage 权限 |
| 🌳 **Core** | 长期活跃贡献者 | 联合维护者权限 |
| ⭐ **Maintainer** | 创始人或核心团队 | 决策权 |

---

## ⭐ 用户与生态

- 🏢 [成功案例](./docs/CASE-STUDIES.md) —— 谁在用 DDDJNet
- 📦 提交 PR 到 [awesome-dotnet](https://github.com/quozd/awesome-dotnet) —— 让 DDDJNet 被更多人发现
- 🎯 计划提交到 [awesome-ddd](https://github.com/heynickc/awesome-ddd) 和 [awesome-microservices](https://github.com/mfornos/awesome-microservices)

---

## 💖 赞助商

DDDJNet 是**完全开源、免费、社区驱动**的项目。
你的赞助将用于:**服务器成本、文档翻译、视频制作、线下 meetup**。

| 等级 | 月度金额 | 福利 |
|------|---------|------|
| ☕ 咖啡 | $5 | 名字列入 README |
| 🍕 披萨 | $25 | 名字 + 官网 Logo |
| 🚀 火箭 | $100 | 名字 + 官网 Logo + 季度一对一咨询 |
| 🏢 企业 | 定制 | 商业支持 + 培训 + 联合品牌 |

👉 [成为赞助者 →](./docs/SPONSOR.md)

> **当前赞助商**:虚位以待 —— [点我成为第一个 ☕](https://github.com/sponsors/DDDJNet)

---

## 📈 Star History

> 如果 DDDJNet 对你有一点点帮助,**点个 Star** 就是给作者最大的咖啡钱 ☕

<a href="https://star-history.com/#DDDJNet/DDDJNet&Date">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/svg?repos=DDDJNet/DDDJNet&type=Date&theme=dark" />
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/svg?repos=DDDJNet/DDDJNet&type=Date" />
    <img alt="Star History Chart" src="https://api.star-history.com/svg?repos=DDDJNet/DDDJNet&type=Date" />
  </picture>
</a>

---

## 🙏 致谢

DDDJNet 的设计灵感来自以下优秀的开源项目与思想:

- 🇨🇳 **[Furion](https://furion.net)** —— 极简注册、贴近用户的理念
- 🇹🇷 **[ABP Framework](https://abp.io)** —— 模块化 DDD 典范
- 🇦🇺 **[Clean Architecture (Jason Taylor)](https://github.com/jasontaylordev/CleanArchitecture)** —— 分层模板
- 🇺🇸 **[Ardalis](https://github.com/ardalis)** —— Specification / SmartEnum / GuardClauses
- 🇺🇸 **[eShopOnAspire](https://github.com/dotnet/eShop)** —— 微软官方微服务参考
- 🇺🇸 **[Wolverine](https://wolverinefx.io)** —— 现代事件总线
- 🇺🇸 **[MassTransit](https://masstransit.io)** / 🇨🇳 **[CAP](https://github.com/dotnet-cap/CAP)** —— Outbox 范式
- 🇫🇷 **Eric Evans《领域驱动设计》** —— DDD 思想基石
- 🇺🇸 **Vaughn Vernon《Implementing Domain-Driven Design》** —— 实施指南
- 🇺🇸 **Vladimir Khorikov《Functional DDD》** —— 函数式 + DDD
- 所有被引用的开源组件的作者与社区 ❤️

---

## 📄 License

[MIT](./LICENSE) —— **随便用,商用无负担,引用一下就很感激**。

```
MIT License

Copyright (c) 2025-2026 DDDJNet Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

---

<div align="center">

## 💖 如果觉得 DDDJNet 帮到了你,点个 ⭐ 就是最大的鼓励!

> **也欢迎把它分享给身边的朋友** —— 你的一个 Star 也许就是别人少踩的一个坑。

### 🚀 DDDJNet —— 让 .NET 10 + DDD + 微服务,**真的香** 🚀

**Made with ☕ and 💜 by [DDDJNet Contributors](https://github.com/DDDJNet/DDDJNet/graphs/contributors)**

<sub>📅 最后更新:2026-08 · 🏷️ v1.0.0-preview · 🌐 简体中文</sub>

</div>
