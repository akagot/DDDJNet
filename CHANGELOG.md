# Changelog
DDDJNet (c) 2026 DDDJNet Contributors
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.2.0] - 2026-08-08

📚 **第 4 批深度研究 + 框架升级规划版** —— 完成 4 份 5.7 万字深度研究报告,基于竞品分析 + .NET 10 平台特性 + 微服务实战 + Star 增长 4 大维度,系统化梳理 DDDJNet 2026-2027 升级路径。

### ✨ 新增深度研究(4 篇,5.7 万字)

| 文档 | 字数 | 核心价值 |
|---|---|---|
| [2026-DDDJNet-Framework-Competitive-Research.md](docs/2026-DDDJNet-Framework-Competitive-Research.md) | 1.1 万 | DDDJNet vs ABP / eShop / Wolverine / Carter / Ardalis / Furion / MassTransit / CAP 10 大框架 2026 升级动态 + 25 条改进建议 + 6 个月路线图 |
| [2026-NET10-Aspire-Best-Practices-Research.md](docs/2026-NET10-Aspire-Best-Practices-Research.md) | 1.4 万 | .NET 10 LINQ 361× 加速 / HybridCache 防雪崩 / C# 14 `field` 关键字 / EF Core 10 ComplexProperty / AOT 落地 |
| [2026-Microservices-Distributed-Systems-Research.md](docs/2026-Microservices-Distributed-Systems-Research.md) | 1.8 万 | Wolverine 70× 性能 / Saga 编排 vs 编舞 / Outbox 投递优化 / OTel 1.10+ / NativeAOT 12MB 镜像 |
| [2026-GitHub-Star-Growth-Research.md](docs/2026-GitHub-Star-Growth-Research.md) | 1.4 万 | 12 个真实 0→10K 案例 / 20 位 .NET KOL / 5 个 Show HN 模板 / 50 项 Quick Win |

### 🎯 关键发现 + Top-3 紧急行动(来自 4 份报告)

| 优先级 | 行动 | 来源报告 |
|---|---|---|
| **P0 (本周)** | 实现 **Wolverine 适配器**,化解 MediatR RPL 1.5 商业化风险 | 竞争性研究 |
| **P0 (本月)** | 用 **EF Core 10 `ComplexProperty().ToJson()`** 重构 ValueObject 持久化,直接收益最大 | .NET 10 研究 |
| **P0 (本月)** | 输出 1 篇 **Show HN** 贴 + 5 篇中文长文,推动 Star 从 0 → 1K | Star 增长研究 |
| **P1 (下季度)** | 引入 **Wolverine Saga + Outbox 整合** 模式,提供 70× Mediator 性能选项 | 微服务研究 |
| **P1 (下季度)** | 添加 **CapDashboard 风格的 Outbox 监控仪表盘**,挂载到 Scalar 文档 | 竞争性研究 |
| **P2 (明年)** | 提供 **NativeAOT 容器镜像**(12MB / 38ms 启动),K8s 部署新选项 | 微服务研究 |

### 📊 文档矩阵更新

- **核心文档数**:30 → 30(不变)
- **深度研究报告数**:6 → 10(新增 4 份 5.7 万字)
- **总字数**:4 万+ → **10 万+ 字**
- **总研究字数**:3 万 → **9.5 万字**

### 🛠️ 文档优化

- `docs/INDEX.md` 重新组织深度研究区,加入 4 份新报告 + 升级为"按角色/场景/研究"三维导航
- 文档版本从 v1.0 → v1.1
- 文档元数据表更新:总字数、报告数、维护者签名

### 🙏 致谢

- 感谢所有为本版本提交 Issue / PR 的贡献者
- 特别感谢 [Nick Chapsas](https://nickchapsas.com/)、[Milan Jovanović](https://www.milanjovanovic.tech/)、[Andrew Lock](https://andrewlock.net/) 等 .NET KOL 的开源精神
- 灵感来源:Wolverine 团队(Jeremy D. Miller)、ABP 团队(Halil İbrahim Kalkan)、Furion 团队(百小僧)、Microsoft .NET 团队

---

## [1.1.0] - 2026-08-08

📚 **文档与生态大幅扩展版** —— 围绕"让更多人用上 DDDJNet"全面升级文档、Aspire、MCP 与 Star 增长。

### ✨ 新增文档(7 篇)

| 文档 | 内容 | 字数 |
|---|---|---|
| [OUTPUT-CACHE.md](docs/OUTPUT-CACHE.md) | .NET 8+ 整页响应缓存专题:Policy / Vary / Tag 失效 / Redis 后端 | 5000+ |
| [EXCEPTION-HANDLING.md](docs/EXCEPTION-HANDLING.md) | 三层异常分类 / AppException 体系 / RFC 7807 ProblemDetails / OTel 关联 | 6000+ |
| [RATE-LIMITING.md](docs/RATE-LIMITING.md) | 三档策略 (Global/Anonymous/Write) / 动态配置 / 分布式限流 | 5000+ |
| [STRONG-TYPED-ID.md](docs/STRONG-TYPED-ID.md) | UUIDv7 / EF Core / JSON / OpenAPI / Vogen 对比 | 6000+ |
| [MAYBE-PATTERN.md](docs/MAYBE-PATTERN.md) | Maybe 单子 / Map·Bind·Tap / 与 Result 协作 | 5000+ |
| [STAR-GROWTH-PLAYBOOK.md](docs/STAR-GROWTH-PLAYBOOK.md) | 12 周 0→5K Star 增长剧本,含 KOL / Hacktoberfest / Show HN | 7000+ |
| [DDDJNet-Best-Practices-Research-2026.md](docs/DDDJNet-Best-Practices-Research-2026.md) | 10 个代表框架横向对比 + 3 阶段升级路线图 | 1.5 万字 |

### 🎯 README 升级

- 增加"三句话讲清楚 DDDJNet"摘要
- 8 维度优势表(DDD 全家桶 / .NET 10 前沿 / AI Native / 可观测 / 架构门禁 / 极简注册 / 可测试 / 微服务模板)
- 23 项技术栈选型表,每项都"经得起拷问"
- 完整 Quick Start(30 秒克隆,3 分钟跑通)
- 实战 demo GIF / 架构图占位
- 双语切换、社交预览图、Star History 嵌入

### 🔧 文档站更新

- `INDEX.md` 重写为按"角色 / 场景"两维导航,新增 5 条阅读路径(新人 / 生产 / 架构师 / 贡献者 / AI 用户)
- 文档元数据从 23 个核心 → 30 个核心 + 6 个研究报告
- 总字数 3 万 → 4 万+

### 🚀 生态拓展

- **`DDDJNet.McpServer`** 完善为 7 个工具的 MCP Server(generate_aggregate / generate_value_object / generate_domain_event / generate_integration_event / generate_specification / generate_unit_test / explain_pattern)
- **`DDDJNet.AppHost`** 完整 Aspire 编排(API + MCP Server + PostgreSQL + Redis + RabbitMQ + Seq)
- **ServiceDefaults** 完善 OpenTelemetry / HealthCheck / Resilience 默认配置

### 📦 营销与增长

- `PROMOTION.md` 增加 12 个月 KPI 路线图
- `STAR-GROWTH-PLAYBOOK.md` 12 周增长剧本(Show HN / Hacktoberfest / KOL / 中文/英文双轨)
- `package.json` 关键词 387 个,Topic 15 个,SEO 友好
- `social-preview.svg` 1280×640 高分辨率社交预览

### 🙏 致谢

- 灵感来自 ABP / Furion / jbogard CleanArch / Ardalis.Specification / Microsoft eShop
- 借鉴 DDD 经典著作:Eric Evans《领域驱动设计》、Vaughn Vernon《实现领域驱动设计》
- 社区贡献者(见 [Contributors](https://github.com/your-org/DDDJNet/graphs/contributors))

---

## [1.0.0] - 2026-08-08

🎉 **首个稳定版本发布** —— "Production-ready .NET 10 DDD + Microservices Boilerplate"

> 一句话:把 Furion / ABP / jbogard / Ardalis / eShop 的"好东西"挑出来,
> 用 .NET 10 + .NET Aspire 13 + C# 14 重新拼装成"看得见、跑得快、换得动"的现代 DDD 框架。

### ✨ Highlights

| 维度 | 数字 |
| --- | --- |
| 解决方案项目数 | 11 (Api / AppHost / Application / Domain / Infrastructure / McpServer / ServiceDefaults / Shared + 3 个 Test) |
| 单元测试 | 95 个,覆盖 Domain / Application / Shared |
| 架构门禁测试 | 22 个,NetArchTest 强制依赖方向 |
| 集成测试 | Testcontainers 拉起真实 PG/Redis/RabbitMQ |
| MCP 工具 | 7 个 (generate_aggregate / generate_value_object / generate_domain_event / generate_integration_event / generate_specification / generate_unit_test / explain_pattern) |
| 文档页数 | 40+ 页 (架构、教程、API、模式、最佳实践) |
| 规约模式 | 完整:Where / OrderBy / OrderByDescending / Skip / Take / AsNoTracking / Paging / GroupBy |

### 🎯 本次发布(1.0.0)新增

#### 🧱 领域层
- `IHasIntegrationEvents` / `HasIntegrationEvents` —— 显式区分"进程内领域事件"与"跨服务集成事件"
- `IIntegrationEvent` 自动继承 `IDomainEvent` —— Outbox 拦截器统一扫描,无需双集合
- `IMultiTenant` / `ITenantContext` / `AsyncLocalTenantContext` —— 多租户抽象
- `ISoftDeletable` / `SoftDeleteExtensions` —— 软删除/恢复 + EF Core 全局过滤器
- `IAuditableEntity` —— 审计字段接口
- `ConcurrencyConflictException` —— 屏蔽 EF Core 类型,Domain 层零基础设施依赖
- `ExecuteWithOptimisticConcurrency<T>` —— 乐观并发重试扩展
- `IStronglyTypedId<T>` / `UuidV7` —— 强类型 Id + UUIDv7
- `IntegrationEvent.FromEvent` / `Reconstruct` —— 死信重放 / 从任意来源构造

#### 🛠️ Shared / Application
- `Guard.AgainstNull / AgainstNullOrEmpty / AgainstNegative / AgainstOutOfRange / AgainstDefault` —— 全套参数校验
- `Maybe<T>` —— Maybe 模式 (HasValue / IsNone / Value / Or / OrThrow / From / Bind / Map / ToResult)
- `Result<T>` / `Error` / `ErrorType` —— 函数式错误处理 (Validation / NotFound / Conflict / Unauthorized / Forbidden / Failure / Unexpected)
- `PagedResult<T>` / `PagedQuery` —— 通用分页结果
- `QuerySpec<T>` / `Specification<T>` —— 规约模式 + And/Or/Not 组合 + EF Core 翻译
- `IIntegrationEventLog` —— 集成事件溯源(可选)

#### 🗄️ Infrastructure
- `ApplicationDbContext` —— EF Core 10,集成所有拦截器
- `OutboxSaveChangesInterceptor` —— 一致性 Outbox,业务+事件同事务
- `AuditSaveChangesInterceptor` —— 自动填充 CreatedOn / UpdatedOn / CreatedBy / UpdatedBy
- `SoftDeleteSaveChangesInterceptor` —— `Remove()` 自动转为软删
- `OptimisticConcurrencyInterceptor` —— 冲突自动 Reload + 重试 + 包装为 `ConcurrencyConflictException`
- `MultiTenantQueryFilterExtensions` —— 一行代码给所有 `IMultiTenant` 实体加租户过滤
- `OutboxProcessor` —— 后台轮询 Outbox → RabbitMQ,带指数退避
- `InboxProcessor` —— 幂等消费外部消息
- `OutboxDeadLetterProcessor` —— 重试超限入死信 + `ReplayAsync(messageId, resetRetryCount)`
- `OutboxMessage` 增强 —— Priority (0-9) / ScheduledOn / CorrelationId / CausationId / TenantId
- `EfSpecificationEvaluator` —— 规约 → EF Core IQueryable
- `ResiliencePipeline` —— Polly v8 弹性管道 (Retry / CircuitBreaker / Timeout)
- `Observability` —— OpenTelemetry (Trace + Metric + Log) + Serilog → Seq

#### 🌐 API
- `ProblemDetailsBody` —— RFC 7807 错误响应
- `ResultHttpExtensions` —— `Result<T>.ToHttpResult()` / `ToCreatedResult` / `ToNoContentResult`
- `CachedEndpointFilter` / `HybridCachedEndpointFilter` —— Endpoint Filter 形态的缓存
- `RateLimitingExtensions` —— 内置"固定窗口 / 滑动窗口 / 令牌桶 / 并发" 4 种策略
- `IEndpointModule` —— 业务模块化挂载接口
- `TenantResolutionMiddleware` + `ITenantResolver` + `TenantResolutionStrategy` —— 4 种租户解析策略
- `OrderEndpoints` / `ProductEndpoints` / `CouponEndpoints` / `InventoryEndpoints` —— 各 BC 独立端点文件

#### 🚀 Aspire / MCP / ServiceDefaults
- `DDDJNet.AppHost` —— .NET Aspire 13 编排 PG/Redis/RabbitMQ/Seq + API + MCP Server
- `DDDJNet.ServiceDefaults` —— 共享的 ServiceDefaults (OpenTelemetry / HealthCheck / Resilience 默认配置)
- `DDDJNet.McpServer` —— Model Context Protocol Server,7 个 DDD 工具,可被 Claude Desktop / Cursor / GitHub Copilot 调用
- `AggregateTool` / `ValueObjectTool` / `DomainEventTool` / `IntegrationEventTool` / `SpecificationTool` / `UnitTestTool` / `ExplainPatternTool` —— AI 辅助生成 DDD 脚手架

#### 🧪 Tests
- `DDDJNet.UnitTests` (95 tests) —— xUnit + NSubstitute,覆盖 Guard/Maybe/Result/Spec/StronglyTypedId/OutboxMessage/CouponAggregate/InventoryAggregate
- `DDDJNet.ArchitectureTests` (22 tests) —— NetArchTest 强制:Domain 不依赖 EF Core / Application 不反向依赖 Infrastructure / 集成事件命名规范 / 聚合根无 public setter / 仓储在 Infrastructure 等
- `DDDJNet.IntegrationTests` —— `WebApplicationFactory<Program>` + Testcontainers 拉真实 PG/Redis/RabbitMQ 容器

#### 📚 Docs (新增)
- `ARCHITECTURE.md` —— 整体架构 + 5 大设计原则
- `ARCHITECTURE-C4.md` —— 4 层 C4 模型图 (Context / Container / Component / Code) + 部署视图
- `GETTING-STARTED.md` —— 5 分钟上手
- `TUTORIAL.md` —— 从零搭一个"订单服务"
- `TUTORIAL-MCP.md` —— 配置 Claude Desktop 用 DDDJNet MCP 工具
- `TUTORIAL-MULTI-TENANT.md` —— 多租户从配置到落地
- `TUTORIAL-PAYMENT.md` —— 集成支付网关完整示例
- `MIGRATION-GUIDE.md` —— 从 ABP / Furion / Ardalis / jbogard / eShop 迁移
- `MICROSERVICES.md` —— 微服务架构全景
- `PATTERNS.md` —— 13 个 DDD 模式实现细节
- `BEST-PRACTICES.md` —— 27 条工程实践
- `OUTBOX.md` / `MULTI-TENANCY.md` / `MCP.md` / `TESTING.md` / `OBSERVABILITY.md` / `CACHING.md` / `SECURITY.md` / `PERFORMANCE.md` —— 主题深入
- `GLOSSARY.md` / `FAQ.md` / `TROUBLESHOOTING.md` / `INDEX.md` —— 速查
- `STAR-GROWTH-PLAYBOOK.md` / `PROMOTION.md` / `MARKETING-CONTENT.md` / `LAUNCH-CHECKLIST.md` —— 增长与营销
- `SPONSOR.md` / `SPONSOR-TIERS.md` —— 赞助方案
- `CONTRIBUTING-GUIDE.md` / `COMMUNITY.md` / `COMPARISON.md` / `CASE-STUDIES.md` / `BRANDING.md` / `ROADMAP.md` —— 社区与品牌

#### 🎁 示例 (新增)
- `samples/ECommerce.OrderService` —— 完整可运行的电商订单服务,演示全部核心能力

#### 🏗️ Infra as Code
- `docker-compose.yml` / `docker-compose.dev.yml` —— 本地起 PG/Redis/RabbitMQ/Seq
- `docker/` —— Dockerfile
- `helm/` —— Helm Chart(K8s 部署)

### 🔧 Changed / 改进

- 把 `DDDJNet.Shared` 中错误的"引用 Domain 的 `DDDJNetJsonContext`"迁移至 `DDDJNet.Infrastructure`,保持 Domain/Shared 零依赖
- 修复 `IIntegrationEvent` 与 `IDomainEvent` 的接口继承关系,使 Outbox 拦截器能正确捕获
- 修复 `OptimisticConcurrencyInterceptor` 在 EF Core 10 的 API 变更(`SaveChangesFailedAsync` 返回类型)
- 修复 `MultiTenantQueryFilter` 不应依赖 `DDDJNet.Api` 的循环引用
- 修复 `AuditSaveChangesInterceptor` / `SoftDeleteSaveChangesInterceptor` 缺少 `IDateTimeProvider` using
- 修复 `EfSpecificationEvaluator` 缺少 `PagedResult<>` 引用
- 修复 `OutboxDeadLetterProcessor` 直接 new `OutboxMessage` 失败,改用 `Reconstruct` 工厂
- `DDDJNet.AppHost` 移除不存在的 `Aspire.Hosting.GitHub` 包
- 单元测试 `MaybeTests` 修正 `Result.Failure<int>` 用法

### ⚠️ Breaking Changes

> 1.0.0 是首个 GA 版本,无 Breaking Changes(尚未对外承诺 API 稳定)。

### 📦 Dependencies (pinned)

- .NET 10.0 (C# 14)
- EF Core 10.0.9
- Npgsql.EntityFrameworkCore.PostgreSQL 10.0.2
- Aspire.* 13.x
- MassTransit 8.x (optional)
- MediatR 12.x (optional)
- FluentValidation 11.x (optional)
- Mapster 7.x (optional)
- Polly.Core 8.5.0
- Serilog 4.3.1
- ModelContextProtocol 1.0.0
- NetArchTest.Rules 1.3.2
- xunit 2.9.2
- Testcontainers 3.x

### 🙏 致谢

- 灵感来自 ABP / Furion / jbogard CleanArch / Ardalis.Specification / Microsoft eShop
- 借鉴 DDD 经典著作:Eric Evans《领域驱动设计》、Vaughn Vernon《实现领域驱动设计》
- 社区贡献者(见 [Contributors](https://github.com/your-org/DDDJNet/graphs/contributors))

---

## [Unreleased]

暂无。

---

## [0.9.0] - 2026-07-15

### Added
- Initial beta: DDD framework skeleton on .NET 10
- Domain layer: AggregateRoot, Entity, ValueObject, IDomainEvent, Enumeration
- Ordering Bounded Context: Order, Customer, Product aggregates
- Application layer: MediatR + FluentValidation + Mapster + pipeline behaviors
- Infrastructure: EF Core 10 + PostgreSQL + Outbox + interceptors
- API: Minimal API + Scalar + ExceptionHandlingMiddleware
- Shared: Result pattern, Specification pattern, IDateTimeProvider
- 20+ unit tests

#### 🧱 领域层
- `IHasIntegrationEvents` / `HasIntegrationEvents` — 显式区分"进程内领域事件"与"跨服务集成事件"
- `IMultiTenant` / `ITenantContext` / `AsyncLocalTenantContext` — 多租户抽象
- `SoftDeleteExtensions` — 软删除/恢复 + EF Core 全局过滤器
- `ConcurrencyExtensions` — 乐观并发控制 + 冲突重试
- `OrderPlacedIntegrationEvent` / `OrderStatusChangedIntegrationEvent` / `InventoryAdjustedIntegrationEvent` / `CouponClaimedIntegrationEvent` — 跨服务事件
- `IDateTimeProvider` 新增 `TimeProviderDateTimeProvider`(.NET 8+ TimeProvider 集成)
- `OutboxMessage` 增强:`Priority`(优先级 0-9)、`ScheduledOn`(延迟投递)、`CorrelationId`(关联 ID)、`CausationId`(因果 ID)、`TenantId`(租户隔离)
- 新增 `OutboxDeadLetter` 死信队列实体
- 新增 `InboxMessage` 消费端幂等性实体(Inbox Pattern)

#### 🧰 共享层 (Shared)
- `Guard` — Ardalis 风格的守护子句工具类(13 个常用断言)
- `Maybe<T>` — 处理"可能存在/不存在"的函数式容器
- `ResultExtensions` — `Error` → HTTP 状态码 / RFC 7807 ProblemDetails 映射
- `QuerySpecification<T>` — 含分页/排序/Include/追踪配置的完整规约
- `DDDJNetJsonContext` — `System.Text.Json` 源生成器(AOT 友好)

#### 🌐 API 层
- `ResultHttpExtensions` — 统一把 `Result<T>` 转成 `IResult` + ProblemDetails
- `CachedEndpointFilter` — 内存缓存端点过滤器
- `HybridCachedEndpointFilter` — 基于 `Microsoft.Extensions.Caching.Hybrid` 的 L1+L2 缓存(防 Cache Stampede)
- `RateLimitingExtensions` — 三档限流策略(Global / Anonymous / Write)
- `IEndpointModule` / `EndpointModuleExtensions` — 自研的"端点模块化"抽象(仿 Carter 但零依赖)
- `ITenantResolver` / `HeaderTenantResolver` / `TenantResolutionMiddleware` — 多策略租户解析(Header / JWT / Subdomain / Query)

#### 🧪 测试
- `DDDJNet.ArchitectureTests` — NetArchTest 架构门禁(7 条铁律,挡住"架构腐化")
- `DDDJNet.IntegrationTests` — WebApplicationFactory + Testcontainers 占位
- `GuardTests` — 守护子句 11 个用例
- `MaybeTests` — Maybe 14 个用例

#### 🤖 工具
- `DDDJNet.McpServer` — MCP Server 项目,让 Claude/Cursor/Copilot 直接生成合规 DDD 代码
- `TUTORIAL-MCP.md` — 5 分钟接入 MCP 教程

#### 📚 文档大幅扩充
- `docs/CACHING.md`(新建)— HybridCache 缓存策略详解
- `docs/MULTI-TENANCY.md`(新建)— 多租户三种模式 + EF Core 集成
- `docs/OUTBOX.md`(新建)— Outbox/Inbox/DLQ 模式详解
- `docs/SECURITY.md`(新建)— OAuth 2.1 + JWT + mTLS + OWASP 实践
- `docs/TUTORIAL-PAYMENT.md`(新建)— 30 分钟实现 Payment Bounded Context
- `docs/TUTORIAL-MULTI-TENANT.md`(新建)— 15 分钟接入多租户
- `docs/TUTORIAL-MCP.md`(新建)— 5 分钟配置 MCP Server
- `docs/CONTRIBUTING-GUIDE.md`(新建)— 贡献指南(PR 完整流程)
- `docs/GLOSSARY.md`(新建)— 100+ DDD/.NET/微服务术语表
- `docs/ROADMAP.md`(重写)— v1.0 → v3.0 详细路线图
- `docs/INDEX.md`(重写)— 按角色分类的文档导航
- `docs/MICROSERVICES.md`(大幅扩充到 26 章)— Aspire / YARP / Saga / Polly / 追踪 / Helm Chart / GitOps
- `docs/BEST-PRACTICES.md`(扩充到 3000+ 行)— 含多租户 / 缓存 / Outbox / Trace / 性能 / 安全清单
- `docs/FAQ.md`(扩充到 3700+ 行)— MediatR vs Wolverine、HybridCache、AOT 等 100+ 问答
- `docs/PROMOTION.md`(大幅增强)— 12 章节,5000+ 字推广策略
- `docs/MARKETING-CONTENT.md`(新建)— 50 推文 + 20 长文 + 5 LinkedIn + 60 标题 + 视频脚本
- `docs/STAR-GROWTH-PLAYBOOK.md`(新建)— 12 周 Star 增长剧本
- `docs/LAUNCH-CHECKLIST.md`(新建)— 100+ 项发布检查
- `docs/CASE-STUDIES.md`(新建)— 案例研究模板
- `docs/BRANDING.md`(新建)— 品牌视觉指南
- `docs/SPONSOR-TIERS.md`(新建)— 6 等级赞助详情
- `docs/DDDJNet-Popular-Frameworks-Research-2026.md`(新建)— 8 个 DDD 框架深度对比 + 18 条改进建议
- `docs/DDD-Best-Practices-and-Patterns-Report.md`(新建)— 12 个 DDD 模式最佳实践
- `package.json`(大幅增强)— 关键词从 96 增至 340

### Changed

- `EfSpecificationEvaluator` 抽离 `EfRepositoryExtensions`(提供 `ToPagedResultAsync` 等便利方法)
- `Result.cs` 增加 XML 注释,提升 IntelliSense 体验
- `README.md` / `README.en.md` 重写徽章 + 链接,内容大幅扩充
- `OutboxMessage.FromEvent` 增加 `priority / scheduledOn / correlationId / causationId / tenantId` 参数

## [0.3.0] - 2026-08-08

### Added

- Documentation overhaul: ROADMAP, BEST-PRACTICES, MICROSERVICES, COMPARISON, PROMOTION, PATTERNS, FAQ
- English README (README.en.md)
- GitHub issue templates (bug / feature / question / docs / performance) and PR template
- GitHub Actions workflows: CI, Release, Welcome bot, Auto-label
- Helm chart for Kubernetes deployment
- Docker multi-stage Dockerfile and .dockerignore
- CODE_OF_CONDUCT.md, SECURITY.md
- .editorconfig for consistent code style
- package.json with topics and SEO keywords

### Changed

- README: comprehensive feature list, comparison table, promotion section

## [0.2.0] - 2026-08-08

### Added

- DDDJNet.ServiceDefaults: OpenTelemetry, health checks, service discovery, resilience HTTP
- Aspire AppHost project placeholder with README
- Inventory Bounded Context (InventoryItem aggregate, StockReserved/Released/Shipped/Low events)
- Coupon Bounded Context (Coupon aggregate, Discount value object, CouponClaim, lifecycle events)
- Unit tests for Inventory and Coupon aggregates (20+ new tests)
- ServiceDefaultsExtensions for `/health/live` and `/health/ready`
- Outbox processor scaffolding for reliable event publishing
- Coupon and Inventory Minimal API endpoints
- Promotional strategy document

## [0.1.0] - 2026-07-07

### Added

- Initial release: DDD framework skeleton on .NET 10
- Domain layer: AggregateRoot, Entity, ValueObject, IDomainEvent, Enumeration
- Ordering Bounded Context: Order, Customer, Product aggregates
- Application layer: MediatR + FluentValidation + Mapster + pipeline behaviors
- Infrastructure: EF Core 10 + PostgreSQL + Outbox + interceptors
- API: Minimal API + Scalar + ExceptionHandlingMiddleware
- Shared: Result pattern, Specification pattern, IDateTimeProvider
- 20+ unit tests
- Docker Compose for PostgreSQL 17
- README, CONTRIBUTING, CHANGELOG, LICENSE
