<div align="center">

# ✅ DDDJNet 发布检查清单 v1.0

### 从"代码完成"到"用户上手"——100+ 项检查,一份不漏

> **"发布不是结束,而是开始。"**

[⬅️ 返回推广策略](./PROMOTION.md) · [🚀 Star 增长剧本](./STAR-GROWTH-PLAYBOOK.md)

</div>

---

## 📋 目录

1. [发布前(T-7 ~ T-1)—— 代码 & 文档 & CI/CD](#一发布前t-7--t-1)
2. [发布中(T+0)—— GitHub Release & 社交媒体](#二发布中t0)
3. [发布后(T+1 ~ T+7)—— 监控 & 反馈](#三发布后t1--t7)
4. [复盘(T+14)—— 数据 & 改进](#四复盘t14)
5. [紧急预案—— 当事情搞砸了](#五紧急预案)

---

## 一、发布前(T-7 ~ T-1)

### 1.1 代码完成度(T-7)

> **目标**:代码 100% 完成,所有功能可用,所有测试通过

#### 核心功能

- [ ] **Domain Layer 完整**
  - [ ] `AggregateRoot<TId>` 基类
  - [ ] `ValueObject` 基类
  - [ ] `Entity<TId>` 基类
  - [ ] `DomainEvent` 基类
  - [ ] `StronglyTypedId<T>` 基类
  - [ ] `Enumeration` 智能枚举
  - [ ] `Specification<T>` 规约模式
  - [ ] `Result<T>` / `Maybe<T>` 模式
  - [ ] `Guard` 守卫子句

- [ ] **Application Layer 完整**
  - [ ] CQRS Command + Query 分离
  - [ ] MediatR 12 集成
  - [ ] FluentValidation 集成
  - [ ] Pipeline Behaviors(Logging / Validation / UnhandledException)
  - [ ] 异常处理

- [ ] **Infrastructure Layer 完整**
  - [ ] EF Core 10 + PostgreSQL
  - [ ] EF Core 10 + SQL Server
  - [ ] Outbox + Inbox 实现
  - [ ] OutboxSaveChangesInterceptor
  - [ ] DomainEventDispatchInterceptor
  - [ ] 仓储模式实现
  - [ ] SpecificationEvaluator

- [ ] **API Layer 完整**
  - [ ] Minimal API 端点
  - [ ] Rate Limiting
  - [ ] HybridCache
  - [ ] 健康检查
  - [ ] OpenTelemetry(tracing + metrics + logs)
  - [ ] 多租户
  - [ ] 软删除
  - [ ] 审计日志

- [ ] **MCP Server 完整**
  - [ ] 聚合根 MCP 资源
  - [ ] 领域规则 MCP 提示
  - [ ] 聚合根方法 MCP 工具
  - [ ] Claude / Cursor 集成测试

- [ ] **AppHost 完整**
  - [ ] .NET Aspire 9 编排
  - [ ] 4 个微服务编排
  - [ ] Service Discovery
  - [ ] Aspire Dashboard 可用

#### 测试覆盖

- [ ] **单元测试覆盖率 ≥ 80%**
  - [ ] Domain Layer 100%
  - [ ] Application Layer ≥ 90%
  - [ ] Infrastructure Layer ≥ 70%
  - [ ] Shared Layer 100%
- [ ] **集成测试(Testcontainers)**
  - [ ] PostgreSQL 集成测试
  - [ ] 完整 API 端到端测试
  - [ ] 性能基准测试
- [ ] **架构测试(NetArchTest)**
  - [ ] Domain 不依赖 Infrastructure
  - [ ] Application 不依赖 Infrastructure
  - [ ] API 命名空间一致
  - [ ] 没有循环依赖

#### 性能

- [ ] **BenchmarkDotNet 基准测试**
  - [ ] Minimal API vs MVC 性能对比
  - [ ] Aggregate 加载性能
  - [ ] Outbox 处理器吞吐
  - [ ] HybridCache 命中率
- [ ] **内存分析**
  - [ ] 0 内存泄漏
  - [ ] 关键路径无大对象分配
- [ ] **Native AOT 测试**(可选)

#### 安全

- [ ] **依赖扫描**(NuGet Audit)
  - [ ] 0 个 High/Critical 漏洞
  - [ ] 依赖更新到最新稳定版
- [ ] **OWASP Top 10 检查**
  - [ ] SQL 注入防护(EF Core 参数化)
  - [ ] XSS 防护
  - [ ] CSRF 防护
  - [ ] 安全头
  - [ ] 认证 / 授权
- [ ] **Secret 扫描**(gitleaks)
  - [ ] 0 个 Secret 泄露
- [ ] **License 合规性**
  - [ ] 所有依赖都是兼容 License
  - [ ] NOTICE 文件正确

### 1.2 文档完善度(T-5)

> **目标**:任何开发者 30 分钟能上手

#### 仓库文件

- [ ] **README.md(中文)**
  - [ ] Logo + Badges
  - [ ] 价值主张(6 大理由)
  - [ ] 架构图(Mermaid)
  - [ ] 30 秒上手命令
  - [ ] 文档导航
  - [ ] Star 趋势图
  - [ ] 贡献者列表
  - [ ] Sponsor 区域

- [ ] **README.en.md(英文)**
  - [ ] 同上,英文版

- [ ] **LICENSE**(MIT)

- [ ] **CHANGELOG.md**
  - [ ] v0.1.0 发布说明
  - [ ] 已知问题
  - [ ] 升级指南

- [ ] **CONTRIBUTING.md**
  - [ ] 提 Issue 指南
  - [ ] 提 PR 指南
  - [ ] 开发环境搭建
  - [ ] 代码规范

- [ ] **CODE_OF_CONDUCT.md**

- [ ] **SECURITY.md**
  - [ ] 漏洞报告流程
  - [ ] 联系方式

- [ ] **PULL_REQUEST_TEMPLATE.md**

- [ ] **ISSUE_TEMPLATE/**
  - [ ] bug_report.md
  - [ ] feature_request.md
  - [ ] question.md

#### docs/ 目录

- [ ] **GETTING-STARTED.md** —— 5 分钟教程
- [ ] **TUTORIAL.md** —— 完整教程
- [ ] **ARCHITECTURE.md** —— 架构详解
- [ ] **PATTERNS.md** —— 模式参考
- [ ] **BEST-PRACTICES.md** —— 最佳实践
- [ ] **TESTING.md** —— 测试指南
- [ ] **MCP.md** —— MCP 集成
- [ ] **MICROSERVICES.md** —— 微服务指南
- [ ] **OBSERVABILITY.md** —— 可观察性
- [ ] **PERFORMANCE.md** —— 性能优化
- [ ] **DEPLOYMENT.md** —— 部署指南
- [ ] **FAQ.md** —— 常见问题
- [ ] **TROUBLESHOOTING.md** —— 故障排查
- [ ] **COMPARISON.md** —— 框架对比
- [ ] **PHILOSOPHY.md** —— 设计哲学
- [ ] **ROADMAP.md** —— 路线图
- [ ] **PROMOTION.md** —— 推广策略
- [ ] **MARKETING-CONTENT.md** —— 营销内容
- [ ] **STAR-GROWTH-PLAYBOOK.md** —— Star 增长剧本
- [ ] **CASE-STUDIES.md** —— 案例研究
- [ ] **BRANDING.md** —— 品牌指南
- [ ] **SPONSOR.md** —— 赞助指南
- [ ] **SPONSOR-TIERS.md** —— 赞助等级
- [ ] **INDEX.md** —— 文档索引

#### .github/

- [ ] **CODEOWNERS**
- [ ] **FUNDING.yml**
- [ ] **workflows/ci.yml**
- [ ] **workflows/release.yml**
- [ ] **ISSUE_TEMPLATE/**(5 个模板)
- [ ] **PULL_REQUEST_TEMPLATE.md**

#### 视觉资源

- [ ] **logo.svg**(已设计)
- [ ] **social-preview.svg**(1280×640)
- [ ] **架构图**(Mermaid)
- [ ] **demo.gif**(30 秒上手)
- [ ] **screenshots/**
  - [ ] Aspire Dashboard
  - [ ] Grafana
  - [ ] Scalar API 文档
  - [ ] MCP Server
  - [ ] IDE 截图(测试覆盖、架构测试)

### 1.3 CI/CD 状态(T-3)

> **目标**:所有 CI 绿灯,自动发版流程就绪

- [ ] **GitHub Actions**
  - [ ] `ci.yml` —— build + test + format
  - [ ] `release.yml` —— 自动发 NuGet + Docker
  - [ ] `auto-label.yml` —— Issue 自动打标签
  - [ ] `welcome.yml` —— 新人欢迎
  - [ ] 所有 workflows 通过

- [ ] **Codecov / Coveralls**
  - [ ] 覆盖率 80%+
  - [ ] 集成 GitHub Badge

- [ ] **SonarCloud**(可选)
  - [ ] 代码质量检查
  - [ ] Bug / 漏洞扫描

- [ ] **Dependabot**
  - [ ] 启用 NuGet 依赖自动更新

- [ ] **自动发版测试**
  - [ ] 创建测试 tag
  - [ ] 触发 release workflow
  - [ ] 验证 NuGet 发布成功
  - [ ] 验证 Docker Hub 发布成功

- [ ] **Pre-release NuGet 源**
  - [ ] 至少发布 3 个 preview 版本(0.1.0-alpha.1 等)
  - [ ] CI 集成 preview 发版

### 1.4 NuGet 发布准备(T-3)

- [ ] **包清单**(7+ 个)
  - [ ] `DDDJNet.Domain`
  - [ ] `DDDJNet.Application`
  - [ ] `DDDJNet.Infrastructure`
  - [ ] `DDDJNet.Shared`
  - [ ] `DDDJNet.Api`(模板)
  - [ ] `DDDJNet.ServiceDefaults`
  - [ ] `DDDJNet.McpServer`
  - [ ] `DDDJNet.Templates`(`dotnet new` 模板)

- [ ] **每个包都有**
  - [ ] 完整 XML 注释
  - [ ] Package Icon
  - [ ] README URL
  - [ ] License URL
  - [ ] Project URL
  - [ ] Repository URL
  - [ ] Tags(10+ 个)
  - [ ] Authors
  - [ ] Company
  - [ ] Copyright

- [ ] **SourceLink 启用**
- [ ] **.snupkg 符号包**
- [ ] **NuGet API Key 配置**

### 1.5 Docker 发布准备(T-3)

- [ ] **Dockerfile**
  - [ ] `docker/api.Dockerfile`
  - [ ] `docker/ordering.Dockerfile`
  - [ ] 多阶段构建
  - [ ] 镜像 < 200MB
  - [ ] 扫描漏洞
- [ ] **docker-compose.yml**
  - [ ] 一键启动完整 stack
  - [ ] 包含 PostgreSQL / Redis / RabbitMQ
  - [ ] 健康检查
- [ ] **Docker Hub 自动化**
  - [ ] Tag → 自动构建
  - [ ] README 自动同步

### 1.6 GitHub 仓库设置(T-1)

- [ ] **仓库 About**
  - [ ] 描述:"A production-grade DDD + Microservices framework for .NET 10"
  - [ ] Website:`https://docs.dddjnet.com`
  - [ ] Topics(15+ 个)

- [ ] **Social Preview 图**(1280×640)

- [ ] **Discussions 启用**
  - [ ] 分类:Ideas / Q&A / Show and tell / Polls / Resources

- [ ] **Sponsorship 按钮**
  - [ ] FUNDING.yml 已配置

- [ ] **Branch Protection**
  - [ ] main 分支保护
  - [ ] 必须 CI 通过
  - [ ] 必须 Review

- [ ] **Security**
  - [ ] Private vulnerability reporting 启用
  - [ ] Dependabot alerts 启用
  - [ ] Secret scanning 启用

- [ ] **Wiki / Pages 关闭**(用 docs.dddjnet.com)

### 1.7 准备发布物(T-1)

- [ ] **发布说明**(Markdown,500 字)
  - [ ] 重点新功能
  - [ ] 性能数字
  - [ ] 已知问题
  - [ ] 致谢

- [ ] **博客文章**(3 篇)
  - [ ] 英文(Dev.to + Medium)
  - [ ] 中文(掘金 + 博客园)
  - [ ] 30 秒上手

- [ ] **Show HN 帖**(见 MARKETING-CONTENT)

- [ ] **微博 / Twitter 套文**(10 条)
  - [ ] 预告
  - [ ] 发布
  - [ ] 后续更新

- [ ] **视频素材**
  - [ ] 30 秒 demo GIF
  - [ ] 5 分钟完整 demo
  - [ ] 演讲备份视频

- [ ] **图片素材**
  - [ ] Logo
  - [ ] Social Preview
  - [ ] 架构图
  - [ ] 性能图

- [ ] **FAQ 整理**(20+ 问题)
  - [ ] "和 ABP 比怎么样?"
  - [ ] "生产可用吗?"
  - [ ] "License?"
  - [ ] "如何贡献?"
  - [ ] "如何联系?"
  - [ ] ... 等

---

## 二、发布中(T+0)

> **目标**:全渠道同步发布,信息一致

### 2.1 发布序列(24 小时)

#### 上午 9:00(北京时间)—— v1.0.0 正式发布

- [ ] **GitHub Release 发布**
  - [ ] Tag `v1.0.0`
  - [ ] Title:`v1.0.0 — First Stable Release`
  - [ ] Description 完整
  - [ ] Assets:DLLs / Symbols
  - [ ] 自动触发 NuGet 发布

- [ ] **NuGet 验证**
  - [ ] 所有 7+ 包都出现在 nuget.org
  - [ ] 验证 `dotnet add package DDDJNet.Domain` 成功
  - [ ] 验证 README 渲染正常

- [ ] **Docker Hub 验证**
  - [ ] 镜像 push 成功
  - [ ] 验证 `docker pull` 成功
  - [ ] 验证 `docker run` 成功

#### 上午 10:00 —— 国内社区爆发

- [ ] **掘金头条**
  - [ ] 发"DDDJNet 1.0 正式发布"文章
  - [ ] 申请首页推荐

- [ ] **博客园**
  - [ ] 同步发布

- [ ] **知乎**
  - [ ] 发专栏文章
  - [ ] 回答 3 个相关问题

- [ ] **CSDN**
  - [ ] 同步发布

- [ ] **B 站**
  - [ ] 发布 30 分钟上手视频
  - [ ] 动态同步

- [ ] **公众号**
  - [ ] 发布头条
  - [ ] 准备"加群送 PDF"活动

- [ ] **飞书群**
  - [ ] 群内官宣
  - [ ] 邀请第一批用户

#### 上午 10:30 —— 国际社区爆发

- [ ] **Hacker News Show HN**
  - [ ] 时间:美西时间 18:30(对应北京次日 9:30)或协调
  - [ ] 或选择美西时间 8-10 AM(北京时间 23-01:00)

- [ ] **Twitter/X 套文**(10 条)

- [ ] **Reddit r/dotnet, r/csharp**

- [ ] **Dev.to / Medium**

- [ ] **LinkedIn 长文**

- [ ] **YouTube 视频发布**

#### 下午 14:00 —— 兜底 + 互动

- [ ] **所有平台检查评论,逐条回复**
- [ ] **GitHub Issues 第一时间响应**
- [ ] **在 B 站/YouTube 直播间答疑**

---

## 三、发布后(T+1 ~ T+7)

> **目标**:维护发布势头,积累早期用户

### 3.1 24 小时监控

- [ ] **监控指标**
  - [ ] Star 增长速度(目标:24h +200)
  - [ ] NuGet 下载量(目标:24h +500)
  - [ ] GitHub 流量(目标:24h 5K 访问)
  - [ ] Reddit 帖子热度
  - [ ] HN 排名
  - [ ] Twitter 互动数

- [ ] **响应清单**
  - [ ] GitHub Issues:24h 内首次响应
  - [ ] Reddit 评论:12h 内首次响应
  - [ ] HN 评论:6h 内首次响应
  - [ ] Twitter mention:4h 内首次响应
  - [ ] 邮件:24h 内首次响应

- [ ] **应急**
  - [ ] 如果有严重 bug —— 立即发 v1.0.1
  - [ ] 如果有安全漏洞 —— 紧急公告
  - [ ] 如果有"刷 Star"嫌疑 —— 立即调查
  - [ ] 如果有负面攻击 —— 公开、专业、冷静回应

### 3.2 48 小时:第一批反馈

- [ ] **收集反馈**(所有渠道)
  - [ ] GitHub Issues 标签分类
  - [ ] Reddit / HN 评论分类
  - [ ] 邮件分类
  - [ ] 飞书群讨论整理

- [ ] **常见问题清单**(发布 1 周内)
  - [ ] 整理出 Top 10 问题
  - [ ] 写 FAQ 更新
  - [ ] 录 5 个 1 分钟答疑视频

- [ ] **Quick Wins**(易修复项)
  - [ ] 修复前 5 个最简单的 Issue
  - [ ] 关闭并感谢贡献者
  - [ ] 准备发 v1.0.1

### 3.3 72 小时:势头维持

- [ ] **发布"v1.0 上线 72 小时报告"**
  - [ ] 数据:Star / NuGet / Issues
  - [ ] Top 5 反馈
  - [ ] 下一步计划
  - [ ] 致谢贡献者

- [ ] **追加内容**
  - [ ] 第二篇博客:"DDDJNet 实战案例:XXX"
  - [ ] 第二条视频:"深度解读 DDDJNet 架构"
  - [ ] 飞书群答疑直播

- [ ] **第一个 Office Hours 预告**
  - [ ] 公告下周六晚 8 点直播
  - [ ] 邀请社区提问题

### 3.4 第 7 天:一周复盘

- [ ] **数据复盘**
  - [ ] Star 总数 + 周增长
  - [ ] NuGet 周下载
  - [ ] 视频播放 / 文章阅读
  - [ ] 飞书群人数
  - [ ] Issue / PR 处理速率

- [ ] **用户故事**
  - [ ] 收集 3 个"早期用户"故事
  - [ ] 邀请成为案例研究

- [ ] **下一步计划**
  - [ ] 公告 v1.0.1 / v1.1.0 计划
  - [ ] 公告下一场直播 / 内容

---

## 四、复盘(T+14)

> **目标**:把"经验"沉淀成"制度"

### 4.1 数据指标(完整两周)

| 指标 | 目标 | 实际 | 达成率 |
|------|------|------|--------|
| GitHub Stars | 500 | ? | ?% |
| NuGet 下载 | 3,000 | ? | ?% |
| README 访问 | 10,000 | ? | ?% |
| 视频播放 | 5,000 | ? | ?% |
| 飞书群人数 | 200 | ? | ?% |
| 贡献者 | 5 | ? | ?% |
| Issues | < 50 | ? | ? |
| 关闭率 | > 80% | ? | ?% |

### 4.2 反馈分析

- [ ] **Top 10 反馈**(分类)
  - [ ] Bug 报告
  - [ ] 功能请求
  - [ ] 文档建议
  - [ ] 部署问题
  - [ ] 性能问题
  - [ ] API 设计反馈
  - [ ] 竞品对比
  - [ ] 兼容性
  - [ ] License / 法律
  - [ ] 其他

- [ ] **NPS 调研**(可选)
  - [ ] "你会推荐 DDDJNet 给同事吗?(0-10)"
  - [ ] 目标 NPS > 30

### 4.3 经验沉淀

- [ ] **复盘文档**
  - [ ] 写"DDDJNet 1.0 发布复盘"
  - [ ] 公开在 GitHub Discussions
  - [ ] 包含:做对的、做错的、改进项

- [ ] **流程优化**
  - [ ] CI/CD 流程优化
  - [ ] Issue 模板优化
  - [ ] PR 流程优化
  - [ ] 沟通 SLA 优化

- [ ] **Roadmap 调整**
  - [ ] 基于反馈调整 v1.1 优先级
  - [ ] 公告调整后 Roadmap

### 4.4 团队庆祝

- [ ] **致谢发布功臣**
  - [ ] GitHub 致谢
  - [ ] 飞书群感谢
  - [ ] 寄送小礼物(贴纸 / 钥匙扣)

- [ ] **下一步目标公告**
  - [ ] "我们 3 个月后到 1K Star"
  - [ ] 邀请社区一起冲刺

---

## 五、紧急预案

### 5.1 严重 Bug 应急预案

**触发条件**:
- 数据丢失 / 损坏
- 安全漏洞
- 完全不能跑

**响应流程**:

```
T+0  : 收到报告
T+1h : Maintainer 评估
T+4h : 决定 hotfix 还是撤回
T+8h : 修复完成 + 发 v1.0.1
T+12h: 公告修复 + 致谢报告者
```

**沟通模板**:

```markdown
## v1.0.1 Hotfix Released

We identified and fixed a critical issue in v1.0.0:

**Issue**: [Description]
**Impact**: [Who is affected]
**Fix**: [What was changed]
**Workaround**: [Temporary solution]
**Credit**: Thanks to @[reporter] for the responsible disclosure

We apologize for the inconvenience. Please update to v1.0.1.

If you have any questions, please open a GitHub issue.
```

### 5.2 HN / Reddit 负面舆论预案

**触发条件**:
- HN 评论被踩
- Reddit 帖子被 downvote
- Twitter 攻击

**响应流程**:

```
原则:不删除,不争吵,不解释(过度)
策略:冷静、专业、谦虚
```

**回应模板**:

> "Thanks for the feedback. We hear you. Here are our thoughts: [transparent, honest response]. We're learning as we go. PRs welcome."

### 5.3 DDoS / 流量过载预案

**触发条件**:
- GitHub 仓库响应慢
- 文档站宕机
- NuGet 下载慢

**响应流程**:

- [ ] 检查 GitHub Status
- [ ] 启用 Cloudflare(如果有)
- [ ] 切到备用文档站(GitHub Pages)
- [ ] 公告"已知问题,正在修复"
- [ ] 联系 GitHub Support(紧急情况)

### 5.4 License 争议预案

**触发条件**:
- 有人质疑 License
- 依赖 License 冲突
- 商标争议

**响应流程**:

- [ ] 立即咨询律师
- [ ] 公告"已知问题,正在调查"
- [ ] 准备 License 变更方案
- [ ] 公告最终决定

---

## 六、附录:检查项速查

### 发布前 7 天必做

- [ ] 全部代码完成
- [ ] 全部测试通过(覆盖率 80%+)
- [ ] 全部文档完成
- [ ] 全部 CI 绿灯
- [ ] v0.9.0 试发,收集反馈
- [ ] 准备 5 篇博客 / 1 个视频

### 发布当天必做

- [ ] GitHub Release 发出
- [ ] NuGet 验证通过
- [ ] 5+ 平台同步发布
- [ ] 24h 内响应每一条评论
- [ ] 监控数据指标

### 发布后 7 天必做

- [ ] 收集反馈,分类
- [ ] 修复 quick wins
- [ ] 发布 v1.0.1
- [ ] 写 72h 报告
- [ ] 准备 14 天复盘

---

<div align="center">

**一份清单,一份心安。**

**让发布从"赌博"变成"仪式"。**

[⬅️ 返回推广策略](./PROMOTION.md) · [🚀 Star 增长剧本](./STAR-GROWTH-PLAYBOOK.md)

</div>
