<div align="center">

# 🎓 DDDJNet 实战教程总目录

# 从零到生产 · 60 分钟搞定 DDD 微服务

**6 篇教程 · 难度分级 · 路径地图 · 预期产出**

</div>

> 欢迎来到 DDDJNet 实战教程!本目录是**所有教程的入口**——按难度排序、按时长分级、明确告诉你"学完能做什么"。
>
> 选你需要的教程,**5 ~ 60 分钟**,把 DDD 微服务从理论变成可运行代码。

---

## 📑 目录

- [🗺️ 全景地图:6 步从零到生产](#️-全景地图6-步从零到生产)
- [📚 教程总览(难度 · 时长 · 产出)](#-教程总览难度--时长--产出)
- [🎯 推荐学习路径(3 条)](#-推荐学习路径3-条)
- [📖 教程 1:5 分钟跑通](#-教程-15-分钟跑通)
- [📖 教程 2:30 分钟加 Payment 上下文](#-教程-230-分钟加-payment-上下文)
- [📖 教程 3:15 分钟接入多租户](#-教程-315-分钟接入多租户)
- [📖 教程 4:5 分钟接入 AI 助手](#-教程-45-分钟接入-ai-助手)
- [📖 教程 5:30 分钟做架构体检](#-教程-530-分钟做架构体检)
- [📖 教程 6:60 分钟拆微服务](#-教程-660-分钟拆微服务)
- [🧰 配套:术语表 · 贡献指南 · 路线图](#-配套术语表--贡献指南--路线图)
- [❓ 我应该先学哪个?](#-我应该先学哪个)

---

## 🗺️ 全景地图:6 步从零到生产

```
                          DDDJNet 实战教程路线图
                          ─────────────────────

   [Step 0]  GETTING-STARTED.md    (10 min) ──► 你已能跑通 Ordering/Inventory/Coupon
        │
        ▼
   [Step 1]  TUTORIAL-MCP.md       (5 min)  ──► AI 助手能帮你写 DDD 代码
        │
        ▼
   [Step 2]  TUTORIAL-PAYMENT.md   (30 min) ──► 你会"加 Bounded Context"的标准流程
        │
        ├──────────────────────────┐
        ▼                          ▼
   [Step 3]  TUTORIAL-MULTI-   [Step 4]  BEST-PRACTICES.md
             TENANT.md (15 min)         (30 min)
        │                          │
        │   SaaS 多租户隔离        │   团队级代码规范
        │                          │
        └──────────┬───────────────┘
                   ▼
   [Step 5]  TUTORIAL-MICROSERVICES.md (60 min) ──► 拆成独立服务 + 网关
        │
        ▼
   [Step 6]  部署 + 监控 + 扩展    (生产) ──► 完整的生产系统
```

---

## 📚 教程总览(难度 · 时长 · 产出)

| # | 教程 | 时长 | 难度 | 产出 | 适用人群 |
|---|------|------|------|------|---------|
| 0 | [GETTING-STARTED.md](./GETTING-STARTED.md) | 10 min | 🌱 入门 | 跑通 API + 数据库 + 第一个 PR | 所有人(必读) |
| 1 | [TUTORIAL-MCP.md](./TUTORIAL-MCP.md) | 5 min | 🌱 入门 | AI 助手能帮你生成 DDD 代码 | 所有人(强烈推荐) |
| 2 | [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) | 30 min | 🌿 进阶 | 完整 Payment Bounded Context(10 步) | 想加业务的开发者 |
| 3 | [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md) | 15 min | 🌿 进阶 | 多租户隔离 + 跨租户查询 | SaaS 系统开发者 |
| 4 | [BEST-PRACTICES.md](./BEST-PRACTICES.md) | 30 min | 🌳 高级 | 团队级代码规范 + 架构体检 | Tech Lead / 架构师 |
| 5 | [TUTORIAL-MICROSERVICES.md](./TUTORIAL-MICROSERVICES.md) | 60 min | 🌳 高级 | 拆成微服务 + YARP 网关 + Saga | 准备上生产的团队 |

> 💡 **图标含义**:
> - 🌱 入门:看完 [GETTING-STARTED.md](./GETTING-STARTED.md) 即可
> - 🌿 进阶:已熟悉 DDD 基础,能独立写一个聚合根
> - 🌳 高级:能设计整个 Bounded Context,理解分布式事务/Saga/Outbox

---

## 🎯 推荐学习路径(3 条)

### 路径 A:新人入职(总耗时 50 分钟)

适合:**刚加入团队的 DDD 新手 / 第一次接触 DDDJNet 的开发者**

| 顺序 | 教程 | 时长 | 学完你能做什么 |
|------|------|------|----------------|
| 1️⃣ | [GETTING-STARTED.md](./GETTING-STARTED.md) | 10 min | 把项目跑起来,发第一个 PR |
| 2️⃣ | [TUTORIAL-MCP.md](./TUTORIAL-MCP.md) | 5 min | 让 AI 帮你写 80% 的样板代码 |
| 3️⃣ | [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) | 30 min | 自己加一个 Bounded Context |
| 4️⃣ | [GLOSSARY.md](./GLOSSARY.md) | 5 min | 看代码碰到不懂的术语随时查 |

**学完产出**:能在团队里独立接需求、写聚合、加测试。

---

### 路径 B:SaaS 多租户(总耗时 60 分钟)

适合:**做 SaaS 平台 / 想给现有系统加多租户**

| 顺序 | 教程 | 时长 | 学完你能做什么 |
|------|------|------|----------------|
| 1️⃣ | [GETTING-STARTED.md](./GETTING-STARTED.md) | 10 min | 跑通项目 |
| 2️⃣ | [TUTORIAL-MCP.md](./TUTORIAL-MCP.md) | 5 min | 用 AI 帮你写租户相关的样板 |
| 3️⃣ | [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md) | 15 min | 业务实体自动按租户隔离 |
| 4️⃣ | [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) | 30 min | 给 Payment 加多租户支持 |

**学完产出**:能服务一万个客户,数据互不可见。

---

### 路径 C:微服务拆分(总耗时 115 分钟)

适合:**单体撑不住了 / 想从模块化单体拆成微服务**

| 顺序 | 教程 | 时长 | 学完你能做什么 |
|------|------|------|----------------|
| 1️⃣ | [GETTING-STARTED.md](./GETTING-STARTED.md) | 10 min | 跑通项目 |
| 2️⃣ | [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) | 30 min | 加 Payment BC,理解"标准流程" |
| 3️⃣ | [BEST-PRACTICES.md](./BEST-PRACTICES.md) | 30 min | 掌握团队规范,避免烂代码 |
| 4️⃣ | [TUTORIAL-MICROSERVICES.md](./TUTORIAL-MICROSERVICES.md) | 60 min | 拆服务、接 YARP 网关、配 Saga |

**学完产出**:能把单体拆成 5 个微服务,带网关,带分布式事务。

---

## 📖 教程 0:GETTING-STARTED.md(10 分钟跑通)

> **基础中的基础**——本教程目录下所有其他教程都假定你已经跑通了这里。

### 学完产出

- ✅ 本地能跑 `docker compose up -d` 启动 PostgreSQL
- ✅ `dotnet run` 启动 API,在 <http://localhost:5000/scalar> 看到交互式 API 文档
- ✅ 用 curl / Postman / Scalar 调用 Ordering / Inventory / Coupon 三个 BC
- ✅ 能用 .NET Aspire 一键启动整套开发环境
- ✅ 提交你的第一个 PR

### 内容速览

| 章节 | 时长 | 重点 |
|------|------|------|
| 1. 环境准备(Win/macOS/Linux) | 2 min | .NET 10 SDK、Docker、IDE |
| 2. PostgreSQL 启动(Docker / 不含 Docker) | 2 min | 两种方式任选 |
| 3. 克隆 + 启动 + 看文档 | 1 min | `git clone` → `dotnet run` → <http://localhost:5000/scalar> |
| 4. Aspire 编排模式 | 1 min | 一键起所有服务 |
| 5. 跑测试 | 1 min | `dotnet test` 验证一切正常 |
| 6. 错误排查速查 | 2 min | 8 个最常见错误 |
| 7. 提第一个 PR | 1 min | Fork → Clone → Branch → Commit → PR |

### 适合谁

- 第一次接触 DDDJNet
- 想给团队搭开发环境
- 想知道"项目能跑起来吗"

### 立即开始 👉 [GETTING-STARTED.md](./GETTING-STARTED.md)

---

## 📖 教程 1:TUTORIAL-MCP.md(5 分钟接入 AI 助手)

> **效率倍增器**——让 Claude / Cursor / GitHub Copilot 变成 DDD 领域建模助手,自动生成 80% 的样板代码。

### 学完产出

- ✅ Claude Desktop 接入 DDDJNet MCP Server
- ✅ Cursor / VS Code + Copilot 接入
- ✅ 用 AI 一键生成 `Order` 聚合根(8 个 .cs 文件)
- ✅ 用 AI 自动写 8 个单元测试
- ✅ 用 AI 审查你写的聚合设计,指出 DDD 违反点

### 内容速览

| 章节 | 时长 | 重点 |
|------|------|------|
| 1. MCP 协议介绍 | 30 s | 理解 AI ↔ 工具的标准化 |
| 2. Claude Desktop 集成 | 1 min | 改 `claude_desktop_config.json` |
| 3. Cursor 集成 | 1 min | 改 `~/.cursor/mcp.json` |
| 4. VS Code + Copilot 集成 | 1 min | 改 `settings.json` |
| 5. 实战 1:生成 Order 聚合 | 30 s | `@dddjnet generate_aggregate` |
| 6. 实战 2:写单元测试 | 30 s | `@dddjnet generate_unit_test` |
| 7. 实战 3:审查聚合 | 30 s | `@dddjnet validate_aggregate_design` |

### 适合谁

- 觉得"写 private set; + 工厂方法太重复"
- 想让 AI 帮你做 Code Review
- 团队代码风格不统一,想用 AI 强制规范

### 立即开始 👉 [TUTORIAL-MCP.md](./TUTORIAL-MCP.md)

---

## 📖 教程 2:TUTORIAL-PAYMENT.md(30 分钟加 Payment 上下文)

> **标准流程范本**——这是 DDDJNet 加 Bounded Context 的"标准 SOP",学会这一个,其他 BC 都能照着做。

### 学完产出

- ✅ 完整的 `Payment` 聚合根(状态机: Pending → Authorized → Captured → Settled → Refunded)
- ✅ `TransactionId` 值对象 + `PaymentMethod` / `PaymentStatus` 智能枚举
- ✅ `IPaymentRepository` 接口 + EF Core 实现
- ✅ `CreatePayment` / `CapturePayment` / `RefundPayment` Command + FluentValidation
- ✅ `GetPaymentById` / `ListPayments` Query
- ✅ Minimal API 端点(5 个 REST 接口)
- ✅ 11 个单元测试(测不变量、状态机、领域事件)
- ✅ `PaymentAuthorizedEvent` 自动入 Outbox

### 内容速览

| 步骤 | 内容 | 时长 | 关键产出 |
|------|------|------|---------|
| 0 | 业务建模(Event Storming) | 3 min | 状态机图 + 事件列表 |
| 1 | 领域层 | 8 min | 聚合根 + 值对象 + 智能枚举 + 事件 |
| 2 | 应用层 | 6 min | Command/Query + Validator |
| 3 | 基础设施层 | 4 min | EF Core Configuration + Repository |
| 4 | API 层 | 3 min | Minimal API 端点 |
| 5 | 单元测试 | 4 min | 11 个测试 |
| 6 | 跑起来 + curl 验证 | 2 min | 端到端验证 |

### 适合谁

- 想给 DDDJNet 加新业务模块
- 想知道"领域层/应用层/基础设施层/API 层"怎么分工
- 想看 DDD 实践代码长什么样

### 立即开始 👉 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md)

---

## 📖 教程 3:TUTORIAL-MULTI-TENANT.md(15 分钟接入多租户)

> **SaaS 标配**——让你的应用"一个服务多个客户,客户之间数据互不可见"。

### 学完产出

- ✅ 业务实体继承 `IMultiTenant`,自动按租户隔离
- ✅ EF Core Global Query Filter,业务代码无感
- ✅ `HeaderTenantResolver` + 4 种解析策略(Header / JWT / Subdomain / Query)
- ✅ `TenantResolutionMiddleware` 自动设置 `ITenantContext`
- ✅ 多租户隔离单元测试 + 集成测试
- ✅ 平台运营后台:跨租户查询(显式 opt-in)
- ✅ `IgnoreQueryFilters()` 跨租户查询范式

### 内容速览

| 步骤 | 内容 | 时长 |
|------|------|------|
| 1 | 确认框架支持 | 1 min |
| 2 | 业务实体继承 `IMultiTenant` | 3 min |
| 3 | EF Core 全局查询过滤器 | 3 min |
| 4 | 配置 `HeaderTenantResolver` + 中间件 | 2 min |
| 5 | 多租户感知的时间提供者 + 审计 | 2 min |
| 6 | 写测试验证隔离 | 3 min |
| 7 | 跨租户查询处理 | 1 min |

### 适合谁

- 做 SaaS 平台
- 企业内部多部门系统
- 想给已有 DDDJNet 应用加多租户

### 立即开始 👉 [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md)

---

## 📖 教程 4:BEST-PRACTICES.md(30 分钟做架构体检)

> **团队级规范**——不只让代码"能跑",还要"跑得稳、改得动、传得下去"。

### 学完产出

- ✅ 团队级代码规范(命名、目录结构、依赖规则)
- ✅ 架构依赖测试(NetArchTest):Domain 不依赖 Infrastructure
- ✅ 异常处理规范:用 `Result<T>` 而不是 `throw`
- ✅ 测试覆盖率门槛:领域层 100% 覆盖
- ✅ Code Review 检查清单
- ✅ CI/CD 流水线规范
- ✅ Git Workflow(Git Flow + Conventional Commits)

### 内容速览

| 章节 | 重点 |
|------|------|
| 1. 架构原则 | Clean Architecture / Onion / 六边形 |
| 2. 分层规则 | Domain 不引用 Infrastructure |
| 3. 命名规范 | 聚合根 / 值对象 / 事件命名 |
| 4. 异常 vs Result | 何时用 `throw`,何时用 `Result.Failure` |
| 5. 测试策略 | 单元 / 集成 / 端到端,金字塔 |
| 6. Code Review | 30 项检查清单 |
| 7. CI/CD | GitHub Actions / Azure DevOps |
| 8. Git Workflow | Conventional Commits + PR 模板 |

### 适合谁

- Tech Lead 想推团队规范
- 团队代码风格不统一
- 接手遗留 DDDJNet 项目,想 refactor

### 立即开始 👉 [BEST-PRACTICES.md](./BEST-PRACTICES.md)

---

## 📖 教程 5:TUTORIAL-MICROSERVICES.md(60 分钟拆微服务)

> **从单体到微服务**——业务跑顺了,下一步:把 Payment 拆成独立服务,接 YARP 网关,加 Saga 跨服务事务。

### 学完产出

- ✅ 把 Payment 拆成独立 `DDDJNet.PaymentService` 微服务
- ✅ YARP API Gateway,统一入口 + 路由聚合
- ✅ RabbitMQ / Kafka 消息总线,跨服务通信
- ✅ Saga 模式:下单 → 锁库存 → 支付 → 扣券,失败补偿
- ✅ Outbox Pattern:事件不丢
- ✅ 服务发现 + 健康检查(.NET Aspire)
- ✅ OpenTelemetry 分布式追踪(一个请求跨 3 个服务能看全)

### 内容速览

| 阶段 | 内容 | 时长 |
|------|------|------|
| 1. 拆分策略 | 按 Bounded Context 拆 vs 按团队拆 | 10 min |
| 2. 拆 Payment 服务 | 独立项目 + 独立数据库 | 15 min |
| 3. YARP 网关 | 路由聚合 + 限流 + 熔断 | 10 min |
| 4. 消息总线 | RabbitMQ + Outbox | 10 min |
| 5. Saga 编排 | 跨服务事务 + 补偿 | 10 min |
| 6. 可观测性 | OpenTelemetry + Aspire Dashboard | 5 min |

### 适合谁

- 单体撑不住了,需要拆服务
- 团队 ≥ 5 人,需要按服务划分
- 想做跨服务事务(Saga)

### 立即开始 👉 [TUTORIAL-MICROSERVICES.md](./TUTORIAL-MICROSERVICES.md)

---

## 🧰 配套:术语表 · 贡献指南 · 路线图

这些不是教程,但是必查的参考。

### 📖 [GLOSSARY.md](./GLOSSARY.md) — 术语表

> 200+ DDD / 微服务 / .NET 术语,每个都有 DDDJNet 的实现示例。

| 类别 | 示例条目 |
|------|---------|
| DDD 概念 | Aggregate Root、Value Object、Domain Event、Saga、CQRS、Outbox |
| 微服务 | Bounded Context、Service Discovery、Circuit Breaker、API Gateway |
| .NET | MediatR、FluentValidation、EF Core、HybridCache、Minimal API |
| 架构 | Clean Architecture、Onion、Hexagonal、Repository、Unit of Work |

### 🤝 [CONTRIBUTING-GUIDE.md](./CONTRIBUTING-GUIDE.md) — 贡献指南

> 想给 DDDJNet 提 PR / 提 Issue 必读。

涵盖:
- ✅ 提 PR 的完整流程(Fork → Clone → Branch → Commit → PR)
- ✅ Commit 规范(Conventional Commits)
- ✅ Issue 模板说明
- ✅ 第一次贡献清单
- ✅ Reviewer 期望
- ✅ 常见拒绝原因(10 个)

### 🗺️ [ROADMAP.md](./ROADMAP.md) — 路线图

> DDDJNet 接下来 24 个月要做什么。

| 版本 | 时间 | 主题 |
|------|------|------|
| **v1.0** | 2026 Q3 | ✅ 已发布:稳定核心 + 6 个教程 |
| **v1.1** | 2026 Q4 | HybridCache + 多租户 + Inbox |
| **v1.2** | 2027 Q1 | Wolverine 集成 + Carter 适配 |
| **v2.0** | 2027 | Event Sourcing + Distributed Saga + Native AOT |
| **v3.0** | 2028 | Service Mesh first-class citizen |

---

## ❓ 我应该先学哪个?

用决策树找答案:

```
                    你是?
                     │
        ┌────────────┼────────────┐
        ▼            ▼            ▼
    第一次接触    已有 DDDJNet   SaaS 系统
    DDDJNet       项目         开发者
        │            │            │
        ▼            ▼            ▼
   GETTING-      TUTORIAL-     GETTING-STARTED
   STARTED       MCP.md         │
   (10 min)      (5 min)        ▼
        │            │         TUTORIAL-
        ▼            ▼         MULTI-TENANT
   TUTORIAL-     TUTORIAL-     (15 min)
   MCP.md        PAYMENT.md
   (5 min)       (30 min)
        │            │
        ▼            ▼
   TUTORIAL-     TUTORIAL-
   PAYMENT.md    MICROSERVICES
   (30 min)      (60 min)
```

### 🆘 我卡住了,怎么办?

| 问题类型 | 看哪篇 |
|---------|--------|
| 环境跑不起来 | [GETTING-STARTED.md](./GETTING-STARTED.md) 第 6 章"错误排查" |
| 编译报错 | [TROUBLESHOOTING.md](./TROUBLESHOOTING.md) |
| 不知道某层放什么 | [ARCHITECTURE.md](./ARCHITECTURE.md) |
| 术语看不懂 | [GLOSSARY.md](./GLOSSARY.md) |
| 想看 DDD 模式实战 | [PATTERNS.md](./PATTERNS.md) |
| 团队规范不清楚 | [BEST-PRACTICES.md](./BEST-PRACTICES.md) |
| 想问问题 / 提 PR | [COMMUNITY.md](./COMMUNITY.md) |

---

## 📊 学习路径对照表

| 你的角色 | 推荐路径 | 总耗时 |
|---------|---------|--------|
| **新入职开发者** | GETTING-STARTED → TUTORIAL-MCP → TUTORIAL-PAYMENT → GLOSSARY | 50 min |
| **架构师** | GETTING-STARTED → ARCHITECTURE → BEST-PRACTICES → TUTORIAL-MICROSERVICES | 130 min |
| **SaaS 团队** | GETTING-STARTED → TUTORIAL-MCP → TUTORIAL-MULTI-TENANT | 30 min |
| **Tech Lead** | 全读 + ROADMAP + CONTRIBUTING-GUIDE | 180 min |
| **AI 工程师** | GETTING-STARTED → TUTORIAL-MCP → MCP.md | 30 min |

---

## 🏁 学习建议

### 1. 不要试图一次学完

DDDJNet 教程**总计 6 篇,150 分钟**。建议**每天 1 篇**,边学边做,而不是周末突击 3 小时。

### 2. 一定要跑代码

每篇教程都"号称 5 ~ 30 分钟",但那**只是看的时间**。**真正跑通 + 改 + 调试**可能需要 1.5 ~ 2 倍时间。

### 3. 边学边用 AI

强烈建议**边读 TUTORIAL-PAYMENT,边用 TUTORIAL-MCP 提到的 AI 工具**——效率提升 3 倍。

### 4. 遇到不懂的术语先查 GLOSSARY

[GLOSSARY.md](./GLOSSARY.md) 里有 200+ 条术语,每个都带 DDDJNet 实现例子。**别死磕,先查表**。

### 5. 学完分享

读完一篇教程,在团队群里发个"我学完了 TUTORIAL-PAYMENT"——既巩固知识,也帮团队建立学习文化。

---

## ⏭️ 准备好开始了吗?

- **第一次来?** 👉 [GETTING-STARTED.md](./GETTING-STARTED.md)(10 分钟,跑通项目)
- **想用 AI 加速?** 👉 [TUTORIAL-MCP.md](./TUTORIAL-MCP.md)(5 分钟,接 MCP)
- **想加业务?** 👉 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md)(30 分钟,加 Payment BC)
- **做 SaaS?** 👉 [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md)(15 分钟,多租户)
- **想拆微服务?** 👉 [TUTORIAL-MICROSERVICES.md](./TUTORIAL-MICROSERVICES.md)(60 分钟,YARP + Saga)

---

## 📜 相关文档

| 文档 | 用途 |
|------|------|
| [INDEX.md](./INDEX.md) | 全文档索引(适合文档搜索) |
| [ARCHITECTURE.md](./ARCHITECTURE.md) | DDDJNet 架构详解 |
| [PATTERNS.md](./PATTERNS.md) | DDD 战术模式大全 |
| [COMPARISON.md](./COMPARISON.md) | DDDJNet vs ABP / Furion / 其他 |
| [FAQ.md](./FAQ.md) | 常见问题 |
| [ROADMAP.md](./ROADMAP.md) | 24 个月路线图 |
| [CONTRIBUTING-GUIDE.md](./CONTRIBUTING-GUIDE.md) | 贡献指南 |
| [GLOSSARY.md](./GLOSSARY.md) | 术语表 |
| [COMMUNITY.md](./COMMUNITY.md) | 社区资源 |

---

<div align="center">

🎓 **教程目录** · 📚 [GETTING-STARTED](./GETTING-STARTED.md) · 🤖 [TUTORIAL-MCP](./TUTORIAL-MCP.md) · 💳 [TUTORIAL-PAYMENT](./TUTORIAL-PAYMENT.md) · 🏢 [TUTORIAL-MULTI-TENANT](./TUTORIAL-MULTI-TENANT.md) · 🛠 [BEST-PRACTICES](./BEST-PRACTICES.md) · 🌐 [TUTORIAL-MICROSERVICES](./TUTORIAL-MICROSERVICES.md)

**DDDJNet — 让 DDD 微服务变得简单**

</div>
