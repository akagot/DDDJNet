# 🆚 DDDJNet vs 主流 DDD/微服务框架

> 选型时,不选"最全的",选"最适合的"。

## 速览对比

| 维度 | **DDDJNet** | ABP | Furion | CleanArchitecture(Ardalis) | eShopOnAspire | MASA Framework | NetCorePal |
|------|------|-----|--------|----------------------------|---------------|----------------|------------|
| **定位** | 轻量 + AI 时代 | 全家桶商业 | 国内极简 | 教学模板 | 微软官方参考 | 国内全家桶 | 事件驱动 |
| **.NET 版本** | 10 LTS | 8/9 | 8 | 8/9 | 10 | 8/9 | 8/9 |
| **架构** | DDD + Microservice | DDD + Modular | MVC + Component | Clean Arch | Microservice | DDD + Dapr | Cloud Native |
| **DDD 战术模式** | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | ⭐⭐⭐ | ⭐⭐⭐ | ⭐⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐⭐⭐ |
| **聚合根 / 实体 / 值对象** | ✅ 内置 | ✅ 完整 | ⚠️ 简版 | ✅ 模板 | ✅ 演示 | ✅ | ✅ |
| **强类型 Id** | ⭐ UUIDv7 + 工厂 | ✅ | ⚠️ 需自实现 | ❌ | ❌ | ✅ | ✅ |
| **Result 模式** | ⭐ 内置 + RFC 7807 | ✅ | ❌ | ❌ | ❌ | ⚠️ | ✅ |
| **Maybe 模式** | ⭐ 内置 | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ |
| **智能枚举** | ⭐ Enumeration + 行为 | ✅ | ⚠️ | ❌ | ❌ | ✅ | ✅ |
| **Outbox** | ⭐ 事务性 + 度量 | ✅ 商业 | ⚠️ | ❌ 需 CAP | ✅ | ✅ CAP | ⭐ 核心 |
| **CQRS + MediatR** | ✅ | ✅ | ⚠️ | ✅ | ✅ | ✅ | ✅ |
| **微服务编排** | ⭐ Aspire 13 | Aspire 集成 | ❌ | ❌ | ⭐ 完整 | Dapr | ⭐ |
| **OpenTelemetry** | ⭐ 默认 | ✅ | ⚠️ | ❌ | ⭐ | ✅ | ✅ |
| **API 网关** | ⚠️ YARP 示例 | ✅ | ❌ | ❌ | ⭐ YARP | Dapr | ⚠️ |
| **多租户** | ⭐ 内置 | ⭐ 商业 | ⚠️ | ❌ | ❌ | ✅ | ✅ |
| **软删除 / 审计** | ⭐ 内置 | ✅ | ⚠️ | ❌ | ❌ | ✅ | ✅ |
| **架构门禁** | ⭐ NetArchTest | ⚠️ 商业 | ❌ | ❌ | ❌ | ⚠️ | ⚠️ |
| **MCP / AI 集成** | ⭐ 首家 | ❌ | ❌ | ❌ | ❌ | ⚠️ | ❌ |
| **官方文档站** | ⭐ Docusaurus | ⭐ | ⭐ | ⚠️ | ⭐ | ⭐ | ⚠️ |
| **英文 README** | ✅ | ✅ | ⚠️ | ✅ | ✅ | ⚠️ | ✅ |
| **学习曲线** | 中 | 高 | 低 | 中 | 高 | 中 | 中 |
| **商用许可** | MIT | 商业 / GPL | MIT | MIT | MIT | MIT | MIT |

> 图例:⭐ = 显著优势;✅ = 有;⚠️ = 部分/可选;❌ = 无/需自实现

## 怎么选?

| 场景 | 推荐 | 理由 |
|------|------|------|
| 想要"全家桶 + 商业支持" | ABP | 商业背书,模块化最成熟 |
| 国内"快速出活"项目 | Furion | 极简注册,中文文档多 |
| 学习 DDD 入门 | Ardalis CA / **DDDJNet** | 教学价值高 |
| 微软官方最佳实践 | eShopOnAspire | 100% 官方风格 |
| AI 时代 + 微服务 + DDD | **DDDJNet** | 唯一内置 MCP + Aspire + 全 OTel |
| 事件驱动 + 极致最终一致 | NetCorePal | Outbox 设计深入 |
| 中台 / 多端 / 多租户 | ABP / **DDDJNet** | 多租户是硬需求 |
| 想"用最少代码做最多事" | **DDDJNet** | 极简注册 + 实战模板 |

## DDDJNet 的差异化

1. **.NET 10 + Aspire 13 + NativeAOT 路线** —— 站在生态最前沿
2. **AI/MCP 集成** —— 让 AI 助手直接生成合规 DDD 代码(独家)
3. **架构门禁** —— NetArchTest 守住分层,不让"代码乱掉"
4. **极简 + 全栈** —— 一句 `AddApplication()` 搞定所有
5. **Result + Maybe + Guard** —— 函数式错误处理三件套
6. **OpenTelemetry 全链路** —— 默认就接入,生产可观测性零成本

## 谁**不**适合用 DDDJNet?

- ❌ 需要商业 SLA / 24x7 厂商支持 → 选 ABP
- ❌ 已经在用 SqlSugar / Dapper,不想换 ORM → 选 MASA / NetCorePal
- ❌ 维护一个老 MVC 5 / .NET Framework 项目 → 都不合适,先升级
- ❌ 纯单机小工具,不需要 DDD → 直接用 Minimal API 即可

## 谁**应该**用 DDDJNet?

- ✅ 新项目,想用 .NET 10 + DDD + 微服务一气呵成
- ✅ 团队希望"AI 写 DDD 代码,人审 DDD 代码"
- ✅ 中型以上项目(20+ 业务模块),需要架构门禁防止腐化
- ✅ 微服务架构,需要 Aspire / OpenTelemetry / Outbox 全套
- ✅ 喜欢"轻量但完整"的风格,不想被全家桶绑架

## 写在最后

> 没有"最好的框架",只有"最合适的框架"。
> 我们做 DDDJNet,是因为相信 **"DDD 不应该被复杂化"** —— 它本来就该是开发者的好朋友,而不是高门槛的学术品。
