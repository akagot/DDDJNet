<div align="center">

# 📒 更新日志

### 所有重要变更都会记录在这个文件里

</div>

---

本文件遵循 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/) 规范，
版本号遵循 [语义化版本](https://semver.org/lang/zh-CN/)。

变更类型说明：

- ✨ **新增** —— 新功能
- 🔄 **变更** —— 对已有功能的修改
- ⚠️ **弃用** —— 即将移除的功能
- 🗑️ **移除** —— 已经移除的功能
- 🐛 **修复** —— Bug 修复
- 🛡️ **安全** —— 安全相关修复

---

## [Unreleased]

> 还在路上……下一个版本的计划可以关注 [Issue 区](../../issues)。

---

## [0.1.0] - 2026-07-07

### 🎉 首个版本发布

DDDJNet 的第一个公开版本来啦！🎉

这是一个开箱即用的 .NET 10 DDD 服务端框架，把领域驱动设计的核心积木（聚合根、值对象、领域事件、仓储……）
和当下 .NET 生态最香的组件（MediatR、FluentValidation、Mapster、Serilog、Scalar……）拼装到位，
让你专注写业务，框架来兜底。

> **核心理念**：DDD 不是玄学，而是一种让代码"贴近业务、经得起变化"的思维方式。

---

### ✨ 新增

#### 🧱 DDD 基础积木（`DDDJNet.Domain` + `DDDJNet.Shared`）

把 DDD 的核心抽象都做成了好用的基类，拿来即用：

- **聚合根（`AggregateRoot<TId>`）**：封装领域事件收集与并发版本控制，业务不变量的守护者
- **实体（`Entity<TId>`）**：带身份标识的领域对象基类
- **值对象（`ValueObject`）**：让非法状态不可表达，比如拿到 `Email` 就一定是合法的
- **领域事件（`IDomainEvent` / `DomainEvent`）**：聚合根通过 `RaiseDomainEvent()` 广播事件，解耦业务与副作用
- **规约模式（`Specification<T>`）**：业务规则可组合、可复用，领域层和仓储层通用
- **智能枚举（`Enumeration`）**：带行为的枚举，比 C# 原生 `enum` 强大得多
- **强类型 Id**：`OrderId`、`CustomerId`、`ProductId` 等，告别"原始类型纠缠"，编译期就防错
- **Result / Error 模式**：错误也是数据，业务失败优雅返回，自动映射 HTTP 状态码
- **时间抽象（`IDateTimeProvider`）**：单测里时间不再不可控

#### 🛒 Ordering 示例领域

为了让框架"会说话"，我们内置了一个完整的订单业务示例：

- **`Order` 聚合**：订单聚合根，包含状态机（草稿/已下单/已支付/已发货/已完成/已取消）、订单项、状态流转校验
- **`Product` 聚合**：商品聚合根，含 SKU 值对象、价格（`Money` 值对象）、库存扣减逻辑
- **`Customer` 聚合**：客户聚合根，含 `Email` 值对象、`Address` 值对象
- **领域事件**：`OrderPlacedEvent`、`OrderStatusChangedEvent`、`OrderPaidEvent` 等

#### 🎯 应用层 CQRS（`DDDJNet.Application`）

基于 MediatR 的命令/查询分离，外加一套好用的管道行为：

- **MediatR 12** 集成，Command/Query 分离的事实标准
- **FluentValidation 11** 流式校验规则，告别满屏 if
- **Mapster 7** 高性能对象映射，零配置也能跑
- **管道行为**：
  - `LoggingBehavior` —— 自动记录请求与响应日志
  - `ValidationBehavior` —— 自动触发 FluentValidation 校验
  - `UnhandledExceptionBehavior` —— 统一兜底未处理异常
- **示例 Handler**：创建客户/商品/订单、更新订单状态、订单查询

#### 🔧 基础设施层（`DDDJNet.Infrastructure`）

EF Core 10 + PostgreSQL 的实现层：

- **EF Core 10** 集成，`ApplicationDbContext` 实现 `IApplicationDbContext` 接口
- **PostgreSQL 17** provider（`Npgsql.EntityFrameworkCore.PostgreSQL`）
- **仓储实现**：通用 `Repository<T>` 基类 + 各聚合专用仓储，依赖倒置到领域层接口
- **领域事件分发拦截器**（`DomainEventDispatchInterceptor`）：`SaveChanges` 后自动派发聚合根上的领域事件到 MediatR
- **复杂属性映射**：用 EF Core 10 的复杂属性支持值对象（`Money`、`Address`、`Email`、`Sku`）
- **审计拦截**：`IAuditableEntity` 自动填充创建/更新时间
- **`CurrentUserService`**：从 `HttpContext` 解析当前用户

#### 🌐 API 层（`DDDJNet.Api`）

Minimal API 风格，轻量又现代：

- **Minimal API** 端点：`/api/v1/customers`、`/api/v1/products`、`/api/v1/orders`
- **Scalar** 交互式 API 文档（颜值即正义 🎨），访问 `/scalar`
- **异常处理中间件**（`ExceptionHandlingMiddleware`）：统一把 `Error` / `AppException` 映射到对应 HTTP 状态码
- **API 版本控制**（`Asp.Versioning`）：URL 段版本 `/api/v1/`，演进无负担
- **领域事件处理器**：`OrderEventHandlers` 订阅 `OrderPlacedEvent` 等，演示事件驱动的副作用处理
- **自动建表迁移**：首次启动自动迁移（可通过配置关闭）

#### 🧪 单元测试

- **20 个单元测试全部通过** ✅
- 覆盖：聚合根状态机、值对象相等性与校验、库存扣减边界、强类型 Id、规约组合等
- 测试文件本身就是"如何使用框架"的活教材，强烈建议读一读

#### 🐳 Docker Compose

- `docker-compose.yml` 一键启动 PostgreSQL 17（alpine 镜像，轻量）
- 带健康检查，连不上数据库自动重试
- 数据持久化通过 named volume `dddjnet-pgdata`

#### 📚 文档

- `README.md` —— 项目门面、快速上手、架构一图流
- `CONTRIBUTING.md` —— 贡献指南、代码规范、提交规范
- `CHANGELOG.md` —— 本文件

---

### 🧰 技术栈版本

首次发布时锁定的关键依赖版本：

| 关注点 | 组件 | 版本 |
|--------|------|------|
| 运行时 | .NET | 10.0 |
| ORM | Microsoft.EntityFrameworkCore | 10.0.9 |
| 数据库 Provider | Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.2 |
| 数据库 | PostgreSQL（docker-compose） | 17-alpine |
| CQRS | MediatR | 12.5.0 |
| CQRS 契约 | MediatR.Contracts | 2.0.1 |
| 校验 | FluentValidation | 11.10.0 |
| 映射 | Mapster | 7.4.0 |
| 映射 DI | Mapster.DependencyInjection | 1.0.1 |
| DI 扫描 | Scrutor | 7.0.0 |
| API 文档 | Scalar.AspNetCore | 2.16.10 |
| OpenAPI | Microsoft.AspNetCore.OpenApi | 10.0.9 |
| API 版本 | Asp.Versioning.Mvc / Mvc.ApiExplorer | 10.0.0 |
| 日志 | Serilog.AspNetCore | 10.0.0 |
| 日志核心 | Serilog | 4.3.1 |
| 日志 Sink | Serilog.Sinks.Console | 6.1.1 |

---

### 📦 项目结构

```
DDDJNet/
├── src/
│   ├── DDDJNet.Domain/           # 🧠 领域层：聚合根、值对象、事件（纯业务）
│   ├── DDDJNet.Application/      # 🎯 应用层：CQRS、校验、映射、管道行为
│   ├── DDDJNet.Infrastructure/   # 🔧 基础设施层：EF Core、仓储实现、拦截器
│   ├── DDDJNet.Api/              # 🌐 表示层：Minimal API 端点、中间件、文档
│   └── DDDJNet.Shared/           # 🤝 共享内核：Result、Error、规约基类
├── tests/
│   └── DDDJNet.Tests/            # 🧪 单元测试（也是使用范例）
├── docs/                         # 📚 文档
├── docker-compose.yml            # 🐳 一键启动 PostgreSQL
└── DDDJNet.slnx
```

---

### 🙏 致谢

首个版本的设计灵感来自：

- **[Furion](https://furion.net)** —— 极简注册、贴近用户的理念
- **[Clean Architecture (Jason Taylor)](https://github.com/jasontaylordev/CleanArchitecture)** —— 分层模板
- **[Domain-Driven Design](https://www.domainlanguage.com/ddd/)** —— Eric Evans 的奠基之作
- 所有被引用的开源组件的作者与社区 ❤️

---

[Unreleased]: ../../compare/v0.1.0...HEAD
[0.1.0]: ../../releases/tag/v0.1.0

<div align="center">

**这是旅程的开始，未来可期。** 🚀

Made with ☕ and 💜 by DDDJNet Contributors

</div>
