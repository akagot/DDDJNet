<div align="center">

# 🤝 参与贡献 DDDJNet

### 一个人走得快，一群人走得远 —— 欢迎你加入我们一起搞事情！

</div>

---

## 🎉 先说一句

嘿，朋友！👋 不管你是 DDD 老司机还是刚入坑的新人，只要你对**让代码更贴近业务、让架构更经得起变化**这件事有兴趣，DDDJNet 就欢迎你。

开源项目的灵魂是社区，每一个 Issue、每一条 PR、每一次讨论都在让这个框架变得更好。别担心自己的改动"太小"—— typo 修复、注释润色、文档补充都是实打实的贡献。**先跑起来，再读代码，然后动手改，就这么简单。** 💪

---

## 🛠️ 开发环境准备

开搞之前，先把家伙事儿备齐：

| 工具 | 版本要求 | 说明 |
|------|---------|------|
| **.NET SDK** | 10.0 或更高 | 框架基于 .NET 10，老版本跑不动 |
| **Docker** | 任意现代版本 | 用来一键起 PostgreSQL，省得本地装数据库 |
| **Git** | 2.30+ | 老规矩 |
| **IDE** | 任选其一 | 见下方推荐 👇 |

### IDE 推荐

- 🥇 **JetBrains Rider**：.NET 党的最爱，重构、导航、测试体验一绝（有免费开源授权哦）
- 🥈 **Visual Studio Code** + C# Dev Kit：轻量、跨平台、插件生态丰富，够用就好
- 🥉 **Visual Studio 2022**：Windows 上的老牌选手，功能最全但比较"重"

> 💡 不管用哪个，记得装上 **EditorConfig 支持**，项目根目录的 `.editorconfig` 会自动帮你保持代码风格一致。

---

## 🚀 快速开始贡献

### 1. Fork & 克隆代码

先在 GitHub 上 Fork 本仓库到你自己的账号下，然后：

```bash
git clone https://github.com/<你的用户名>/DDDJNet.git
cd DDDJNet
git remote add upstream https://github.com/DDDJNet/DDDJNet.git   # 留着以后同步上游
```

### 2. 还原依赖

```bash
dotnet restore
dotnet build
```

第一次构建会拉一堆 NuGet 包，喝杯 ☕ 等一下就好。

### 3. 启动数据库

```bash
docker compose up -d   # 一键拉起 PostgreSQL 17
```

### 4. 跑测试

```bash
dotnet test
```

看到一片绿油油的 ✅ 就说明环境 OK 啦！测试文件本身就是"如何使用框架"的活教材，强烈建议先读一遍 [`tests/DDDJNet.Tests/`](./tests/DDDJNet.Tests/)。

---

## 📏 代码规范

### 命名约定

| 类型 | 风格 | 示例 |
|------|------|------|
| 类名、方法名、属性 | PascalCase | `AggregateRoot`、`MarkAsPaid()` |
| 私有字段 | _camelCase | `_unitOfWork` |
| 局部变量、参数 | camelCase | `orderId`、`cancellationToken` |
| 接口 | I 前缀 + PascalCase | `IRepository<T>` |
| 泛型类型参数 | T 开头 | `TEntity`、`TKey` |

### 注释要求：**中文优先** 🇨🇳

- 所有 **public** 类、方法、属性必须有中文 XML 注释（`/// <summary>`），让读源码像读教程。
- 复杂业务逻辑要写"为什么这么干"的注释，而不是"干了什么"。
- TODO 用 `// TODO: 描述` 格式，方便全局搜索。

```csharp
/// <summary>
/// 聚合根基类，封装领域事件收集与并发版本控制。
/// </summary>
/// <typeparam name="TId">强类型 Id 类型</typeparam>
public abstract class AggregateRoot<TId> : Entity<TId>
{
    // ...
}
```

### DDD 分层纪律（重点中的重点 ⚠️）

详见下方 [DDD 分层纪律提醒](#-ddd-分层纪律提醒)，这是本项目最容易踩坑的地方，**PR review 时必查**。

### 提交前自检清单

每次 push 之前，过一遍这个 checklist：

- [ ] `dotnet build` 零警告零错误
- [ ] `dotnet test` 全部通过
- [ ] 新增功能补了对应的单元测试
- [ ] public 成员都有中文 XML 注释
- [ ] 没有破坏 DDD 分层纪律（领域层零依赖、应用层不碰 DbContext）
- [ ] 提交信息符合 Conventional Commits 规范

---

## 📝 Git 提交信息规范

我们采用 [**Conventional Commits**](https://www.conventionalcommits.org/zh-hans/) 规范，让提交历史自带"目录"，自动生成 changelog 也方便。

### 格式

```
<type>(<scope>): <subject>

<body>

<footer>
```

- **type**：提交类型（见下表）
- **scope**（可选）：影响范围，比如 `domain`、`application`、`api`、`infra`、`docs`
- **subject**：简短描述，**用中文**，祈使语气，结尾不加句号
- **body**（可选）：详细说明，每行不超过 72 字符
- **footer**（可选）：BREAKING CHANGE 或关联 Issue，比如 `Closes #42`

### 类型速查

| type | 干啥用的 |
|------|---------|
| `feat` | ✨ 新功能 |
| `fix` | 🐛 修 bug |
| `docs` | 📝 改文档 |
| `style` | 💄 代码格式（不影响逻辑，比如空格、分号） |
| `refactor` | ♻️ 重构（既不是加功能也不是修 bug） |
| `perf` | ⚡ 性能优化 |
| `test` | 🧪 加测试或修测试 |
| `build` | 📦 构建系统、依赖变更 |
| `ci` | 👷 CI 配置 |
| `chore` | 🔧 杂活儿（不影响 src 或 tests） |
| `revert` | ⏪ 回滚某次提交 |

### 中文示例

```
feat(domain): 新增 Order 聚合根的状态机校验

订单状态变更前检查是否允许从当前状态流转，
非法转换返回 Conflict 错误而非抛异常。
```

```
fix(infra): 修复领域事件分发时丢失聚合 Id 的问题

原因：SaveChanges 后聚合已被跟踪重置，事件里读不到 Id。
改为在拦截器中提前快照聚合 Id。
```

```
docs: 补充 CONTRIBUTING 中的分支策略说明
```

```
refactor(application): 把订单查询的映射逻辑抽到独立方法

减少 Handler 里的样板代码，方便后续复用。
```

```
test(domain): 为 Money 值对象的运算重载补充单元测试

覆盖加法溢出、币种不一致、负数金额等边界场景。
```

```
chore: 升级 Serilog 到 4.3.1
```

> 💡 **小贴士**：一个提交只干一件事。功能拆 + 测试拆是两个提交，review 起来更清晰。

---

## 🌿 分支策略

### 分支命名

| 分支类型 | 命名格式 | 示例 |
|---------|---------|------|
| 主干 | `main` | 始终可发布、可跑通测试 |
| 新功能 | `feature/<简短描述>` | `feature/order-state-machine` |
| 修 bug | `fix/<简短描述>` | `fix/event-dispatch-id-lost` |
| 改文档 | `docs/<简短描述>` | `docs/architecture-deep-dive` |
| 重构 | `refactor/<简短描述>` | `refactor/repository-base` |

### PR 流程

1. **从最新的 `main` 切分支**：
   ```bash
   git checkout main
   git pull upstream main
   git checkout -b feature/your-cool-feature
   ```

2. **勤提交、勤推送**到自己的 Fork，方便随时备份和早 review。

3. **保持分支干净**：开发中途如果 `main` 有更新，用 rebase 而不是 merge：
   ```bash
   git fetch upstream
   git rebase upstream/main
   ```

4. **开 PR**：标题就用 Conventional Commits 格式，描述里说清楚：
   - 这个 PR 解决了什么问题 / 加了什么功能
   - 怎么测试的（贴个测试命令或截图）
   - 关联的 Issue（`Closes #123`）

5. **等 Review**：maintainer 会尽快 review，可能提一些修改建议，别紧张，大家都是来把东西做好的。

6. **合并**：通过后会 squash merge 进 `main`，保持历史清爽。

### PR 检查项

CI 会自动跑这些，PR 前最好本地先过一遍：

- ✅ `dotnet build` 通过，零警告
- ✅ `dotnet test` 全绿
- ✅ 代码风格符合 `.editorconfig`
- ✅ 提交信息符合 Conventional Commits

---

## 🧱 DDD 分层纪律提醒

这是 DDDJNet 的"宪法"，违反宪法的 PR 一律打回 ⚖️

### 依赖方向铁律

```
Api  →  Application  →  Domain
 ↑         ↑              ↑
 └─────────┴──────────────┴── 依赖 Shared

Infrastructure  →  Application（接口） + Domain（接口）
```

**外层依赖内层，内层绝不依赖外层。** 这是 DDD/Clean Architecture 的灵魂。

### 领域层（`DDDJNet.Domain`）—— 零依赖的心脏 ❤️

- ❌ **禁止**引用 EF Core、MediatR、HttpContext、任何基础设施包
- ❌ **禁止**定义 `DbContext`、`IRepository` 的实现
- ✅ 只能依赖 `DDDJNet.Shared` 和 `MediatR.Contracts`（领域事件接口的极简契约，不算框架依赖）
- ✅ 仓储接口定义在领域层，实现在基础设施层（依赖倒置）

```csharp
// ✅ 领域层正确的姿势
namespace DDDJNet.Domain.Ordering.Orders;

public class Order : AggregateRoot<OrderId>
{
    public Result MarkAsPaid() { ... }   // 纯业务逻辑，返回 Result
}
```

```csharp
// ❌ 领域层绝对禁止的写法
public class Order
{
    public async Task SaveAsync(DbContext db) { ... }   // 谁让你碰 EF 了！
}
```

### 应用层（`DDDJNet.Application`）—— 编排者，不碰基础设施 🎯

- ❌ **禁止**直接使用 `DbContext`、`DbSet`
- ✅ 通过 `IApplicationDbContext`、`IRepository<T>` 这些接口和基础设施层打交道
- ✅ 只关心：编排命令/查询、调用领域方法、做映射、跑校验

```csharp
// ✅ 应用层正确的姿势
public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    private readonly IOrderRepository _repo;   // 接口，不是 DbContext
    public async Task<Result<OrderDto>> Handle(...) { ... }
}
```

### 基础设施层（`DDDJNet.Infrastructure`）—— 实现，不定义业务 🔧

- ✅ 实现 `IRepository`、`IApplicationDbContext`
- ✅ 处理 EF Core 映射、领域事件分发拦截器、外部服务对接
- ❌ 不写业务规则，业务规则归领域层

### Shared（`DDDJNet.Shared`）—— 共享内核 🤝

- ✅ 放 `Result`、`Error`、`Specification` 基类、`IDateTimeProvider` 这种跨层通用的小工具
- ❌ 别把它当"杂物间"，凡是放进来的人都该问一句：**"这个东西真的所有层都需要吗？"**

---

## 💬 沟通渠道

- 🐛 **Bug / 建议**：直接开 [Issue](../../issues)，描述清楚复现步骤和期望行为
- 💡 **大功能讨论**：先开 Issue 讨论，达成共识再动手写代码，避免白干
- 🙋 **疑问**：Issue 区提问，没有"傻问题"，只有没问出来的问题

---

## 🙏 致谢

每一个为 DDDJNet 贡献过代码、提过 Issue、写过文档、点过 ⭐ 的你，都是这个项目不可或缺的一部分。

感谢你愿意把宝贵的时间分给这个开源项目，让我们一起把 .NET 生态里的 DDD 实践做得更好、更接地气。❤️

> **Code is poetry. Contributions are love letters.** 💌

<div align="center">

**Happy coding, happy contributing! 🚀**

Made with ☕ and 💜 by DDDJNet Contributors

</div>
