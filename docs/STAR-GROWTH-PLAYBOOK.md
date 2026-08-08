# 📈 DDDJNet Star 增长与社区破圈手册(2026 版)

> **90 天从 0 到 5,000+ stars** — 内容 + 渠道 + 社区三引擎驱动。

---

## 📑 目录

- [对标项目研究](#对标项目研究)
- [5 个标杆的"做对了什么"](#5-个标杆的做对了什么)
- [增长飞轮](#增长飞轮)
- [战略定位](#战略定位)
- [README 顶部必放的内容](#readme-顶部必放的内容)
- [社交媒体发布计划](#社交媒体发布计划)
- [中国 vs 海外社区差异化策略](#中国-vs-海外社区差异化策略)
- [教程系列规划](#教程系列规划)
- [KOL 合作清单](#kol-合作清单)
- [GitHub Topics 策略](#github-topics-策略)
- [Hacktoberfest 参与策略](#hacktoberfest-参与策略)
- [媒体报道清单](#媒体报道清单)
- [月度增长 KPI](#月度增长-kpi)
- [一周"快速获胜"行动清单](#一周快速获胜行动清单)
- [风险与反模式](#风险与反模式)

---

## 对标项目研究

### 标杆项目横向对比(2023-2026 快速增长期)

| 项目 | Stars 现状 | 增长动作 | 可复制要素 |
|---|---|---|---|
| **dotnet/eShop** | 9.6k+ | 微软官方背书 + .NET Conf 主题演讲 | 与大版本(.NET 10)绑定发布 |
| **microsoft/aspire** | 18k+ | 24h 全球直播 + VS 集成 + Dashboard 截图病毒传播 | "用一次就懂"的可视化 dashboard |
| **abpframework/abp** | 13k+ / 47k commits | Discord 社区 + 商业版反哺开源 + 多语言文档 | 商业+社区双轮驱动 |
| **ardalis/CleanArchitecture** | 16.3k | Pluralsight 课程 + Weekly Dev Tips 播客 + Hacktoberfest 标签 | 个人 IP 持续输出 |
| **masastack/MASA.Framework** | 1.4k+ | 中文文档 + Dapr 生态绑定 + B 站视频 | 中文社区+视频化教程 |
| **mehdihadeli/food-delivery-microservices** | 3.8k+ | 借 .NET Aspire 东风 + 完整实战案例 + Medium 系列 | 借势官方新版本,做"第一个端到端 demo" |
| **jasontaylordev/CleanArchitecture** | 16.4k | NDC 演讲 → GitHub 模板化 | `dotnet new` 模板化是最强获客手段 |
| **ToolJet** | 36.4k | 3 天 10 → 2k,视频 demo + 一次版本跃迁 | 30-60 秒视频,胜过 10 段文字 |

> **关键结论**:5,000+ star 项目无一例外做对了 3 件事——(1)README 15 秒内讲清价值;(2)借势官方大版本或行业事件;(3)拥有"可在 5 分钟跑起来的 Quick Start"。

---

## 5 个标杆的"做对了什么"

### 🔹 eShop(微软官方 .NET 9 Aspire 参考应用)

- **时机的胜利**:绑定 .NET 9 / Aspire 9.4.0 发布节奏
- **模板化**:直接作为 GitHub 模板仓库,`Use this template` 一键复用
- **文档外延**:每个架构决策在 Microsoft Learn 都有独立页面
- **可借鉴点**:DDDJNet 应主动向 Microsoft Learn / Aspire 文档站投稿"集成案例"

### 🔹 microsoft/aspire

- **仪式感发布**:5/2024 GA + 11/2025 .NET 10 联弹,每次都配合 24h 直播
- **Dashboard 即营销**:可视化服务拓扑图本身就是可截图传播的素材
- **生态绑定**:Keycloak、Elasticsearch、Kafka、Milvus 集成组件,借社区 PR 反哺
- **可借鉴点**:DDDJNet 的 Aspire AppHost 集成能力,要做成"开箱即用、可截图"的形态

### 🔹 abpframework/abp(47k commits 长期主义)

- **Discord 为主战场的社区**:实时答疑、Showcase 频道
- **商业反哺开源**:ABP Studio / ABP Suite 商业版付费,反哺社区版本更新
- **完整中文文档**:多语言 site 文档是 SEO 长尾
- **可借鉴点**:DDDJNet 可考虑"社区版 + 企业支持"双轨

### 🔹 ardalis/CleanArchitecture(16.3k stars, hacktoberfest 标签运营)

- **个人 IP 飞轮**:Steve Smith 出 Pluralsight 课、Weekly Dev Tips 播客
- **Hacktoberfest 标签长期挂着**:每年 10 月都进 Trending
- **`dotnet new` 模板化**:成为 .NET Clean Arch 事实标准
- **可借鉴点**:DDDJNet 应立即注册为 `dotnet new` 模板,长期挂 `hacktoberfest` topic

### 🔹 mehdihadeli/food-delivery-microservices(3.8k+,实战王者)

- **领域级完整案例**:Food Delivery 是人人能秒懂的领域
- **技术栈前沿**:Wolverine + Aspire + Vertical Slice Architecture
- **配套英文博客系列**:每篇 PR 都配一篇 Medium 解释
- **可借鉴点**:DDDJNet 必须有 1-2 个**真实业务场景的端到端案例**

---

## 增长飞轮

```
高 star 仓库
   ↓ (提高搜索权重 + Trending 入选概率)
更多曝光
   ↓ (降低陌生人 15 秒决策成本)
更多 star
   ↓ (触发 "social proof" 心理)
更多 issue 提交 → 更多 contributor → PR 反哺代码质量
   ↓
更稳定的 release 节奏 → 内容产出素材源源不断
   ↓
内容回到社交媒体 → 回到第一步(正循环)
```

---

## 战略定位

**一句话定位**:
> "DDDJNet:基于 .NET 10 LTS 的 DDD 优先微服务框架,10 分钟从 0 到生产级微服务,原生集成 .NET Aspire 与 AI 编排。"

**差异化锚点**(对比 abp / masastack / Aspire):
- **比 abp**:更轻、零商业绑定、纯社区
- **比 MASA**:首发 .NET 10 LTS + AI-First 编排
- **比纯 Aspire**:自带 DDD 战术模式(AggregateRoot、Domain Event、ValueObject、Repository 基类)

---

## README 顶部必放的内容(15 秒法则)

README 顶部 3 屏以内必须回答:**是什么 / 解决什么痛点 / 怎么 5 分钟跑起来**。

**Badge 墙(8 个,视觉上"装"出专业感)**:
```markdown
[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Aspire](https://img.shields.io/badge/Aspire-13-512BD4)](https://aspire.dev/)
[![Build](https://github.com/ORG/DDDJNet/actions/workflows/build.yml/badge.svg)]()
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)]()
[![NuGet](https://img.shields.io/nuget/v/DDDJNet.svg)]()
[![Discord](https://img.shields.io/discord/XXXX)]()
[![HACKTOBERFEST](https://img.shields.io/badge/Hacktoberfest-2026-FF6B35)](https://hacktoberfest.com/)
[![Stars](https://img.shields.io/github/stars/ORG/DDDJNet?style=flat)]()
```

**30-60s 视频 demo**(必须):
- 30 秒内讲清"它解决什么、怎么跑、看到什么"
- 配中英文字幕,双发 B 站 + YouTube
- README 顶部嵌入海报图,点击跳转视频

**Star History 嵌入**(早期 100+ 后形成视觉飞轮):
```markdown
[![Star History](https://api.star-history.com/svg?repos=ORG/DDDJNet&type=Date)]()
```

---

## 社交媒体发布计划(12 周节奏)

### 🇨🇳 中文社区(每周 3-4 篇)

| 周次 | CSDN | 掘金 | 思否 | 博客园 | 视频号/B站 |
|---|---|---|---|---|---|
| W1(预热) | "我们为什么要在 2026 重写一个 DDD 框架" | 沸点话题 #.NET 10 | 专栏开篇 | "10 年 DDD 实践者的复盘" | — |
| W2(架构) | "DDDJNet 整体架构与 Aspire 编排" | 深度长文 | 转载 | — | B 站 10 分钟视频 |
| W3(代码) | "10 分钟跑通第一个微服务" | 互动教程 | 踩坑实录 | 完整 demo 脚本 | 视频号 1 分钟切片 |
| W4(Hacktoberfest) | "DDDJNet 参与 Hacktoberfest 任务清单" | 互动话题 | "新人如何提第一个 PR" | — | B 站直播答疑 |
| W5-W11 | 每周 1 案例 | 每周 1 技术深挖 | 每周 1 问答 | 每周 1 观点 | 每周 1 短视频 |
| W12(总结) | "DDDJNet 90 天:从 0 到 5,000 stars 我们做对了什么" | 全文复盘 | 复盘 | 复盘 | 总结视频 |

**关键话术模板**:
- 标题党公式:`"踩了 X 个坑,我用 .NET 10 重写了 DDD 框架"` / `"从 0 到生产:DDDJNet 实战"`
- 必带 hashtag:`#.NET10` `#.NET 10` `#Aspire` `#DDD` `#微服务架构` `#领域驱动设计` `#开源`

### 🌎 英文社区(每周 2-3 篇)

| 平台 | 频次 | 内容类型 | 关键技巧 |
|---|---|---|---|
| **dev.to** | 1 篇/周 | Tutorial / Deep Dive | 标签:`dotnet` `csharp` `domaindrivendesign` `microservices` `aspire` |
| **Medium** | 1 篇/双周 | Architecture 故事 | 个人 blog mirror,SEO 友好 |
| **Hashnode** | 1 篇/周 | Quick Tips | Hashnode API 自动同步 dev.to |
| **Reddit r/dotnet** | 1-2 条/月 | 问答 + 项目发布 | **必须先答 10 个问题再建贴** |
| **HackerNews** | 1 次/季(关键节点) | Show HN 帖 | 周二-周四 8-10am ET,首条评论自己发 |
| **Twitter/X** | 3-5 条/天 | 短内容 + 代码截图 | 配 .gif / screen-recording |
| **LinkedIn** | 2-3 条/周 | 长文 | @damienbod @ardalis @dotnet 互动 |
| **YouTube** | 1 视频/双周 | 教程 | 标题含 ".NET 10" "Aspire" "DDD" |

**Show HN 模板**(英文圈杀手锏):
```
Show HN: DDDJNet – DDD-first .NET 10 Microservices Framework
链接:https://github.com/ORG/DDDJNet

Hi HN, 我是 [名字]。[痛点:在 .NET 生态,启动一个 DDD 微服务项目需要 200+ 行
配置、5 个 NuGet 包和 3 天时间 — 我们用 [方案:DDDJNet] 把它压缩到 10 分钟和
1 行 dotnet new 命令]。

技术栈:.NET 10 LTS + .NET Aspire + Wolverine + EF Core 10 + DDD 战术模式
内置 AggregateRoot、Domain Event、Outbox、Saga、CQRS。

我们在 [Demo URL] 部署了可交互 demo,代码完全开源(MIT)。欢迎试用并反馈。
- 文档:https://ddd-jnet.dev
- 视频 demo:[YouTube 链接]
```

---

## 中国 vs 海外社区差异化策略

| 维度 | 🇨🇳 中国社区 | 🌎 海外社区 |
|---|---|---|
| **主战场** | 掘金 + CSDN + 思否 + 博客园 + B 站 | dev.to + HN + Reddit r/dotnet + X |
| **语言** | 中文(术语保留英文) | 英文(简洁直接,反 buzzword) |
| **首发平台** | 掘金沸点 + 公众号 + 朋友圈 | Show HN → Reddit → X 同步 |
| **KOL 打法** | 找 3-5 个 .NET 圈大 V | 联系 ardalis / damienbod / Steve Gordon |
| **内容偏好** | 完整教程(代码+截图+视频) | 架构决策 ADR、对比 benchmark、技术深度 |
| **直播** | B 站 / 视频号晚 8-10 点 | Twitch / YouTube Live(美东时间) |
| **社群** | 微信群 + 知识星球 | Discord + Reddit |
| **企业渠道** | 腾讯云 / 阿里云 / 华为云博客 | Microsoft Learn、AWS Builder Center |
| **付费转化** | 训练营 / 咨询 | GitHub Sponsors / Open Collective |

**关键差异化要点**:
- 中国用户**极度看重"我能不能照着你的代码跑通"** → 必须配视频
- 海外用户**极度看重"你为什么这么做"** → 必须配 ADR / 架构决策记录
- 中国社区**适合做"完整教程系列"**,海外社区**适合做"技术决策故事"**

---

## 教程系列规划(从 0 到 1)

### 🎬 中文系列(B 站 / 掘金 / 博客园同步)

**系列 1:《DDDJNet 入门 10 讲》**(目标 30 天,各 15 分钟)
1. 5 分钟跑通第一个 DDDJNet 项目
2. AggregateRoot 与领域事件实战
3. 用 Wolverine 写 CQRS
4. Aspire 编排 5 个微服务
5. EF Core 10 + PostgreSQL 集成
6. Outbox 模式保证最终一致性
7. 分布式追踪 OpenTelemetry
8. .NET 10 Native AOT 编译
9. AI 编排:用 Microsoft.Extensions.AI 做智能客服
10. 上 Kubernetes:Helm Chart 与生产部署

**系列 2:《DDD 实战 30 讲》**(每周 1 讲,持续半年)
- 借鉴 Vaughn Vernon《Implementing DDD》结构,每个模式配 DDDJNet 代码

### 🌎 英文系列(YouTube / dev.to / Hashnode)

**"Why I built DDDJNet" 3 篇长文**
- "Why .NET 10 + Aspire changes the microservices game"
- "DDD without the boilerplate: A pragmatic guide"
- "How we benchmarked DDDJNet vs abp / masastack"

**YouTube 视频清单**
1. "DDDJNet in 5 minutes"
2. "Aspire + DDDJNet: full microservices in 10 minutes"
3. "Vertical Slice vs Clean Architecture in .NET"
4. "AI-Powered DDD: using Microsoft.Extensions.AI with Domain Events"
5. "Production-Ready .NET 10 microservices: Security, Observability, Scaling"

---

## KOL 合作清单

### 中文圈(目标 5 个)
- **EdisonZhou**(周旭龙)— 微软 MVP,博客园大 V
- **ZouRui / 架构师修行之路** — 公众号 5w+ 粉丝
- **incrediblink / 张飞不会飞** — 掘金 .NET 头部作者
- **.NET骚操作 / 痴者工良** — 知乎/B站大 V
- **老张的哲学** — DDD 专题博主

### 英文圈(目标 5 个)
- **Steve Smith(@ardalis)** — Clean Architecture 教父
- **Damien Bod(@damienbod)** — .NET 安全/Auth 专家
- **Nick Chapsas(@nickchapsas)** — 短视频爆款王
- **Milan Jovanović(@milanjovanovic)** — 实战派博主
- **Maarten Balliauw(@maartenballiauw)** — JetBrains Advocate

**首次联系话术**:
```
Hi [Name],

I'm [名字], author of DDDJNet (https://github.com/...). We built a DDD-first
.NET 10 microservices framework that I'd love your feedback on.

I noticed you've been writing about [他/她最近文章]. We're solving a similar
problem with [我们的差异化]. Would you be open to:
- A 20-min demo call this week?
- A trial review on your blog/YouTube (we'll provide draft + co-credit)?

Thanks!
```

---

## GitHub Topics 策略

**仓库 Topics(必填 10-15 个,影响 GitHub Trending 算法)**:
```
dotnet, dotnet-10, csharp, aspnetcore, aspire, ddd,
domain-driven-design, microservices, clean-architecture,
cqrs, event-sourcing, vertical-slice-architecture, ai,
machine-learning, hacktoberfest, chinese, english
```

**额外策略**:
- **language:zh / language:en** 双语 README
- **社交预览图(Social Preview)**:1280×640,3D 渲染架构图
- **awesome-dotnet 系列 PR 投递**:
  - https://github.com/quozd/awesome-dotnet
  - https://github.com/ironcev/awesome-dotnet
  - https://github.com/mehdihadeli/awesome-dotnet-microservices

**Twitter/X 话题标签矩阵**:
- 核心:`#dotnet` `#dotnet10` `#aspire` `#csharp` `#ddd` `#microservices`
- 趋势:`#buildinpublic` `#opensource` `#100DaysOfCode`
- 中文:`#开源` `#.NET10`
- 借势:`#hacktoberfest` `#github` `#starhistory`

---

## Hacktoberfest 参与策略

### 前置准备(每年 9 月启动)

1. **注册项目**:在 https://hacktoberfest.com 申请加入
2. **建立 Issue 模板**:
```markdown
---
name: Good First Issue
about: A beginner-friendly issue for Hacktoberfest contributors
---

## 📝 任务描述
[清晰描述]

## 🎯 验收标准
- [ ] 满足条件 1
- [ ] 满足条件 2
- [ ] 测试通过

## ⏱️ 预计工作量
2-4 小时(适合新人)
```
3. **准备 30+ 个 Good First Issues**(分类):
   - 文档改进:15 个
   - 单元测试补全:5 个
   - Bug 修复:5 个
   - 小功能:5 个
4. **建立 PR 模板**
5. **Discord 实时答疑**:10 月每周三/周六晚 8-10 点固定"Office Hours"
6. **致谢仪式**:每周日发布"本周贡献者榜"

**参考案例**:Requestly 首次参与 Hacktoberfest 2025 即获 [15 个新贡献者、28 个贡献](https://requestly.com/blog/thats-a-wrap-on-hacktoberfest-2025-our-success-story/)。

---

## 媒体报道清单(目标:90 天 5 篇报道)

### 英文媒体
| 媒体 | 切入点 | 投递方式 |
|---|---|---|
| **InfoQ .NET** | ".NET 10 + DDD 实战" | editor@infoq.com |
| **The New Stack** | "How DDDJNet brings DDD to .NET 10 era" | editor@thenewstack.io |
| **DZone** | Tutorial 文章 | 投稿系统 |
| **Hackernoon** | 个人故事类长文 | 投稿系统 |
| **opensource.com** | 开源生态 | 自助投稿 |

### 中文媒体
| 媒体 | 切入点 | 投递方式 |
|---|---|---|
| **InfoQ 中国** | 同英文版 | editor@infoqchina.com |
| **掘金官方** | "本周最热项目" | 后台申请 |
| **CSDN 头版** | "开源新秀"专栏 | 申请上推荐位 |
| **OSCHINA** | 推荐位 | https://www.oschina.net/news/submit |
| **博客园精华** | 申请"推荐博客" | 园友申请 |
| **微信公众号** | 「dotNET跨平台」「大淘宝技术」投稿 | 通过 PR |

**关键 hooks**:
- "为什么又一个 DDD 框架?(与 abp / masastack 的差异化)"
- "我们如何 90 天从 0 到 5k stars"
- ".NET 10 + Aspire + DDD 三方融合的化学反应"
- "中国开发者主导的开源项目如何在海外破圈"

---

## 月度增长 KPI(90 天路线图)

| 月份 | Stars 目标 | Twitter | Discord | 月活 Contributor | 周均 Issue | 月 PR | 月博客阅读 |
|---|---|---|---|---|---|---|---|
| **M1** | 0 → 500 | +1,000 | +200 | 5 | 15 | 8 | 3,000 |
| **M2** | 500 → 1,500 | +3,000 | +500 | 12 | 30 | 20 | 15,000 |
| **M3** | 1,500 → 5,000 | +8,000 | +1,500 | 30 | 60 | 50 | 60,000 |

**周度追踪指标**(每周五复盘):
1. **README → Install 转化率**(GitHub Traffic + UTM)
2. **Quick Start 完成率**(自定义 telemetry)
3. **首次响应 Issue 时间**(中位数 < 24h)
4. **首次贡献者 → 二次贡献者比例**(目标 > 30%)
5. **视频完播率**(YouTube Analytics)
6. **博客平均阅读时长**(Google Analytics)
7. **Discord 活跃度**(日活/周活)
8. **GitHub Trending 入选次数**(目标每月 ≥ 1 次)

**北极星指标**:
> **Monthly Active Developers**(月活开发者数)——同时被 10+ 真实项目在生产环境使用,而非只看 star 数。

---

## 一周"快速获胜"行动清单

> 7 天内可完成、立刻见效的动作。

### 📅 Day 1(周一):README 重写日
- [ ] 09:00-12:00:重写 README 顶部三屏
- [ ] 14:00-16:00:录 30 秒 demo 视频(OBS + Loom),上传 YouTube
- [ ] 17:00-18:00:加 8 个 badges、social preview 图、star history 嵌入
- [ ] 20:00:把仓库 Description 改成"一句话定位"

### 📅 Day 2(周二):Show HN 预热
- [ ] 09:00:注册 HN 账号(用真名 + 真头像)
- [ ] 10:00-12:00:在 r/dotnet 答 3 个高质量问题(建 karma)
- [ ] 14:00:写 Show HN 帖草稿
- [ ] 16:00:准备"首条自己评论"内容
- [ ] 20:00:把 demo 视频上传 B 站 + YouTube 双发

### 📅 Day 3(周三):Show HN 发布日
- [ ] **08:00 ET(北京时间 21:00)**:发 Show HN
- [ ] 立刻:自己发首条评论
- [ ] **08:00-12:00 ET**:全时在线回复每条评论
- [ ] 同步:Twitter/X 发 1 条 thread 链接
- [ ] 同步:LinkedIn 发 1 条长文

### 📅 Day 4(周四):中文圈引爆
- [ ] 09:00:在掘金发布"我们为什么在 2026 重写 DDD 框架"长文
- [ ] 11:00:CSDN 同步
- [ ] 14:00:博客园同步
- [ ] 16:00:发 1 条微信朋友圈 + 3 个 .NET 微信群
- [ ] 20:00:Discord 创建 #announcements 频道 + #contributors 频道

### 📅 Day 5(周五):Awesome List 投递
- [ ] 09:00-12:00:在 5 个 awesome-dotnet 仓库提 PR
- [ ] 14:00:加 15 个 GitHub Topics
- [ ] 16:00:在 Product Hunt 提交(留 2 周后发布)
- [ ] 17:00:发邮件给 5 个 .NET 圈 KOL

### 📅 Day 6(周六):社区运营日
- [ ] 10:00:Discord 1 小时"Office Hours"直播
- [ ] 14:00:录 1 个 10 分钟"DDDJNet 入门"视频
- [ ] 16:00:在 Twitter/X 发起 #BuildInPublic 话题
- [ ] 20:00:B 站同步发布视频

### 📅 Day 7(周日):复盘 + 第二周规划
- [ ] 10:00:统计本周数据(Stars、issue、PR、流量)
- [ ] 12:00:发布"Week 1 复盘"博客
- [ ] 14:00:规划 Week 2 内容
- [ ] 16:00:把 Hacktoberfest 议题清单建好

---

## 风险与反模式(不能做的事)

| ❌ 反模式 | ✅ 正确做法 |
|---|---|
| 买 star / 用脚本刷 star | 内容自然增长,ToolJet 用 4 年做到 36.4k |
| 一次性把内容铺到 20 个平台 | 单日爆点 > 长尾散点 |
| README 一上来就讲架构 | 30 秒 demo 视频 + 3 行 Quick Start |
| 忽视 Issue 响应 | **首次响应 < 24h** |
| 等"功能完成"再发布 | 每周一个 release,小步快跑 |
| 硬塞 buzzword | 用 benchmark 替代"blazing fast" |
| 中文 README + 英文 README 二选一 | 双语切换,顶部加 `🌐 中文 / English` 链接 |
| 把 PR 审得很慢 | **首次贡献者 PR < 48h 首响应** |
| 忽视 Hacktoberfest 后遗症 | 10 月底清理 spam PR |

---

## 90 天里程碑

```
Day 1-7     Week 1:    重写 README + Show HN + 爆点发布 → 200-500 stars
Day 8-30    Week 2-4:  中文社区裂变 + 教程系列 + KOL 转发 → 1,500 stars
Day 31-60   Week 5-8:  内容飞轮启动 + 播客 + 媒体报道 → 3,000 stars
Day 61-90   Week 9-12: 实战案例 + Hacktoberfest 预热 + 商业化反哺 → 5,000+ stars
```

**核心心法**:
> "Star 不是目标,是价值被理解后的副产品。把 80% 精力放在'让用户 5 分钟跑通并感受到价值',剩下 20% 用来讲好故事。"

---

## 相关资源

### 必须研究的 README
- https://github.com/dotnet/eShop
- https://github.com/microsoft/dotnet/aspire
- https://github.com/abpframework/abp
- https://github.com/ardalis/CleanArchitecture
- https://github.com/masastack/MASA.Framework
- https://github.com/mehdihadeli/food-delivery-microservices

### 必装工具
- **Star History**: https://star-history.com
- **OSS Insight**: https://ossinsight.io
- **DevHunt**: https://devhunt.org
- **RepoClip**: https://repoclip.io

### 必读资料
- [daily.dev: Open Source Growth Strategy](https://business.daily.dev/resources/open-source-growth-strategy-enterprise-adoption/)
- [Repoclip: 7 Tactics That Actually Work](https://repoclip.io/blog/how-to-get-more-stars-on-github)
- [ToolJet: GitHub Stars Guide](https://blog.tooljet.com/github-stars-guide/)

---

**最后更新**:2026-08-08  
**版本**:v1.0 · DDDJNet 增长运营团队
