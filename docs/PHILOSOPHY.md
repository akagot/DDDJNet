<div align="center">

# 🏛️ DDDJNet 设计哲学

读完这 7 条原则，你就理解 DDDJNet 为何是这样、不是那样

</div>

---

## 一、领域优先：业务说了算，技术靠边站

> **领域层是框架的中心，不是基础设施。**

DDDJNet 把 DDD 战术模式作为一等公民：

- 聚合根是业务不变量（Invariant）的**唯一守护者**；
- 领域方法返回 `Result<T>` 表达**业务结论**，不是抛异常；
- 领域事件、集成事件、规约、智能枚举、强类型 Id……**全部定义在领域层**；
- 框架不知道某个业务是什么，但知道一个业务**应该怎么被表达**。

**反例**：业务规则写在 `OrderService` 里，领域对象只有 getter/setter（贫血模型）。
**正例**：业务规则写在 `Order.AddLine()` 里，外部只能通过 `Order` 暴露的领域方法操作。

---

## 二、显式优于隐式

> **没有任何"魔法"——所有行为都能在源码里读懂。**

- 不会突然出现代理类、动态生成的 Controller；
- 不会因为加了某个 NuGet 包就"自动"改变运行时行为；
- 不会用反射做关键路径（Outbox 反序列化除外，那是因为跨进程不可避免）；
- 不依赖 IoC 容器的"约定扫描"自动注册（用 `AddApplication()` 显式调用）。

**代价**：多写一点点注册代码。
**收益**：可读性、可调试性、IDE 跳转永远顺畅。

---

## 三、样板代码 < 业务代码

> **框架存在的意义是消灭样板代码，不是制造新模板。**

- `Result<T>` 取代满屏 `try-catch`；
- `IHasDomainEvents` + 拦截器取代到处手动 `PublishAsync(...)`；
- `StronglyTypedId` 取代 `Guid` 满天飞、变量名后缀 `_id`；
- `Specification<T>` 取代仓库方法爆炸（`GetByXxxAndYyy...`）；
- `Enumeration<TEnum>` 取代 `enum` + 满屏 `switch case`。

我们不是要消灭所有代码，而是要消灭"和业务无关"的代码。

---

## 四、Default 选最好，Escape Hatch 永远在

> **默认配置选社区最佳实践，但随时允许替换。**

| 关注点 | 默认 | 可替换为 |
|--------|------|----------|
| ORM | EF Core 10 | Dapper / Marten / RepoDb |
| 消息总线 | Outbox + LoggingPublisher | MassTransit / CAP / Wolverine / Rebus |
| 微服务编排 | .NET Aspire | Kubernetes / Docker Compose / Nomad |
| API 网关 | 暂未内置 | YARP / Envoy / Ocelot |
| 鉴权 | JWT | OAuth2 / OIDC / mTLS / 集成 Entra / Keycloak |
| 缓存 | 未内置 | Redis / FusionCache / EasyCaching |
| 分布式追踪 | OpenTelemetry OTLP | Jaeger / Zipkin / Tempo / Application Insights |

**怎么替换？** 实现 `IIntegrationEventPublisher` 就能换消息总线；实现 `ISpecificationEvaluator` 就能换 ORM 评估器。

---

## 五、可测试性是设计目标，不是事后补丁

> **领域层零依赖，纯内存跑测试是默认状态。**

- 领域层不引用 `Microsoft.EntityFrameworkCore`、`Microsoft.AspNetCore` 等任何基础设施；
- 所有时间通过 `IDateTimeProvider` 注入，测试时手动拨动时钟；
- 所有"外部世界"（DB、MQ、HTTP）都用接口隔离；
- 一个单元测试不应超过 10ms，不应需要任何 fixture。

**当前**：52 个单元测试在 305ms 内全部通过，验证了上述承诺。

---

## 六、可演进性 > 完美设计

> **架构是迭代出来的，不是评审出来的。**

- v0.1 → v0.2：从单一 Bounded Context 到三个；引入 Aspire；引入 Outbox；
- v0.3 → v0.4：规划引入 MassTransit/CAP 可插拔 + 完整 Saga + Chaos Engineering；
- v0.5+：.NET Aspire 14 / 15 升级路径、NativeAOT 适配、官方模板市场。

**当 YAGNI 撞上 SRP**：先按 YAGNI 写；等出现第二个用例时再抽象。
**当 SOLID 撞上 KISS**：先 KISS；等真的有"多个变化方向"再分离接口。

---

## 七、社区 > 代码量

> **一个 200 行写得优雅的代码 + 1000 个 star 用户的反馈，比 2 万行"功能齐全"的代码强。**

- 每个 Issue 24h 内首响应；
- 每个 PR 48h 内首响应；
- 文档先于功能 —— 没文档的功能等于不存在；
- 降低贡献门槛：好的第一个 PR 体验，决定下一个 PR 来不来。

---

## 一句话总结

> **DDDJNet = DDD 战术模式 × .NET 10 现代特性 × 社区最佳实践 × 显式胜过魔法。**

我们不做银弹，只做"让你下班更早"的工具。
