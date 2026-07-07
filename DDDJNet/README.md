<div align="center">

# 🚀 DDDJNet

### 让 .NET 10 + 领域驱动设计变得轻松又时髦

一个参考 [Furion](https://furion.net) 极简理念、用最新开源技术栈打造的 DDD 服务端框架。
**别再被贫血模型和面条代码折磨了** —— 用 DDDJNet，你的业务逻辑会自己"说话"。

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com)
[![License](https://img.shields.io/badge/license-MIT-green)](./LICENSE)
[![DDD](https://img.shields.io/badge/DDD-Domain%20Driven-E91E63)]()
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-FF69B4)](./CONTRIBUTING.md)

</div>

---

## ✨ 这是什么？

**DDDJNet** 是一个开箱即用的 .NET 服务端框架，核心理念是：

> **领域驱动设计（DDD）不是玄学，而是一种让代码"贴近业务、经得起变化"的思维方式。**

我们把 DDD 的核心积木（聚合根、值对象、领域事件、仓储……）都做成好用的基类，
再把当前 .NET 生态最靓的组件（MediatR、FluentValidation、Mapster、Serilog、Scalar……）拼装到位，
你只要专注于写业务，剩下的框架来兜底。

### 🎯 为什么选 DDDJNet？

| 特性 | 说明 |
|------|------|
| 🧱 **DDD 全家桶** | 聚合根、值对象、领域事件、规约模式、强类型 Id 一应俱全，拿来即用 |
| ⚡ **.NET 10 最新** | 基于 .NET 10 + Minimal API，没有历史包袱，享受最新性能与语法 |
| 🔌 **极简注册** | 一句 `AddApplication()` + `AddInfrastructure()` 完成所有组装，致敬 Furion 的 `Inject()` |
| 🧪 **可测试性拉满** | 领域层零依赖、Result 模式、时间抽象，单测想怎么写就怎么写 |
| 🛡️ **错误自解释** | 统一的 `Error`/`Result` 模型，业务失败自动映射到对应 HTTP 状态码 |
| 📖 **注释即文档** | 每个类都有详尽中文注释，读源码像读教程 |
| 🎨 **现代 API 文档** | 内置 Scalar 交互文档，比 Swagger UI 更漂亮、更快 |

---

## 🧩 技术栈（全是当下最香的）

| 关注点 | 选型 | 为什么是它 |
|--------|------|-----------|
| 运行时 | **.NET 10** | 最新 LTS 之外的稳定版，性能与语言特性拉满 |
| API | **Minimal API** | 比 Controller 更轻量，REPR 风格更清晰 |
| CQRS | **MediatR 12** | 命令/查询分离的事实标准，管道行为超好用 |
| 校验 | **FluentValidation 11** | 流式语法写校验规则，告别满屏 if |
| 映射 | **Mapster 7** | 比 AutoMapper 快几倍，零配置也能跑 |
| ORM | **EF Core 10** | .NET ORM 一哥，复杂属性支持值对象 |
| 数据库 | **PostgreSQL 17** | 功能最强的开源关系库，JSON/数组任你玩 |
| 日志 | **Serilog** | 结构化日志，查询分析无压力 |
| API 文档 | **Scalar** | 颜值即正义，交互式文档开箱即用 |
| DI 扫描 | **Scrutor** | 程序集自动注册，告别手写一堆 `AddScoped` |
| API 版本 | **Asp.Versioning** | URL 段版本 `/api/v1/`，演进无负担 |

---

## 📐 架构一图流

```
┌─────────────────────────────────────────────────────────┐
│                    DDDJNet.Api（表示层）                  │
│   Minimal API 端点 · 异常中间件 · Scalar 文档 · 事件处理器  │
└───────────────▲─────────────────────────┬──────────────┘
                │  Command/Query           │  DTO
┌───────────────┴─────────────────────────▼──────────────┐
│                DDDJNet.Application（应用层）              │
│   MediatR Handler · FluentValidation · Mapster · 管道行为 │
└───────────────▲─────────────────────────┬──────────────┘
                │  调用领域方法             │  仓储接口
┌───────────────┴─────────────────────────▼──────────────┐
│                  DDDJNet.Domain（领域层）                 │
│   聚合根 · 值对象 · 领域事件 · 规约 · 仓储接口（纯领域！）  │
└────────────────────────────────▲────────────────────────┘
                                 │  实现（依赖倒置）
┌────────────────────────────────┴────────────────────────┐
│             DDDJNet.Infrastructure（基础设施层）           │
│   EF Core DbContext · 仓储实现 · 拦截器 · 外部服务对接     │
└─────────────────────────────────────────────────────────┘
        ▲
        │  被所有层依赖
┌───────┴─────────────────────────────────────────────────┐
│           DDDJNet.Shared（共享内核）                      │
│   Result · Error · 规约基类 · 时间抽象                    │
└─────────────────────────────────────────────────────────┘
```

**依赖方向铁律**：外层依赖内层，内层绝不依赖外层。领域层是整个系统的"心脏"，零框架依赖。

---

## 🏃 30 秒快速上手

### 1. 克隆 & 还原

```bash
git clone <你的仓库地址> DDDJNet
cd DDDJNet
dotnet restore
```

### 2. 启动数据库（PostgreSQL）

```bash
docker compose up -d   # 一键拉起 PostgreSQL 17
```

### 3. 跑起来！

```bash
cd src/DDDJNet.Api
dotnet run
```

首次启动会**自动建表迁移**（`appsettings.json` 里 `Database:AutoMigrate: true`）。
打开浏览器访问 `http://localhost:5000/scalar`，就能看到漂亮的交互式 API 文档啦 🎉

### 4. 发个请求试试

```bash
# 先创建一个客户
curl -X POST http://localhost:5000/api/v1/customers \
  -H "Content-Type: application/json" \
  -d '{"name":"小明","email":"xiaoming@example.com","province":"北京","city":"北京市","street":"朝阳区"}'

# 再创建一个商品
curl -X POST http://localhost:5000/api/v1/products \
  -H "Content-Type: application/json" \
  -d '{"name":"机械键盘","sku":"KB-001","price":399,"currency":"CNY","initialStock":50}'

# 下单（用上面拿到的 customerId 和 productId）
curl -X POST http://localhost:5000/api/v1/orders \
  -H "Content-Type: application/json" \
  -d '{"customerId":"<你的customerId>","currency":"CNY","lines":[{"productId":"<你的productId>","quantity":2}]}'
```

控制台会打印出 `🎉 订单已下单！` —— 这就是领域事件在起作用！

---

## 🧠 核心 DDD 积木一览

### 聚合根 —— 业务不变量的守护者

```csharp
// 领域层：Order 聚合根。所有状态变更都经过它，规则不会被绕过
public class Order : AggregateRoot<OrderId>, IAuditableEntity
{
    public Result MarkAsPaid()
    {
        if (!Status.CanTransitionTo(OrderStatus.Paid))
            return Error.Conflict("order.invalid_transition", "状态不能这么转！");
        Status = OrderStatus.Paid;
        RaiseDomainEvent(new OrderStatusChangedEvent(...));  // 顺便广播事件
        return Result.Success();
    }
}
```

### 值对象 —— 让非法状态不可表达

```csharp
// 拿到 Email 就一定是合法的，不存在"无效邮箱"这种东西
var email = Email.Create("hello@world.com");   // ✅
var bad   = Email.Create("not-an-email");      // ❌ 直接抛异常
```

### Result 模式 —— 错误也是数据

```csharp
// 领域方法返回 Result，调用方优雅处理，不用 try-catch
var result = product.DeductStock(100);
if (result.IsFailure)
    return result.Error;  // 自动映射成 409 Conflict
```

### 规约模式 —— 业务规则可组合

```csharp
// 把"上架中的商品"封装成规约，领域层和仓储层通用
var activeSpec = Specification.For<Product>(p => p.IsActive);
var products = await _repo.FindAsync(activeSpec);
```

> 想深入理解每个积木？看 [docs/ARCHITECTURE.md](./docs/ARCHITECTURE.md) 📖

---

## 📂 项目结构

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
└── DDDJNet.sln
```

---

## 🧪 跑测试

```bash
dotnet test
```

测试文件本身就是"如何使用框架"的活教材，强烈建议读一读 [`tests/DDDJNet.Tests/`](./tests/DDDJNet.Tests/)。

---

## 📚 更多文档

| 文档 | 内容 |
|------|------|
| [架构详解](./docs/ARCHITECTURE.md) | 分层职责、依赖方向、DDD 积木深度解读 |
| [快速上手](./docs/GETTING-STARTED.md) | 从零到跑通的保姆级教程 |
| [贡献指南](./CONTRIBUTING.md) | 如何参与开发、提交规范 |
| [更新日志](./CHANGELOG.md) | 版本演进记录 |

---

## 🙏 致谢

DDDJNet 的设计灵感来自以下优秀的开源项目与思想：

- **[Furion](https://furion.net)** —— 极简注册、贴近用户的理念
- **[Clean Architecture (Jason Taylor)](https://github.com/jasontaylordev/CleanArchitecture)** —— 分层模板
- **[Domain-Driven Design](https://www.domainlanguage.com/ddd/)** —— Eric Evans 的奠基之作
- 所有被引用的开源组件的作者与社区 ❤️

---

## 📄 License

[MIT](./LICENSE) —— 随便用，商用无负担。

<div align="center">

**如果 DDDJNet 帮到了你，点个 ⭐ 就是最大的鼓励！**

Made with ☕ and 💜 by DDDJNet Contributors

</div>
