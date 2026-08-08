<div align="center">

# 🤝 CONTRIBUTING-GUIDE.md

# DDDJNet 贡献指南

**让你的第一个 PR 顺利合并 · 30 分钟看完所有规范**

</div>

> 欢迎加入 DDDJNet 社区!本文档是**所有贡献者的入门必读**。
>
> 读完它,你会知道:
> - ✅ 提 PR 的完整流程(Fork → Clone → Branch → Commit → PR)
> - ✅ Commit 规范(Conventional Commits)
> - ✅ Issue 模板说明
> - ✅ 第一次贡献清单
> - ✅ Reviewer 期望什么
> - ✅ 常见 PR 被拒原因(10 个)

---

## 📑 目录

- [🌟 欢迎 & 行为准则](#-欢迎--行为准则)
- [🎯 我能贡献什么?](#-我能贡献什么)
- [🚀 第一次贡献完整流程](#-第一次贡献完整流程)
- [📋 PR 流程详解](#-pr-流程详解)
- [✍️ Commit 规范 (Conventional Commits)](#️-commit-规范-conventional-commits)
- [📑 Issue 模板说明](#-issue-模板说明)
- [✅ 第一次贡献清单](#-第一次贡献清单)
- [🔍 Reviewer 期望](#-reviewer-期望)
- [🚫 常见 PR 被拒原因(10 个)](#-常见-pr-被拒原因10-个)
- [🏅 贡献者等级 & 权益](#-贡献者等级--权益)
- [❓ 常见问题](#-常见问题)

---

## 🌟 欢迎 & 行为准则

### 我们欢迎所有贡献

DDDJNet 由社区驱动——**你**决定它的发展方向。贡献**不只是写代码**,还包括:

| 贡献类型 | 例子 | 重要度 |
|---------|------|--------|
| 🐛 **报告 Bug** | 提 Issue、写复现步骤 | ⭐⭐⭐ |
| 📖 **改进文档** | 修错别字、补例子、写翻译 | ⭐⭐⭐ |
| 💡 **提功能建议** | 描述场景 + 用例 + 替代方案 | ⭐⭐ |
| 🧪 **写测试** | 增加覆盖率、补充边界场景 | ⭐⭐ |
| 🔌 **贡献代码** | 修 Bug、加功能、Refactor | ⭐⭐⭐ |
| 🎨 **设计资产** | Logo、Banner、UI 模板 | ⭐ |
| 💬 **回答问题** | 在 Discussions / Slack 帮新人 | ⭐⭐⭐ |
| 📢 **宣传推广** | 写博客、录视频、办分享 | ⭐⭐ |

> 💡 **新手友好**:即使你第一次提 PR,我们的维护者也会耐心指导。**别担心问"蠢问题"**——没有蠢问题。

### 行为准则

我们遵守 [Contributor Covenant 2.1](https://www.contributor-covenant.org/zh-cn/version/2/1/code_of_conduct/)。简单说:

- 🤝 友好、包容、专业
- 🚫 不容忍任何形式的骚扰、歧视
- 🛡️ 违规由核心团队 7 天内处理

---

## 🎯 我能贡献什么?

### 适合新手的"good first issue"

我们专门标记了适合新手的 issue,标签为 **`good first issue`**。

适合的 issue 类型:
- 📖 文档错别字 / 翻译 / 补充例子
- 🧪 增加测试覆盖
- 🐛 标记为 "bug" 且无 "complex" 标签
- 🎨 简单的 UI/资产改进

> 👉 查看 [good first issues 列表](https://github.com/dddjnet/dddjnet/issues?q=is%3Aopen+is%3Aissue+label%3A%22good+first+issue%22)

### 中等难度

标签为 **`help wanted`** 或 **`enhancement`** 的 issue。

适合的 issue 类型:
- 加新的 BC(参考 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md))
- 重构一个具体模块
- 接入新工具(如 Redis 缓存、Polly 熔断)

### 高级

标签为 **`architecture`** 或 **`breaking-change`** 的 issue。

适合:
- 修改核心 API
- 引入新依赖
- 改架构决策

> ⚠️ **重要**:高级 issue 务必**先在 Discussions 发起 RFC**,得到核心团队同意后再开始写代码。

---

## 🚀 第一次贡献完整流程

下面以"修一个文档错别字"为例,带你走完整流程。

### 步骤 1:Fork 仓库

1. 打开 <https://github.com/dddjnet/dddjnet>
2. 点右上角 **Fork** 按钮
3. 你的账号下出现 `github.com/<your-name>/dddjnet`

### 步骤 2:Clone 到本地

```bash
# Clone 你的 fork
git clone https://github.com/<your-name>/dddjnet.git
cd dddjnet

# 添加上游(原始仓库)为 remote
git remote add upstream https://github.com/dddjnet/dddjnet.git

# 验证
git remote -v
# origin    https://github.com/<your-name>/dddjnet.git (fetch)
# origin    https://github.com/<your-name>/dddjnet.git (push)
# upstream  https://github.com/dddjnet/dddjnet.git (fetch)
# upstream  https://github.com/dddjnet/dddjnet.git (push)
```

### 步骤 3:同步最新代码

```bash
# 切到 main 分支
git checkout main

# 拉上游最新
git fetch upstream
git merge upstream/main

# 推到你自己的 fork
git push origin main
```

> 💡 **小贴士**:每次开始新工作前,都做一次 "同步最新代码"——避免和别人的工作冲突。

### 步骤 4:创建特性分支

```bash
# 命名规范:type/issue-number-short-desc
# 例:docs/234-fix-typo-in-getting-started
git checkout -b docs/234-fix-typo-in-getting-started
```

**分支命名规范**:

| 类型 | 前缀 | 示例 |
|------|------|------|
| Bug 修复 | `fix/` | `fix/178-payment-status-machine` |
| 新功能 | `feat/` | `feat/250-add-multi-tenant` |
| 文档 | `docs/` | `docs/234-fix-typo` |
| 重构 | `refactor/` | `refactor/300-simplify-aggregateroot` |
| 测试 | `test/` | `test/310-add-payment-tests` |
| 性能优化 | `perf/` | `perf/320-optimize-outbox` |
| 杂项 | `chore/` | `chore/330-update-deps` |

### 步骤 5:改代码 / 文档

以"修错别字"为例:

```bash
# 编辑文件
$EDITOR docs/GETTING-STARTED.md
# 改完保存

# 查看 diff
git diff
```

### 步骤 6:本地验证

```bash
# 跑测试
dotnet test

# 检查格式
dotnet format --verify-no-changes

# 检查 Markdown 链接
markdown-link-check docs/**/*.md

# 跑 lint
dotnet build /warnaserror
```

### 步骤 7:Commit

```bash
git add docs/GETTING-STARTED.md
git commit -m "docs: 修 GETTING-STARTED 第 23 行错别字"
```

**Commit 消息规范详见下文。**

### 步骤 8:Push 到你的 fork

```bash
git push origin docs/234-fix-typo-in-getting-started
```

### 步骤 9:开 Pull Request

1. 打开 <https://github.com/dddjnet/dddjnet>
2. 你会看到黄色的 banner:**"Compare & pull request"** → 点开
3. 填写 PR 模板(见下文)
4. 点 **Create pull request**
5. ✅ 完成!等 Reviewer 反馈

### 步骤 10:响应 Review

- **CI 必须通过** — 如果红了,点 "Details" 看日志,本地修了再 push
- **Reviewer 评论** — 认真看每条评论,逐条回应
- **修改后 push** — 同一个分支继续 commit,push 后 PR 自动更新
- **被要求 "squash and merge"** — 由 maintainer 合并时操作,你不用管

---

## 📋 PR 流程详解

### PR 标题规范

PR 标题**必须**遵循 [Conventional Commits](#️-commit-规范-conventional-commits) 规范。

```
<type>(<scope>): <description>

# 示例
feat(payment): 添加 Payment 聚合根
fix(coupon): 修复并发扣券的竞态条件
docs(readme): 更新快速开始命令
```

### PR 描述模板

打开 PR 时会自动填充,长这样:

```markdown
## 改了什么
<!-- 一句话总结这个 PR 做了什么 -->

## 为什么要改
<!-- 解决的问题 / 实现的用例 / 关联的 Issue -->

## 怎么改的
<!-- 关键设计决策、架构考虑、兼容性影响 -->

## 怎么测
<!-- 单元测试、集成测试、手动测试步骤 -->

## Checklist
- [ ] 代码遵循项目代码规范
- [ ] 新增/修改的代码有单元测试
- [ ] 文档已更新(如有必要)
- [ ] 本地 `dotnet test` 通过
- [ ] `dotnet format` 无变更
- [ ] 关联了 Issue(用 `Closes #123` 或 `Refs #123`)
- [ ] 没有引入新警告
- [ ] CHANGELOG.md 已更新(如果是用户可见变更)
```

### PR 状态说明

| 状态 | 含义 | 你的行动 |
|------|------|---------|
| 🟡 **Draft** | WIP,还不希望 review | 继续改,准备好的话点 "Ready for review" |
| 🔴 **Changes requested** | Reviewer 要求修改 | 按评论逐条修改 |
| 🟢 **Approved** | Reviewer 同意 | 等 maintainer 合并 |
| ⚪ **CI failing** | 测试/构建挂了 | 看 logs,本地修 |
| ⚫ **Closed** | PR 被关闭(可能不合并) | 看关闭原因,提新 PR |

### PR 合并策略

DDDJNet 用 **Squash and Merge**——所有 commit 会被压成一个 commit 合并到 `main`,PR 标题就是最终 commit 消息。

所以:**PR 标题要写好,这是 commit 历史的一部分!**

### PR 规模建议

| PR 规模 | 建议 |
|---------|------|
| 🟢 < 200 行 | 完美,review 友好 |
| 🟡 200 ~ 500 行 | 可以,需要清晰描述 |
| 🟠 500 ~ 1000 行 | 谨慎,拆成几个 PR |
| 🔴 > 1000 行 | 必须拆,否则难以 review |

> 💡 **小贴士**:**频繁小 PR > 偶尔大 PR**。一次改 10 行,提 3 个 PR,比一次改 30 行,提 1 个 PR 更好合并。

---

## ✍️ Commit 规范 (Conventional Commits)

DDDJNet **严格遵守** [Conventional Commits 1.0.0](https://www.conventionalcommits.org/zh-hans/)。

### 格式

```
<type>[optional scope]: <description>

[optional body]

[optional footer(s)]
```

### Type 必选

| Type | 含义 | 示例 |
|------|------|------|
| `feat` | 新功能 | `feat(payment): 添加支付聚合根` |
| `fix` | Bug 修复 | `fix(coupon): 修复并发扣券的竞态条件` |
| `docs` | 文档变更 | `docs(readme): 更新快速开始` |
| `style` | 代码格式(无逻辑变更) | `style: 删除空行` |
| `refactor` | 重构(无新功能/无 Bug 修复) | `refactor: 简化 OrderRepository` |
| `perf` | 性能优化 | `perf: 用 channel 替换队列` |
| `test` | 测试相关 | `test(payment): 添加 8 个聚合根测试` |
| `chore` | 杂项(依赖、构建等) | `chore: 升级 MediatR 到 12.4` |
| `ci` | CI/CD 相关 | `ci: 添加 lint workflow` |
| `revert` | 回滚 | `revert: 回滚 feat(payment)` |

### Scope 可选

Scope 描述变更的"范围",建议用 BC 名或模块名:

- `feat(payment)` - Payment BC
- `fix(coupon)` - Coupon BC
- `docs(readme)` - README 文档
- `refactor(infrastructure)` - Infrastructure 层
- `test(domain)` - Domain 层测试

### Description 规范

- 用**动词原形**开头:"添加"、"修复"、"更新"(不用"添加了"、"已修复")
- 不大写第一个字母
- 不加句号
- 不超过 72 字符
- 用中文(项目以中文为主)

### 完整示例

```
feat(payment): 添加 Payment 聚合根和状态机

实现 Payment 上下文的核心聚合根,包含:
- 6 个状态的状态机(Pending → Authorized → Captured → Settled → Refunded/Failed)
- 工厂方法 Place(...)
- 业务方法 Authorize/Capture/Refund/Fail/Settle
- 4 个领域事件

Closes #178
```

### 多行 commit

```bash
git commit -m "$(cat <<'EOF'
feat(payment): 添加 Payment 聚合根和状态机

实现 Payment 上下文的核心聚合根,包含:
- 6 个状态的状态机
- 工厂方法 Place(...)
- 业务方法 Authorize/Capture/Refund/Fail/Settle
- 4 个领域事件

Closes #178
EOF
)"
```

### Footer 关键字

| 关键字 | 含义 | 例子 |
|--------|------|------|
| `Closes #123` | 关闭 Issue #123 | `Closes #178` |
| `Refs #123` | 关联但不关闭 | `Refs #180` |
| `BREAKING CHANGE: ...` | 破坏性变更 | `BREAKING CHANGE: 删除 IRepository<T>.Delete()` |
| `Reviewed-by: @name` | 谁 review 了 | `Reviewed-by: @zhangsan` |

### 工具支持

DDDJNet 配了 `commitlint` + `husky`,commit 消息不合规会被拦截。

如果绕过了 pre-commit hook 强行 push,CI 也会卡住。

---

## 📑 Issue 模板说明

DDDJNet 提供 5 种 Issue 模板,选合适的:

### 1. 🐛 Bug Report (`bug_report.md`)

**何时用**:发现 DDDJNet 行为不符合预期。

**必填字段**:

```markdown
## Bug 描述
<!-- 简洁描述 Bug -->

## 复现步骤
1. 执行 X
2. 看到 Y
3. 期望 Z,实际 W

## 期望行为
<!-- 应该怎样 -->

## 实际行为
<!-- 实际怎样 -->

## 环境信息
- DDDJNet 版本:[v1.0.0]
- .NET SDK 版本:[10.0.100-preview.7]
- 操作系统:[Windows 11 / macOS 14 / Ubuntu 22.04]
- 数据库:[PostgreSQL 16.2]

## 截图 / 日志
<!-- 如果有的话 -->

## 影响范围
- [ ] 阻塞(无法使用)
- [ ] 严重(主要功能坏)
- [ ] 一般(边角问题)
- [ ] 轻微(文档/UI 小问题)
```

### 2. 💡 Feature Request (`feature_request.md`)

**何时用**:想要 DDDJNet 加新功能。

**必填字段**:

```markdown
## 功能描述
<!-- 一句话描述想要的功能 -->

## 解决的问题
<!-- 用户的什么痛点? -->

## 建议的 API
<!-- 期望的代码示例 -->

## 替代方案
<!-- 你考虑过哪些其他方案?为什么这个更好? -->

## 附加上下文
<!-- 截图、参考链接、相关 Issue -->
```

### 3. 📖 Documentation Issue (`documentation.md`)

**何时用**:发现文档错别字、缺失、错误。

**必填字段**:

```markdown
## 文档位置
<!-- 哪个文件哪一节 -->

## 问题
- [ ] 错别字
- [ ] 内容错误
- [ ] 内容缺失
- [ ] 链接失效
- [ ] 翻译不准确
- [ ] 代码示例不能跑

## 建议修改
<!-- 改成什么? -->
```

### 4. ❓ Question (`question.md`)

**何时用**:使用上的疑问,**先看 [FAQ.md](./FAQ.md) 和 [Discussions](https://github.com/dddjnet/dddjnet/discussions)**。

```markdown
## 问题
<!-- 简洁描述问题 -->

## 我已经查过的资料
- [ ] FAQ.md
- [ ] 文档站
- [ ] GitHub Discussions 搜索

## 复现代码
<!-- 最小复现代码 -->
```

### 5. ⚡ Performance Issue (`performance.md`)

**何时用**:性能问题(慢、内存泄漏、CPU 占用高)。

**必填字段**:

```markdown
## 性能问题描述
<!-- 慢在哪?高并发还是单次? -->

## 基准数据
<!-- Profile 截图、火焰图、dotnet-trace 输出 -->

## 期望性能
<!-- 期望多少 QPS / P99 / 内存占用 -->

## 环境
- [ ] CPU:
- [ ] 内存:
- [ ] 数据库:
- [ ] 并发数:
```

---

## ✅ 第一次贡献清单

提 PR 之前,逐条确认:

### 通用

- [ ] **关联了 Issue** — 在 PR 描述里写 `Closes #123` 或 `Refs #123`
- [ ] **PR 标题遵循 Conventional Commits** — `feat(payment): ...`
- [ ] **PR 描述完整** — 填了"改了什么 / 为什么 / 怎么测"
- [ ] **代码自审过** — 自己先 review 一遍,改简单问题

### 代码

- [ ] **`dotnet build /warnaserror` 通过** — 0 警告
- [ ] **`dotnet test` 通过** — 包括你新加的测试
- [ ] **`dotnet format` 无变更** — 格式已对齐
- [ ] **新增的公开 API 有 XML 文档注释** — `<summary>`, `<param>`, `<returns>`
- [ ] **新增的 BC 遵循分层** — Domain 不引用 Infrastructure
- [ ] **业务校验用 `Result<T>`** — 不抛 `Exception`
- [ ] **聚合根 setter 是 `private`** — `public set` 会被自动审查
- [ ] **领域事件用 `RaiseDomainEvent`** — 不绕过基类

### 测试

- [ ] **单元测试覆盖新逻辑** — 至少 1:1 比例
- [ ] **测试不变量** — 不只测"能不能跑"
- [ ] **测试有清晰命名** — `Method_StateUnderTest_ExpectedBehavior`
- [ ] **测试用 FluentAssertions** — `result.Should().BeTrue()`

### 文档

- [ ] **新功能有文档** — 至少一段说明 + 代码示例
- [ ] **CHANGELOG.md 已更新** — `## [Unreleased]` 段
- [ ] **关联教程更新** — 如果改了 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) 涉及的代码

### 不破坏

- [ ] **没改公开 API** — 或者明确标记 `BREAKING CHANGE:`
- [ ] **没引入新依赖** — 或者在 PR 描述里解释为什么
- [ ] **没改 CI/CD 配置** — 或者确认新 CI 跑通

---

## 🔍 Reviewer 期望

DDDJNet 的 Reviewer 期望看到:

### 1. 清晰的设计意图

PR 描述里要回答:
- **为什么这么改?** 而不是只贴 diff
- **有哪些权衡?** 列 2 ~ 3 个备选方案,为什么选这个
- **有性能/安全影响吗?** 提前指出

### 2. 完整的测试

Reviewer 会问:
- "如果某条件改变,代码会怎样?"
- "边界情况测了吗?"
- "集成测试覆盖了吗?"

如果没测,主动说明"为什么这个 case 不需要测"。

### 3. 文档同步

- 加新功能 → 更新 README / 教程
- 改 API → 更新 CHANGELOG
- 修 Bug → 描述怎么验证已修

### 4. 可维护性

- 代码能让下一个人看懂吗?
- 命名清晰吗?
- 复杂逻辑有注释吗?

### 5. 性能与安全

- 有没有 N+1 查询?
- 有没有 SQL 注入风险?
- 有没有敏感信息泄露?

### Review 时间预期

| PR 规模 | 首次 Review |
|---------|------------|
| 🟢 < 100 行 | 24 小时内 |
| 🟡 100 ~ 500 行 | 2 ~ 3 天 |
| 🟠 500 ~ 1000 行 | 1 周 |
| 🔴 > 1000 行 | 通常要求拆 PR |

> 💡 **小贴士**:**被打回不丢人**。打回是为了让 PR 更好,不是针对你。Reviewer 留言是给你"被拒绝的清单",改完再 push 就行。

---

## 🚫 常见 PR 被拒原因(10 个)

避免这些坑,大幅提升合并率:

### 1. ❌ 没有关联 Issue

**症状**:PR 描述只说"加了个新功能",没引 Issue。

**解决**:在 PR 描述里写 `Closes #123` 或 `Refs #123`。**没有 Issue 的 PR 不予 review**。

### 2. ❌ 没遵守 Commit 规范

**症状**:Commit 标题是 "fix bug" 或 "update"。

**解决**:用 Conventional Commits 格式:`fix(payment): 修复空指针` / `docs(readme): 更新快速开始`。

### 3. ❌ 改公开 API 但不标 BREAKING CHANGE

**症状**:删了 `IRepository<T>.Delete()` 方法,Footer 没写 `BREAKING CHANGE:`。

**解决**:任何破坏性变更,Footer 必须写:
```
BREAKING CHANGE: 删除 IRepository<T>.Delete(),用 Remove() 替代
```

### 4. ❌ 业务校验抛异常

**症状**:订单金额为 0 时 `throw new InvalidOperationException("金额无效")`。

**解决**:返回 `Result.Failure(Error.Validation(...))`,让调用方显式处理。

### 5. ❌ 聚合根公开 Setter

**症状**:`public Guid CustomerId { get; set; }`。

**解决**:改成 `private set;` + 工厂方法 / 业务方法。

### 6. ❌ Domain 引用 Infrastructure

**症状**:`Domain/Payments/Payment.cs` 里 `using Microsoft.EntityFrameworkCore;`。

**解决**:Domain 层**永远不引用** EF Core / ASP.NET Core / 任何基础设施。

### 7. ❌ 测试只测"能跑"

**症状**:测试只检查"调用没报错",不验证业务不变量。

**解决**:测试**业务不变量 + 状态机 + 领域事件**。看 [TUTORIAL-PAYMENT.md 第 5 步](./TUTORIAL-PAYMENT.md)。

### 8. ❌ 引入新依赖但不说

**症状**:PR 加了 `Newtonsoft.Json`,但描述里没提。

**解决**:PR 描述里**明确**列出新增的 NuGet 包,说明**为什么需要**。

### 9. ❌ 提交包含 .DS_Store / bin/obj / .vs/

**症状**:GitHub 显示 "Bin 1,398 objects" 之类的杂物。

**解决**:
```gitignore
# .gitignore 已包含,但要确认没 git add -f
git status  # 检查
```

### 10. ❌ 一个 PR 改太多东西

**症状**:一个 PR 加 Payment + Coupon + Inventory 三个 BC,2000+ 行。

**解决**:拆成 3 个 PR。每个 PR 一个独立的 BC 或独立的修改。

---

## 🏅 贡献者等级 & 权益

DDDJNet 用 GitHub 贡献者等级体系。

| 等级 | 标准 | 权益 |
|------|------|------|
| 🌱 **Contributor** | 1+ PR merged | GitHub 仓库 Collaborator 身份 |
| 🌿 **Regular** | 5+ PR merged / 3 个月内活跃 | `@Regular` 标签、Office Hours 邀请 |
| 🌳 **Maintainer** | 核心维护者提名 + 投票 | 合并权限、RFC 投票权 |
| 🏆 **Steering Committee** | 长期战略决策 | 项目方向决策权 |

### 怎么升级?

- **Contributor → Regular**:5 个 PR merge,且持续活跃
- **Regular → Maintainer**:核心团队提名 + 投票通过
- **Maintainer → Steering Committee**:项目长期贡献者(通常 ≥ 1 年)

### 怎么"被看到"

- 写有质量的 PR(不只是 typo)
- 主动 review 别人的 PR
- 在 Discussions 帮助新人
- 写博客 / 录视频
- 在大会上分享 DDDJNet

---

## ❓ 常见问题

### Q1:我英语不好,PR 描述可以用中文吗?

**A**:**可以!** DDDJNet 主仓库以中文为主,PR 描述、commit 消息、Issue 评论都可以用中文。**但**:
- 公开的代码标识符(C# 命名)用英文:`OrderId`,`ProcessPayment`。
- 公开 API 的 XML 文档注释建议中英双语。

### Q2:第一次提 PR 紧张,被 Reviewer 凶了怎么办?

**A**:**几乎不会发生**。DDDJNet 社区以"友好、包容"著称。如果遇到不友好的 review,请:
1. 在 PR 评论里礼貌指出
2. 如果 reviewer 不改,@ maintainer 介入
3. 我们有行为准则保护你

### Q3:我改的东西和别人冲突了怎么办?

**A**:
1. 先 rebase:`git fetch upstream && git rebase upstream/main`
2. 解决冲突
3. `git push --force-with-lease`(注意是 `--force-with-lease` 不是 `--force`)
4. PR 会自动更新

### Q4:我提的 PR 一直没人 review 怎么办?

**A**:
1. **3 天没动静**:在 PR 评论里 @ maintainer
2. **7 天没动静**:在 [Discussions](https://github.com/dddjnet/dddjnet/discussions) 求助
3. **14 天还没动静**:PR 会被标记为 stale,可能要 close + 重开

### Q5:我能不能提"半成品" PR?

**A**:**可以**,但要**明确标记**为 Draft:
1. PR 标题前加 `[WIP]` 或 `[Draft]`
2. 描述里说明"还差什么"
3. GitHub 状态选 "Draft"
4. 完成后点 "Ready for review"

### Q6:贡献者能拿报酬吗?

**A**:**目前不能**。DDDJNet 是 100% MIT 开源 + 社区驱动。但:
- 你的代码会被全世界看到
- 你会得到社区认可和 `@Regular` / `@Maintainer` 标签
- 顶级贡献者会被列入 [README 致谢](https://github.com/dddjnet/dddjnet#贡献者)

### Q7:怎么成为 Maintainer?

**A**:三步:
1. 持续贡献 3 ~ 6 个月
2. 至少 5 个有质量的 PR merged
3. 在 Discussions 回答问题,帮助新人
4. 等现有 Maintainer 提名

**主动申请无效**——需要现有 Maintainer 提名 + 投票。

---

## 📜 相关文档

| 文档 | 用途 |
|------|------|
| [GETTING-STARTED.md](./GETTING-STARTED.md) | 跑通项目 |
| [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) | 加新 BC 范本 |
| [BEST-PRACTICES.md](./BEST-PRACTICES.md) | 代码规范 |
| [ARCHITECTURE.md](./ARCHITECTURE.md) | 架构原则 |
| [ROADMAP.md](./ROADMAP.md) | 项目方向 |
| [COMMUNITY.md](./COMMUNITY.md) | 社区资源 |
| [TUTORIAL.md](./TUTORIAL.md) | 教程总目录 |

---

## 🎉 准备好提第一个 PR 了吗?

1. 👉 看 [good first issues](https://github.com/dddjnet/dddjnet/issues?q=is%3Aopen+is%3Aissue+label%3A%22good+first+issue%22)
2. 👉 按本指南走完整流程
3. 👉 提了之后**耐心等 review**,reviewer 会帮你变得更好

> 🌟 **每个伟大的开源项目,都从"第一个 PR"开始**。

---

<div align="center">

⭐ **你的 PR 让 DDDJNet 变得更好** ⭐

📮 问题 → [Discussions](https://github.com/dddjnet/dddjnet/discussions) · [Discord](https://discord.gg/dddjnet) · 邮件 [community@dddjnet.dev](mailto:community@dddjnet.dev)

</div>
