# .NET 10 与云原生生态 2024–2026 最佳实践研究总结

> 研究时间：2026-08-08  
> 资料来源：Microsoft Learn、devblogs.microsoft.com、.NET Blog、aspire.dev、masstransit.io、pollydocs.org、opentelemetry.io、kubernetes.io/blog、InfoQ、JetBrains、各项目 GitHub 仓库等  
> 适用对象：负责 .NET 平台/框架/中间件演进的技术架构师、平台负责人、资深开发工程师

---

## 一、TL;DR 速览

1. **.NET 10 已于 2025-11-11 正式发布，定位为 LTS（支持到 2028-11）**，运行时性能与 NativeAOT 体验再次飞跃，C# 14 引入 Extension Members、`field` 关键字、隐式 Span 转换、null 条件赋值等"减负型"语法。
2. **Aspire 13.x 已脱离 ".NET Aspire" 品牌**，更名为 **Aspire**，定位为多语言（.NET / Python / JavaScript / Go / Bun / TypeScript）应用编排平台；Aspire 13.1+ 集成 MCP、stdio、AI Agent 友好；Aspire 13.4 起 TypeScript AppHost GA、Kubernetes/AKS 部署、cert-manager、Gateway API、AGC 支持。
3. **EF Core 10 同样为 LTS**（2025-11 → 2028-11），主推 **ComplexProperty + JSON 列、向量搜索、原生 `vector` / `json` 类型、ExecuteUpdate 支持 JSON 部分更新、命名查询过滤、LeftJoin/RightJoin、UUIDv7**。
4. **ASP.NET Core 10**：Minimal API 成为官方推荐默认风格，原生 OpenAPI 3.1 + Scalar 是新一代文档栈；`Microsoft.AspNetCore.OpenApi` 已基本取代 Swashbuckle（仍可用 10.x 版本）。
5. **生态成熟组合**：YARP 2.x（API Gateway）+ MassTransit 8.x（事件总线 + Saga + Outbox）+ Polly v8（`ResiliencePipeline`）+ OpenTelemetry .NET（Logs/Metrics/Traces 三支柱）+ Microsoft.Extensions.Http.Resilience（标准 HttpClient 弹性）。
6. **时间与锁**：`TimeProvider`、`System.Threading.Channels`（有界 + Wait 模式）、`System.Threading.Lock`（.NET 9 引入的专用锁类型）应作为新代码默认。
7. **容器化**：`aspnet:10.0-noble-chiseled`（生产首选 ~53MB）/ `aspnet:10.0-azurelinux3.0-distroless`（最高安全）/ Alpine（体积更小）/ NativeAOT（~12MB）。**.NET 10 起 Debian 镜像被弃用，Ubuntu 成为默认**；`dotnet publish /t:PublishContainer` 已原生支持 OCI/Docker 输出，多架构与无需 Dockerfile 推送。
8. **测试**：xUnit v3 + Microsoft Testing Platform（MTP）已成熟；TUnit 是基于 MTP 的现代备选；`Microsoft.Testing.Extensions.CodeCoverage` 替代 coverlet。
9. **文档/接口**：`Microsoft.AspNetCore.OpenApi`（生成）+ `Scalar.AspNetCore`（UI） 是 .NET 10 推荐的 API 文档栈；Swashbuckle 10.x 仍可共存；DocFX/Docusaurus 用于站点级文档。
10. **Kubernetes/Helm**：使用最新稳定 API；推荐 Argo CD / Flagger 做渐进式发布；Helm chart 严格遵循 SemVer + values 层级化 + `--atomic` + 外部 secret 注入。

---

## 二、.NET 10 核心新特性详解

### 2.1 运行时（JIT / GC / NativeAOT / AVX10.2）

* **JIT 增强**：结构参数可直接放进共享寄存器，避免"先入栈再加载"的中间内存访问；**循环反转（Loop Inversion）**从词法分析改为基于图形的识别，覆盖 `for/while`；**数组接口方法反虚拟化**，让 `foreach (var x in intArray)` 的迭代器调用不再虚拟化，可内联与栈分配，显著提升集合遍历性能。
* **GC 与写入屏障**：Arm64 写入屏障优化使 GC 暂停时间下降 **8–20%**。
* **AVX10.2**：支持新一代 Intel 矢量指令；**Arm64 SVE**（可扩展矢量扩展）原生支持。
* **NativeAOT 改进**：类型预初始化器、减小二进制体积、加快冷启动；与 `runtime-deps:10.0-noble-chiseled` 配合可压到 ~12MB 启动镜像。
* **GC 配置建议**：`DOTNET_gcServer=1`（容器单进程 + 多核）、`DOTNET_gcHeapHardLimit`（容器内存上限）、`DOTNET_gcConcurrent=1`、`DOTNET_GCDynamicAdaptationMode=1`（吞吐优先）。**Server GC + Concurrent + Dynamic Adaptation** 是云原生推荐配置。

### 2.2 库与 API

* **System.Text.Json**：`Strict` / `AllowDuplicateProperties`（默认拒绝重复属性）、`PipeReader` 直接流式解析、源生成器在 AOT 下更稳定。
* **后量子密码（PQC）**：ML-DSA、HashML-DSA、Composite ML-DSA、AES KeyWrap with Padding 全面支持。
* **网络**：`WebSocketStream`（更易用的 WebSocket 流抽象）、macOS 客户端 TLS 1.3、进程组支持（更细粒度信号隔离）。
* **System.IO.Compression**、**System.Collections**、**System.Numerics** 多个小优化。
* **文件式 .NET 应用**（file-based apps）：可通过 `dnx` 直接运行 `.cs` 文件，并支持 `Publish` + NativeAOT。

### 2.3 C# 14 语法糖

* **Extension Members（扩展成员块）**：除扩展方法外，还支持扩展属性、扩展运算符、静态扩展。`extension<T>(IEnumerable<T> source) { public bool IsEmpty => ...; }`。
* **`field` 关键字（Field-Backed Properties）**：在属性访问器中直接使用编译器合成的 backing field，`set => field = value ?? throw ...` 即可，无需手动声明 `_msg` 字段。
* **隐式 Span 转换**：`Span<T>` / `ReadOnlySpan<T>` / `T[]` 之间自然互转，避免分配。
* **`nameof` 支持未绑定泛型**：`nameof(List<>)` 合法。
* **简单 Lambda 参数修饰符**：`scoped` / `ref` / `in` / `out` 可不必显式类型。
* **partial events / partial constructors**：可拆分到多个 partial 文件，方便 source generator。
* **用户自定义复合赋值运算符**（`+=` 等），便于为 struct 提供原地更新。
* **Null-条件赋值**：`obj?.Prop = value`、`list?[i] = value`，少写一层判空。
* **针对 file-based apps 的新预处理指令**。

> **建议**：项目目标框架升级到 `net10.0`；新代码优先使用 `field` 关键字与 extension members；用 `nameof(List<>)` 替代硬编码字符串；批量改写时配合 ReSharper / Rider 2025.3 一键迁移。

### 2.4 SDK & 工具链

* **`dotnet test` 原生支持 MTP**（Microsoft Testing Platform）。
* **容器发布**：`dotnet publish /t:PublishContainer` 无需 Dockerfile；`ContainerImageFormat=OCI`、`ContainerRegistry=`、`ContainerRepository=`、`ContainerRuntimeIdentifiers=linux-x64;linux-arm64` 等属性齐全。
* **CLI**：`dnx`（运行 .NET 工具脚本）、`dotnet tool exec`（一次性执行）、`--cli-schema`（自描述 CLI）。
* **平台特定 RID**：`any` RuntimeIdentifier + 平台特定 fallback。

---

## 三、.NET Aspire 13 / 14 关键能力

### 3.1 定位变化

* Aspire 13 起**去 ".NET" 前缀** → "Aspire" 成为独立多语言应用平台。.NET 仍是头等公民，但 **Python、JavaScript、Go、Bun、TypeScript、Blazor WebAssembly** 全部一等公民。
* Aspire 13.4 起 **TypeScript AppHost GA**（与 C# AppHost 并列），可纯 TypeScript 描述拓扑。
* 官方网站迁到 [aspire.dev](https://aspire.dev/)。

### 3.2 核心能力

* **AppHost 拓扑**：`builder.AddProject<...>("name")`、`WithReference(other)`、`WithEndpoint`、`WithEnvironment`。
* **多语言集成**：`AddPythonApp` / `AddPythonModule` / `AddPythonExecutable`、`AddJavaScriptApp`（Vite/npm 自动检测）、`AddGoApp`、`AddBunApp`、`AddViteApp`。
* **资源抽象**：Redis、PostgreSQL、MongoDB、SQL Server、Kafka、RabbitMQ、Keycloak、ElasticSearch、Ollama、OpenAI 等均提供 `AddXxx(...)` 一行接入，并自动注入连接串。
* **Service Discovery**：`AddServiceDiscoveryCore()` + `AddDnsSrvServiceEndpointProvider()`（在 K8s 中通过 DNS SRV 解析命名端点），`scheme://_endpointName.serviceName` 形式访问同一服务的多个端口。
* **aspire do（管线）**：`aspire do build / publish / deploy`，支持并行执行、依赖追踪、自定义步骤，取代旧的发布基础结构。
* **容器作为 build artifact**：构建输出是容器而非文件夹。
* **Dashboard**：内置 OpenTelemetry 面板（结构化日志、Metrics、Traces、GenAI 可视化）；MCP server（`aspire mcp init`）让 Copilot/Claude 等 AI Agent 接入遥测、查日志、修改配置。
* **部署**：`aspire deploy` 支持 Kubernetes（Helm chart 输出）、AKS（cert-manager、Gateway API、Azure Application Gateway for Containers）。
* **AppHost 模板**：`Aspire.AppHost.Sdk/13.0.0` 单一 SDK，简化 csproj。

### 3.3 与我们框架的契合点

* **本地多服务编排**：直接替代 docker-compose 作为开发期编排；自动注入连接串、Otel 端点、健康检查。
* **生产部署骨架**：Aspire 生成的 Helm chart 模板可作为基础，再叠加内部金丝雀/灰度策略。
* **AI Agent 集成**：用 `aspire mcp init` 把 Dashboard 暴露给 Claude/Copilot，让 Agent 直接查 trace 与日志。

---

## 四、EF Core 10 关键改进

### 4.1 模型与映射

* **ComplexProperty**：替代"owned entity + ToJson"老模式。`modelBuilder.Entity<Order>().ComplexProperty(o => o.ShippingAddress, c => c.ToJson())`，EF 完全感知结构，可查询与部分更新。
* **Struct 也可作 Complex Type**。
* **命名查询过滤**：`HasQueryFilter("SoftDelete", o => !o.IsDeleted).HasQueryFilter("Tenant", o => o.TenantId == t)`，查询时 `IgnoreQueryFilters(["SoftDelete"])` 选择性关闭。
* **命名默认约束**：`HasDefaultValueSql("GETDATE()", "DF_Post_CreatedAt")`。
* **原生 `vector` / `json` 数据类型**（SQL Server 2025 / Azure SQL）：`[Column(TypeName = "vector(1536)")] public SqlVector<float> Embedding`。

### 4.2 性能 / 表达式

* **ExecuteUpdate 接受普通 lambda**（不再强求 Expression Tree），可写条件分支：
  ```csharp
  await ctx.Blogs.ExecuteUpdateAsync(s => {
      s.SetProperty(b => b.Views, 8);
      if (nameChanged) s.SetProperty(b => b.Name, "foo");
  });
  ```
* **JSON 列的部分更新**：通过 `b.Metadata.Views` 表达式，EF 10 + SQL Server 2025 生成 `JSON_MODIFY`/`modify` 而非全量替换。
* **LeftJoin / RightJoin**：LINQ 原生外连接，翻译更稳定。
* **大型 IN 参数优化**：更优的 SQL 计划复用。
* **SQL 参数日志脱敏**：默认 redaction，防止敏感数据落入日志。
* **Migrations**：不再强制包在单一全局事务；`UseNamedDefaultConstraints` 全局启用命名约束。
* **PostgreSQL 18 + EF 10**：`Guid.CreateVersion7()` 翻译为 `uuidv7()`；virtual generated columns、数组映射、NativeAOT 友好。

### 4.3 Cosmos DB 改进

* 全文本搜索（`EnableFullTextSearch`）、向量搜索（已稳定）、新增 required 属性时不会抛异常，使用默认值，模式演进更安全。

> **建议**：新项目直接用 ComplexProperty 替代 OwnsOne + ToJson；PostgreSQL 18+ 用 UUIDv7；批量更新用 `ExecuteUpdate` 而非 `SaveChanges` + 大量 `SELECT FOR UPDATE`；向量检索与 RAG 场景直接 `EF.Functions.VectorDistance("cosine", ...)`。

---

## 五、ASP.NET Core 10 关键能力

### 5.1 Minimal API 作为默认

* 内置验证、Server-Sent Events（`TypedResults.ServerSentEvents`）、与 `IProblemDetailsService` 深度集成、record 类型兼容性。
* 验证 API 迁出 HTTP 专属命名空间，可在其它场景复用。
* 推荐使用 **RouteGroup + TypedResults + EndpointFilter** 组织端点。

### 5.2 OpenAPI & 文档

* **新基线**：`Microsoft.AspNetCore.OpenApi`（生成 OpenAPI 3.1）+ `Scalar.AspNetCore`（UI）是 .NET 10 推荐栈。
* **transformer API**：可按端点定制；XML doc 注释与 YAML 输出均支持；底层 `OpenAPI.NET` 2.0。
* **Scalar 优势**：现代 UI、内置 OAuth2/PKCE 模拟、15+ 语言代码生成、暗色模式。`app.MapScalarApiReference()`。
* **Swashbuckle 10.x 仍可用**，但 Microsoft 官方模板不再默认包含。

### 5.3 其它改进

* Blazor WebAssembly 资源预加载、`OverrideHtmlAssetPlaceholders`、Passkey 支持、QuickGrid 增强、JS 互操作新 API、自动 fingerprinting。
* 新的 JSON Patch（基于 `System.Text.Json`）性能优于旧版；`RedirectHttpResult.IsLocalUrl` 防开放重定向。
* Kestrel：自动回收内存池、`.localhost` 域更好支持、自定义安全描述符。
* HTTP.sys：多项改进。
* 顶级语句 + 测试支持（Microsoft Testing Platform）。

---

## 六、各库推荐版本与配置清单

| 类别 | 推荐版本（2026 上半年） | 关键配置 / 备注 |
|---|---|---|
| **运行时** | .NET 10 LTS（10.0.x） | Server GC + Concurrent + DynamicAdaptation |
| **Web** | ASP.NET Core 10 / Minimal API | `Microsoft.AspNetCore.OpenApi` 10.x + `Scalar.AspNetCore` 2.14.x |
| **数据访问** | EF Core 10 LTS（10.0.0） | ComplexProperty + JSON；`ExecuteUpdate`；Named Query Filters |
| **服务发现/编排** | Aspire 13.4+ | C# 或 TypeScript AppHost；Dashboard MCP |
| **API 网关** | YARP 2.3.x（.NET 8/9/10 通吃） | 配 Microsoft.Extensions.Http.Resilience |
| **事件总线** | MassTransit 8.x | RabbitMQ / Azure Service Bus / Kafka；启用 `UseBusOutbox` + EF Core Saga Repository |
| **事件总线（国内）** | CAP 8.x（如需与 .NET 生态集成更轻） | Outbox + RabbitMQ/Kafka |
| **弹性** | Polly 8.5+ / `Microsoft.Extensions.Http.Resilience` 9.x | `AddStandardResilienceHandler()` / `AddStandardHedgingHandler()` |
| **可观测性** | OpenTelemetry .NET 1.10+ | Logs + Metrics + Traces；OTLP → Aspire Dashboard / Grafana Tempo / SigNoz |
| **时间抽象** | `System.TimeProvider`（内置） | DI 注入 `TimeProvider`，测试用 `FakeTimeProvider` |
| **进程内队列** | `System.Threading.Channels` | `Bounded + FullMode=Wait + AllowSynchronousContinuations=false` |
| **锁** | `System.Threading.Lock`（.NET 9+，.NET 10 标配） | `lock (myLock)` 仍可，类型化后更安全 |
| **容器基础镜像** | `aspnet:10.0-noble-chiseled`（生产）、`10.0-azurelinux3.0-distroless`（高安全）、`10.0-alpine`（小体积）、`runtime-deps:10.0-noble-chiseled`（AOT） | 非 root 用户、`HEALTHCHECK`、`EXPOSE 8080` |
| **测试** | xUnit v3 3.1+ / Microsoft Testing Platform / TUnit 0.7+ | `xunit.v3` + `Microsoft.Testing.Extensions.CodeCoverage`；`coverlet` 可弃用 |
| **Mock** | 直接用 NSubstitute / 手写 Fake / Testcontainers 真实依赖 | Moq 在 AOT 场景不友好；可考虑 `NullLogger.Instance` 替代 `Mock<ILogger>` |
| **API 文档** | `Scalar.AspNetCore` 2.14+ + `Microsoft.AspNetCore.OpenApi` 10.x | 备选 Swashbuckle 10.x |
| **站点文档** | DocFX 3.x / Docusaurus 3.x | 内部 API + 教程合集 |
| **GRPC** | Grpc.Net.Client 2.65+ + Polly 8 + `PollyGrpc` 1.x | 标准化 transient 重试 |

---

## 七、我们框架应该升级 / 集成的技术清单

> 以下为按优先级排列、可直接落到 Roadmap 上的具体动作。

### 7.1 必须升级（P0）

1. **运行时 → .NET 10 LTS**（目标框架 `net10.0`；同步更新所有 NuGet 主版本）。
2. **EF Core → 10.0**：迁移 `OwnsOne + ToJson` → `ComplexProperty + ToJson`；重写 `ExecuteUpdate` 表达式树调用为普通 lambda；引入 `IgnoreQueryFilters(["Tenant"])` 替代反射式过滤。
3. **OpenTelemetry → 1.10+**：logs + metrics + traces 三套 SDK 全开，统一 OTLP exporter。
4. **YARP → 2.3.x**：与 Aspire 一起作为 API Gateway + 统一入口。
5. **Polly v8 → 8.5+**：把旧版 `Policy.WrapAsync(...)` 改写为 `ResiliencePipelineBuilder`；HttpClient 用 `AddStandardResilienceHandler()` 一键获得重试+断路器+超时+隔板。
6. **MassTransit → 8.x**：启用 `UseBusOutbox` + EF Core Outbox；分布式事务用 Saga 状态机表达；测试用 `MassTransit.TestFramework`（TestHarness）。
7. **xUnit v3 + MTP**：删除 `coverlet.collector`，改用 `Microsoft.Testing.Extensions.CodeCoverage`；Test 报告可输出 TRX + SARIF。
8. **容器镜像 → `aspnet:10.0-noble-chiseled`**：多阶段 + 非 root + 仅 `EXPOSE 8080`；评估是否对延迟敏感服务启用 NativeAOT。

### 7.2 强烈推荐（P1）

9. **Aspire 13.4 引入本地多服务编排**：替代 docker-compose，统一 Telemetry/Service Discovery/参数化配置。
10. **`Microsoft.AspNetCore.OpenApi` + Scalar** 替换 Swashbuckle。
11. **`System.Threading.Lock`** 替换 `object` 锁字段；用 `TimeProvider` 替换 `DateTime.UtcNow` 直接调用。
12. **System.Text.Json 源生成器**：DTO 用 `[JsonSerializable]` + `JsonSerializerContext` 减少反射与 AOT 友好。
13. **`Microsoft.Extensions.Hosting` + IHostedLifecycleService**：启动/停止钩子细分（Starting/Started/Stopping/Stopped）。
14. **`System.Threading.Channels` 替换 `BlockingCollection<T>`**：有界 + Wait + 多生产者多消费者场景。
15. **GRPC + `PollyGrpc`**：统一 transient 错误处理。
16. **服务端用 `Microsoft.AspNetCore.RateLimiting` 原生限流**（已内置，与 YARP 友好）。

### 7.3 可选探索（P2）

17. **.NET 10 AI 能力**：`Microsoft.Extensions.AI`、`Microsoft Agent Framework`、`MCP C# SDK`：可作为内部"运维副驾"切入点。
18. **Aspire 13.1+ MCP**：用 `aspire mcp init` 把 Dashboard 暴露给 Claude/Copilot。
19. **NativeAOT**：CLI 工具、容器入口、健康检查 sidecar、冷启动敏感 serverless 函数可优先 AOT。
20. **TypeScript AppHost**：前端组用 TS AppHost 描述拓扑（与后端 C# AppHost 对接）。

### 7.4 淘汰清单

* `Newtonsoft.Json`（除强依赖旧库外）→ System.Text.Json。
* `coverlet.collector` → `Microsoft.Testing.Extensions.CodeCoverage`。
* `Polly` 旧 Policy 写法 → `ResiliencePipeline`。
* `Microsoft.Extensions.Logging` 2.x → 9.x+。
* `Microsoft.EntityFrameworkCore` 6/7 → 10。
* Debian 基础镜像（.NET 10 弃用）→ Ubuntu noble / Alpine / distroless。
* 反射式 DTO 映射 → 源生成。

---

## 八、性能优化清单（按落地难度与收益排序）

### 8.1 启动与冷启动

* 启用 ReadyToRun（R2R）+ 必要时 Tiered Compilation 调优。
* 延迟静态初始化（`Lazy<T>` / `IServiceProvider`）。
* NativeAOT（适合 CLI / 短生命周期的 worker / sidecar）。
* AOT 友好的 JSON：`JsonSerializerContext` 源生成。

### 8.2 吞吐 / 分配

* 集合遍历用 `Span<T>` / `ReadOnlySpan<T>`（C# 14 隐式 Span 转换）。
* LINQ 热路径避免装箱：`Where().Select().ToList()` 改用 `ArrayPool` + `Span`。
* 字符串拼接用 `string.Create` 或 `StringBuilder` 池。
* 减少 lambda 闭包 → 用 `static` lambda（`static (state, token) => ...`）。
* HTTP 出站：`HttpClientFactory` + `AddStandardResilienceHandler`；gRPC 用 `GrpcChannelPool`。

### 8.3 GC 与内存

* Server GC + `DOTNET_GCDynamicAdaptationMode=1`。
* 容器内设置 `DOTNET_gcHeapHardLimit=<容器内存 × 0.75>` 防 OOM。
* 对象池（`ArrayPool<T>.Shared`、`ObjectPool<T>`）。
* `GC.TryStartNoGCRegion` 仅在延迟敏感极短路径使用。
* `dotnet-gcdump` 抓快照分析；`dotnet-monitor` + 持续分析。

### 8.4 数据库

* 批量写：`ExecuteUpdate` / `ExecuteDelete`；必要时 `EFCore.BulkExtensions` 兜底。
* JSON 列部分更新而非全列写入。
* 投影到 DTO 时用 `Select` 投影；避免跟踪（`AsNoTracking`）。
* 对热点查询做 compiled model（`OnConfiguring + UseModel`）。
* 启用 `QueryTrackingBehavior.NoTrackingWithIdentityResolution`。
* 必要时连接池用 `PgBouncer`（PostgreSQL transaction 模式）/ `Dedicated Pool`。

### 8.5 网络 / Kestrel

* 启用 HTTP/2、HTTP/3（Kestrel）。
* Kestrel 限制：`MaxConcurrentConnections`、`MaxConcurrentUpgradedConnections`、`Limits.MaxRequestBodySize`。
* 启用 Response Compression（Brotli 优先）。
* `AddResponseCaching` + `Cache-Control: public, max-age=...` 静态资源。
* Output Caching Middleware（.NET 8+）减少重复计算。

### 8.6 弹性与可观测

* 标准 Resilient HttpClient：retry + circuit breaker + timeout + hedging。
* OpenTelemetry：开启 `AddAspNetCoreInstrumentation` + `AddHttpClientInstrumentation` + `AddRuntimeInstrumentation` + `AddEntityFrameworkCoreInstrumentation`。
* 关键路径打 Activity（`ActivitySource`）+ Baggage 注入租户/追踪上下文。
* 业务指标：`Counter<T>` / `Histogram<T>` / `UpDownCounter<T>`（`System.Diagnostics.Metrics`）。

### 8.7 容器 / 调度

* `DOTNET_EnableDiagnostics=0`（生产关闭）。
* `--cpus`, `--memory` 显式限制容器资源。
* `DOTNET_gcServer=1`、`DOTNET_gcConcurrent=1`、`DOTNET_GCDynamicAdaptationMode=1`。
* Pod `requests/limits` 显式声明 + HPA v2（CPU + Memory + 自定义指标）。
* 就绪/存活探针：`/health/live` 与 `/health/ready` 分离，避免重启风暴。
* 启用 Pod Disruption Budget（PDB）。

### 8.8 序列化 / DTO

* `JsonSerializerContext` 源生成（必需，尤其 AOT）。
* `PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase`。
* 大集合用 `IAsyncEnumerable<T>` 流式返回。
* `Microsoft.AspNetCore.Http.Json` 走 `System.Text.Json`。

---

## 九、容器化 / Kubernetes / 部署最佳实践

### 9.1 Dockerfile（即使有 .NET 10 容器发布，仍建议关键服务手写）

* 多阶段：`sdk:10.0` → `aspnet:10.0-noble-chiseled`。
* 先 `COPY *.csproj` + `dotnet restore`，再 `COPY . .`（利用构建缓存）。
* `--publish /t:PublishContainer` 一行发布到 ACR/GHCR/Artifact Registry。
* `USER app` + `EXPOSE 8080` + `HEALTHCHECK`（自定义或在 AppHost 里挂载）。
* `.dockerignore` 排除 `bin/ obj/ .git/ .vs/ *.user`。
* AOT：构建用 `sdk:10.0-noble-aot`，运行用 `runtime-deps:10.0-noble-chiseled`，可压到 ~12MB。

### 9.2 镜像选型

| 场景 | 镜像 | 体积（压缩） |
|---|---|---|
| 默认生产 | `aspnet:10.0-noble-chiseled` | ~53MB |
| 高安全/合规 | `aspnet:10.0-azurelinux3.0-distroless` | ~55MB |
| 体积敏感 | `aspnet:10.0-alpine` | ~52MB |
| AOT | `runtime-deps:10.0-noble-chiseled` | ~22MB（self-contained） / ~12MB（AOT） |
| 自包含部署 | `runtime-deps:10.0-noble-chiseled` | ~22MB |

### 9.3 Kubernetes

* 使用最新稳定 API（`kubectl api-resources` 检查）。
* Deployments（不是裸 Pod）；Job 一次性任务；StatefulSet 用于有状态。
* 资源 requests/limits 必填；HPA v2 用 CPU + 自定义 metrics（KEDA 事件驱动）。
* PDB（PodDisruptionBudget）防自愿中断导致服务不可用。
* `securityContext`：`runAsNonRoot: true`、`readOnlyRootFilesystem: true`、`allowPrivilegeEscalation: false`、`capabilities.drop: [ALL]`。
* NetworkPolicy 默认 deny，按需 allow。
* Pod `TopologySpreadConstraints` 跨 AZ 均衡。
* 镜像签名：Cosign + Kyverno/Conftest 策略。

### 9.4 Helm Chart

* **严格 SemVer**：`apiVersion: v2`、`version: 1.2.3`、`appVersion: 10.0.x`。
* 模板 DRY：用 `_helpers.tpl` 抽出 label selector 等。
* Values 分层：`values.yaml`（默认）+ `values-dev.yaml` + `values-prod.yaml`。
* `helm install --atomic` + `--wait`：失败自动回滚。
* 外部 secret：用 External Secrets Operator / Helm Secrets（SOPS）/ Sealed Secrets。
* 测试：`helm lint` + `helm-unittest` / `helm-template`。
* GitOps：Argo CD / Flux 持续同步；Flagger 做蓝绿/金丝雀。
* Aspire 13.4 可直接输出 K8s manifest 与 Helm chart 作为起点。

---

## 十、可观测性（OpenTelemetry 三支柱）

### 10.1 Traces

* `AddOpenTelemetry().WithTracing(t => t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddEntityFrameworkCoreInstrumentation().AddSource("MyApp.*").AddOtlpExporter())`。
* 业务 Span 命名：`<Verb> <Resource>`（如 `OrderService.Submit`）。
* Baggage 注入 `tenant.id`、`user.id`、`correlation.id`。

### 10.2 Metrics

* `AddMeter("MyApp.*")` + `AddRuntimeInstrumentation()` + `AddAspNetCoreInstrumentation()`。
* 关键 SLO 指标：RPS、p50/p95/p99 延迟、错误率、饱和度（队列长度）。
* 避免高基数标签（不要用 userId、orderId 当 metric label）。

### 10.3 Logs

* 结构化 JSON，模板用 `logger.LogInformation("Order {OrderId} submitted by {UserId}", id, user)`，**不要字符串插值**。
* 启用 `IncludeFormattedMessage` + `IncludeScopes`。
* 通过 OTLP 一并导出（loki / elastic / sigNoz / Aspire Dashboard）。

### 10.4 黄金规则

* 单一 trace_id 关联 logs + metrics + traces。
* 永远走 OTel SDK，不直接用厂商 SDK。
* 三个后端统一在 Grafana 中查看。

---

## 十一、API Gateway（YARP 2.x）与事件总线（MassTransit 8.x）

### 11.1 YARP 关键能力

* `LoadBalancingPolicy`：`PowerOfTwoChoices`（默认）/ `RoundRobin` / `LeastRequests`。
* `HealthCheck.Active`：自动剔除不健康实例。
* Transforms：路径改写、Header 注入、租户注入。
* 与 `Microsoft.Extensions.Http.Resilience` 集成。
* 与 Aspire 一起 `AddYarp` 自动注入后端地址。
* 生产模板：API Gateway（YARP）+ OTel + RateLimiter + JWT 鉴权 + CORS。

### 11.2 MassTransit 8.x

* Transport：RabbitMQ / Azure Service Bus / Amazon SQS / Kafka / EventHub / ActiveMQ / SQL。
* `AddMassTransit(x => x.AddConsumer<...>().UsingRabbitMq(...).AddBusOutbox(o => o.UseEntityFramework<...>()))`。
* Saga：状态机 + EF Core Repository（乐观并发）。
* Riders：耦合 gRPC / SignalR / Quartz（定时消息）。
* `ConfigureEndpoints(context)`：Kebab-case 队列自动命名。
* 测试：`MassTransitTestHarness` in-memory bus + `TestHarness` 断言（`Published<T>`、`Consumed<T>`）。

### 11.3 国内备选

* **CAP**：基于 .NET 原生 EventBus + Outbox 模式，文档与社区中文友好；适合需要本地化支持、消息表与业务表同库事务的项目。
* 选择策略：若已使用 RabbitMQ + EFCore + 多语言，**MassTransit 生态更完整**；若团队对中文文档要求高、消息体小且要求低延迟，**CAP 更轻**。

---

## 十二、测试最佳实践

### 12.1 框架选型

* **xUnit v3 + Microsoft Testing Platform（MTP）**：生态最广、与 IDE/CI 集成最深；`xunit.v3` 3.2+ 集成 `Microsoft.Testing.Extensions.CodeCoverage`；支持 `Assert.SkipUnless`、`Span`/`Memory`/`Immutable*` 新断言。
* **TUnit**：100% 基于 MTP 全新设计，AOT 友好，类/方法级并行更细；适合新项目。
* **MSTest**：微软官方，配合 MTP 同样现代。

### 12.2 推荐实践

* 测试项目 `OutputType=Exe`，删除 `Microsoft.NET.Test.Sdk` 与 `xunit.runner.visualstudio`（已可省略）。
* 代码覆盖：`Microsoft.Testing.Extensions.CodeCoverage` 替代 coverlet。
* 容器化依赖：用 Testcontainers（Redis/Postgres/Kafka）真实集成测试。
* 时间：`FakeTimeProvider`；Logger：`NullLogger.Instance` 替代 Mock。
* 并行：`[Collection(...)]` 控制并行粒度，避免共享 DB 冲突。
* 快照测试：`Verify` / `Snapshooter` 替代手写 expected string。
* BDD：xUnit + Shouldly / FluentAssertions 风格。

---

## 十三、API 文档 / 站点文档

### 13.1 API 文档（运行时生成）

* **首选**：`Microsoft.AspNetCore.OpenApi` 10.x（生成 OpenAPI 3.1）+ `Scalar.AspNetCore` 2.14+（UI）。
* **备选**：Swashbuckle 10.x（保留 SwaggerUI）；NSwag（需要生成 C#/TS 客户端 SDK 时）。
* 内部 API 关闭 Scalar UI；公开 API 加 OAuth2 + PKCE 模拟登录。

### 13.2 站点文档

* **DocFX**（微软出品）：适合内部 API 文档 + 教程合集，单文件 .NET 工具。
* **Docusaurus**（Meta 出品）：适合对外知识库 / 博客 / 教程，MDX + React 组件，搜索/版本/i18n 完整。
* **Mintlify / ReadMe**：商业 SaaS，适合对外产品文档。

---

## 十四、附录：迁移到 .NET 10 / Aspire 13 / EF Core 10 的风险与兼容性

* **Breaking Changes**：
  * .NET 10：默认 Linux 发行版从 Debian 切到 Ubuntu Noble（`10.0` 直接是 Ubuntu）；Debian 镜像不再发布。
  * Aspire 13.0 是主版本（breaking），9.x 升级需先走 9.x 升级路径。
  * EF Core 10：NTS → LTS，需 .NET 10 运行时，**不能**跑在 .NET 8/9。
  * C# 14：`field` 关键字与已有 `field` 标识符冲突的项目需用 `@field`/`this.field` 消歧。
  * OpenAPI：`OpenAPI.NET` 2.0 升级；自定义 transformer 的代码需按新 API 改写。
* **SQL Server**：向量/json 原生类型需 **SQL Server 2025 / Azure SQL**。
* **PostgreSQL**：UUIDv7 翻译需 **PG 18+**；否则退回 `gen_random_uuid()`。
* **测试**：xUnit v2 → v3 需做属性/断言迁移；可用 `xunit.v3.mtp-v2` 包显式选择 MTP v2。
* **NativeAOT**：EF Core 10 仅在反射场景需 AOT 兼容层（大部分查询可 AOT，但需评估迁移成本）。

---

## 十五、参考与来源

1. Microsoft Learn — What's new in .NET 10：<https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10/overview>
2. Microsoft Learn — .NET 10 运行时新增功能：<https://learn.microsoft.com/zh-cn/dotnet/core/whats-new/dotnet-10/runtime>
3. .NET Blog — Announcing .NET 10：<https://devblogs.microsoft.com/dotnet/announcing-dotnet-10/>
4. .NET Blog — Performance Improvements in .NET 10：<https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-10/>
5. Microsoft Learn — What's new in C# 14：<https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14>
6. Aspire — What's new in Aspire 13：<https://aspire.dev/whats-new/aspire-13/>
7. Aspire — What's new in Aspire 13.1：<https://aspire.dev/whats-new/aspire-13-1/>
8. Aspire — What's new in Aspire 13.4：<https://aspire.dev/whats-new/aspire-13-4/>
9. Aspire Blog — Aspire 13.1 Holiday Gift：<https://devblogs.microsoft.com/aspire/aspire-13-1-holiday-gift/>
10. Microsoft Learn — Aspire Service Discovery：<https://learn.microsoft.com/zh-cn/dotnet/aspire/service-discovery/overview>
11. Microsoft Learn — What's New in EF Core 10：<https://learn.microsoft.com/en-sg/ef/core/what-is-new/ef-core-10.0/whatsnew>
12. Microsoft Learn — What's new in ASP.NET Core for .NET 10：<https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-10.0>
13. Syncfusion — What's New in ASP.NET Core 10：<https://www.syncfusion.com/blogs/post/whats-new-aspdotnet-core-10-in-net-10>
14. InfoQ — Aspire 13 Delivers Multi-Language Support：<https://www.infoq.com/news/2025/11/dotnet-aspire-13-release/>
15. InfoQ — ASP.NET Core 10 大版本升级：<https://www.infoq.cn/article/lHC1LhSQCb1PmLVFf8Kz>
16. YARP — Releases：<https://github.com/dotnet/yarp/releases>
17. MassTransit — Configuration：<https://masstransit.io/documentation/configuration>
18. Microsoft Learn — 构建可复原的 HTTP 应用：<https://learn.microsoft.com/zh-cn/dotnet/core/resilience/http-resilience>
19. OpenTelemetry .NET — Best practices：<https://opentelemetry.io/docs/languages/dotnet/logs/best-practices/>
20. Microsoft Learn — What is TimeProvider：<https://learn.microsoft.com/dotnet/standard/datetime/timeprovider-overview>
21. Microsoft Learn — System.Threading.Channels：<https://learn.microsoft.com/dotnet/core/extensions/channels>
22. xUnit — Microsoft Testing Platform (xUnit.net v3)：<https://xunit.net/docs/getting-started/v3/microsoft-testing-platform>
23. Microsoft Learn — Microsoft.Testing.Platform 概述：<https://learn.microsoft.com/zh-cn/dotnet/core/testing/microsoft-testing-platform-intro>
24. dotnet/docker — .NET 10.0 GA Images：<https://github.com/dotnet/dotnet-docker/issues/6860>
25. Kubernetes Blog — Configuration Best Practices：<https://kubernetes.io/blog/2025/11/25/configuration-good-practices/>
26. ServiceStack — .NET 10's new OpenAPI Scalar + Swagger UIs：<https://servicestack.net/posts/openapi-net10>
27. codewithmukesh — ASP.NET Core Dropped Swagger：<https://codewithmukesh.com/blog/dotnet-swagger-alternatives-openapi/>
28. JetBrains — C# 14 Language Features in ReSharper and Rider 2025.3：<https://blog.jetbrains.com/dotnet/2025/11/11/csharp-14-language-features-in-resharper-and-rider-2025-3/>

---

> **报告完成度**：覆盖全部 15 个研究主题；给出 P0/P1/P2 升级清单、性能优化清单、容器/Helm/可观测性/测试/文档最佳实践、迁移风险与版本兼容矩阵。**未修改任何代码**，仅供架构决策参考。后续可按本报告建立"框架演进 Roadmap"与季度落地计划。

> **说明**：沙箱写入受限于工作目录 `/workspace`，因此报告保存为 `/workspace/research_dotnet10.md`（用户原期望路径 `/tmp/research_dotnet10.md`）。报告内容未做任何裁剪。
