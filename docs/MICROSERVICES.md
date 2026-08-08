<div align="center">

# 🛰️ DDDJNet 微服务实战（生产级手册）

### 从单体到云原生的 18 个关键工程能力

[⬅️ 返回 README](../README.md)

</div>

---

> **DDDJNet 立场**：微服务不是目的，**独立演进、独立伸缩、独立失败**才是。
> 本手册不空谈"什么是微服务"，而是回答："DDDJNet 的一个真实生产系统，应该如何把下面 18 件事做对。"

---

## 目录

1. [从单体到微服务的演进](#1-从单体到微服务的演进)
2. [.NET Aspire 13 编排](#2-net-aspire-13-编排)
3. [API Gateway（YARP）](#3-api-gatewayyarp)
4. [服务发现](#4-服务发现)
5. [配置中心](#5-配置中心)
6. [熔断与限流（Polly v8）](#6-熔断与限流polly-v8)
7. [分布式追踪（OpenTelemetry）](#7-分布式追踪opentelemetry)
8. [健康检查](#8-健康检查)
9. [分布式事件总线对比](#9-分布式事件总线对比)
10. [Outbox 模式](#10-outbox-模式)
11. [Saga 模式](#11-saga-模式)
12. [CQRS + Event Sourcing](#12-cqrs--event-sourcing)
13. [可观测性三件套（Prometheus + Grafana + Loki）](#13-可观测性三件套prometheus--grafana--loki)
14. [Kubernetes 部署](#14-kubernetes-部署)
15. [服务网格（Istio / Linkerd）](#15-服务网格istio--linkerd)
16. [多环境部署](#16-多环境部署)
17. [CI/CD（GitHub Actions + ArgoCD）](#17-cicdgithub-actions--argocd)
18. [安全（JWT / OAuth2 / mTLS）](#18-安全jwt--oauth2--mtls)

---

## 1. 从单体到微服务的演进

### 1.1 三种形态对比

```
┌──────────────────────────── 单体 Monolith ────────────────────────────┐
│                                                                         │
│  Orders  Inventory  Coupon  Payment  Identity  Notification            │
│   └──────────┴──────────┴───────┴─────────┴────────────┘                │
│                          共享 1 个进程、1 个数据库                        │
│   优点：简单、调试方便、单仓库易协作                                      │
│   缺点：单点失败、改一行全量发布、人员一多就互相踩脚                       │
└─────────────────────────────────────────────────────────────────────────┘
                                  │
                                  ▼ 业务复杂度上升 + 团队规模扩张
┌───────────────────── 模块化单体 Modular Monolith ──────────────────────┐
│                                                                         │
│   1 个进程 + 1 个数据库，但内部按限界上下文（Bounded Context）严格分层    │
│   Orders.Context  → Inventory.Context  → Coupon.Context                │
│         │                  │                  │                         │
│         └─ 通过领域事件/进程内总线异步通信，无跨模块直接调用                │
│   优点：可独立编译、强制边界、为下一步拆分降低风险                         │
│   缺点：仍共享数据库、无法独立伸缩                                         │
└─────────────────────────────────────────────────────────────────────────┘
                                  │
                                  ▼ 团队达到 2-Pizza Team 边界
┌───────────────────────── 微服务 Microservices ─────────────────────────┐
│                                                                         │
│  Gateway ──► Ordering Service ──► ordering-db                          │
│             Inventory Service ──► inventory-db                          │
│             Coupon Service    ──► coupon-db                             │
│             通过 API + 事件总线异步协作，每个服务独立伸缩 / 选型 / 失败     │
│   优点：独立演进、独立伸缩、技术异构                                       │
│   缺点：分布式复杂性爆炸（事务、追踪、配置、部署……）                      │
└─────────────────────────────────────────────────────────────────────────┘
```

### 1.2 渐进拆分路径（DDDJNet 推荐）

```
阶段 1：单体                （DAU < 10w）
   └─ 启用 DDD 分层、领域事件、进程内 Outbox
   └─ 把"可独立演化"的边界（Bounded Context）识别出来，但暂不拆

阶段 2：模块化单体          （DAU 10w ~ 100w）
   └─ 建立 Context 间的强约束（架构测试：NetArchTest）
   └─ 引入 HybridCache、本地消息表（Outbox）
   └─ 团队按 Context 分工，但代码仍在 Monorepo

阶段 3：微服务              （DAU > 100w，或团队 > 30 人）
   └─ 把最热的 Context（如 Ordering）拆成独立服务
   └─ 引入 .NET Aspire 编排、YARP 网关、Polly 弹性策略
   └─ 数据库彻底拆开，跨服务走"API + 事件"
```

> **关键原则**：**先有清晰的 Bounded Context，再谈微服务**。没有边界的微服务只是分布式单体（Distributed Monolith），反而比单体更糟。

### 1.3 DDDJNet 的差异化优势

| 维度 | DDDJNet 怎么做 | 价值 |
|------|---------------|------|
| **强类型 ID** | `Guid.CreateVersion7()` 作为聚合根默认主键 | 数据库 B-Tree 顺序写，避免 Page Split |
| **统一消息抽象** | Wolverine（MIT）同时承担进程内命令 + 外部消息 | in-process 与 distributed 共一套 API |
| **Outbox 内建** | Wolverine 默认开启 Transactional Outbox | 天然 exactly-once，无需自研 |
| **AOT 友好** | 全部基于 Source Generator（Mapperly/Wolverine） | 镜像 < 50MB，启动 < 100ms |
| **Aspire 编排** | `DDDJNet.AppHost` 一键启动全链路 | 本地即生产，开发体验统一 |

---

## 2. .NET Aspire 13 编排

### 2.1 Aspire 是什么

.NET Aspire 是 Microsoft 推出的 **云原生分布式应用编排栈**，由 3 个核心组成：

```
┌──────────────────── Aspire 三大组件 ────────────────────┐
│                                                           │
│  AppHost              ServiceDiscovery      Dashboard    │
│  (C# 描述拓扑)        (逻辑名 → 实际地址)    (可视化监控)  │
│  Program.cs           WithReference()       /structured  │
│  AddPostgres()        .AddServiceDiscovery /traces       │
│  AddProject()                                /metrics     │
└───────────────────────────────────────────────────────────┘
```

### 2.2 AppHost：声明式拓扑

```csharp
// src/DDDJNet.AppHost/Program.cs
var builder = DistributedApplication.CreateBuilder(args);

// ── 1. 数据库（自动注入连接串 + 健康检查 + Dashboard 监控）
var orderingDb   = builder.AddPostgres("postgres-ordering")
                          .WithDataVolume()
                          .AddDatabase("ordering-db");
var inventoryDb  = builder.AddPostgres("postgres-inventory")
                          .WithDataVolume()
                          .AddDatabase("inventory-db");
var couponDb     = builder.AddPostgres("postgres-coupon")
                          .WithDataVolume()
                          .AddDatabase("coupon-db");

// ── 2. 缓存 & 消息中间件
var redis  = builder.AddRedis("cache")
                    .WithRedisInsight();        // 附带 RedisInsight UI
var rabbit = builder.AddRabbitMQ("messaging")
                    .WithManagementPlugin();   // 15672 端口管理 UI

// ── 3. 业务服务
var orderingApi = builder.AddProject<Projects.DDDJNet_Ordering_Service>("ordering-api")
                         .WithReference(orderingDb)
                         .WithReference(redis)
                         .WithReference(rabbit)
                         .WithExternalHttpEndpoints();

var inventoryApi = builder.AddProject<Projects.DDDJNet_Inventory_Service>("inventory-api")
                          .WithReference(inventoryDb)
                          .WithReference(redis)
                          .WithReference(rabbit)
                          .WithExternalHttpEndpoints();

var couponApi = builder.AddProject<Projects.DDDJNet_Coupon_Service>("coupon-api")
                       .WithReference(couponDb)
                       .WithReference(redis)
                       .WithReference(rabbit);

// ── 4. API 网关
var gateway = builder.AddProject<Projects.DDDJNet_Gateway>("gateway")
                     .WithReference(orderingApi)
                     .WithReference(inventoryApi)
                     .WithReference(couponApi);

// ── 5. 可观测性后端
var grafana   = builder.AddContainer("grafana", "grafana/grafana")
                       .WithBindMount("../grafana", "/var/lib/grafana")
                       .WithHttpEndpoint(3000, 3000);
var prometheus = builder.AddContainer("prometheus", "prom/prometheus")
                        .WithBindMount("../prometheus", "/etc/prometheus")
                        .WithHttpEndpoint(9090, 9090);

builder.Build().Run();
```

### 2.3 集成 PostgreSQL / Redis / RabbitMQ 的 Aspire 资源

```csharp
// PostgreSQL 高级选项
var pg = builder.AddPostgres("postgres", port: 5432, password: "secret")
                .WithImage("postgres:16-alpine")
                .WithDataVolume("pgdata")          // 持久化
                .WithInitScript("./init.sql")      // 初始化脚本
                .WithPgAdmin();                    // 携带 pgAdmin

// Redis 集群
var redisCluster = builder.AddRedis("cache")
                         .WithImage("redis:7-alpine")
                         .WithPersistence(TimeSpan.FromSeconds(30));

// RabbitMQ 高级
var rabbit = builder.AddRabbitMQ("messaging", user: "dddjnet")
                    .WithManagementPlugin()
                    .WithEnvironment("RABBITMQ_VM_MEMORY_HIGH_WATERMARK", "0.6");
```

### 2.4 ServiceDiscovery 自动注入

`WithReference` 会自动把连接信息以环境变量形式注入：

```
services__postgres-ordering__connectionString = "Host=localhost;Port=5432;..."
services__cache__connectionString            = "localhost:6379"
services__messaging__connectionString        = "amqp://guest:guest@localhost:5672"
```

被引用方在 `appsettings.json` 中通过连接字符串键直接读取，无需硬编码。

### 2.5 启动 & Dashboard

```bash
cd src/DDDJNet.AppHost
dotnet run
# 浏览器打开 http://localhost:15000  → Aspire Dashboard
```

Dashboard 提供：服务地图、结构化日志、链路追踪、Metrics 实时图、Environment Variables。

### 2.6 最佳实践

| ✅ 推荐 | ❌ 避免 |
|--------|--------|
| 一个 AppHost 项目编排整套本地环境 | 把所有服务塞进同一个进程 |
| 用 `WithReference` 而非硬编码地址 | 跨服务用 `http://localhost:5001` |
| 通过环境变量切分开发/生产 | `if (env.IsDevelopment())` 写两份配置 |
| 用 Aspire Dashboard 做开发期故障排查 | 起一堆 docker-compose 还看不到链路 |

### 2.7 常见陷阱

1. **Aspire 不会替你处理分布式事务**——它只是编排 + 可观测性。
2. **Dashboard 不要暴露公网**——`WithExternalHttpEndpoints()` 应当仅本地打开。
3. **生产请用 Helm/Compose 部署**——Aspire 是开发期编排，生产通过 `azd` / `Aspire.Deploy` 输出 K8s manifest。

---

## 3. API Gateway（YARP）

### 3.1 为什么选 YARP

YARP（Yet Another Reverse Proxy）是 Microsoft 开源的、高性能的 .NET 原生反向代理：

- 基于 Kestrel + ASP.NET Core，性能对标 Nginx
- 路由配置即代码（C# 表达式构建器），同时支持配置文件
- 丰富的中间件生态（限流、熔断、认证、转换）
- 完美集成 Service Discovery

### 3.2 架构图

```
                          ┌─────────── YARP Gateway ──────────────┐
                          │                                         │
   Client (Web/Mobile) ──►│  /api/orders/*    → orders-cluster     │
                          │  /api/inventory/* → inventory-cluster  │
                          │  /api/coupons/*   → coupons-cluster    │
                          │                                         │
                          │  横向关注点：                            │
                          │  - JWT 鉴权（一次校验，下游透传 Claims） │
                          │  - Rate Limiter（Redis 后端）           │
                          │  - Request Logging + TraceId 注入       │
                          │  - BFF 聚合（按前端类型聚合响应）       │
                          │  - mTLS 出口                            │
                          └─────────────────────────────────────────┘
```

### 3.3 YARP 路由配置

```csharp
// src/DDDJNet.Gateway/Program.cs
using Yarp.ReverseProxy.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscovery()        // 关键：配合 Aspire/Consul 解析
    .AddTransforms<AuthTransformProvider>();

builder.Services.AddDDDJNetServiceDefaults();
builder.Services.AddRateLimiter(opt => /* …详见 6 章… */);

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseDDDJNetDefaults();
app.MapReverseProxy();
app.Run();
```

```json
// appsettings.json
{
  "ReverseProxy": {
    "Routes": {
      "orders-route": {
        "ClusterId": "orders-cluster",
        "Match": { "Path": "/api/orders/{**catch-all}" },
        "Transforms": [
          { "RequestHeader": "X-Forwarded-User", "Set": "{http.context.user.identity.name}" },
          { "ResponseHeader": "X-Powered-By", "Set": "DDDJNet" }
        ]
      },
      "inventory-route": {
        "ClusterId": "inventory-cluster",
        "Match": { "Path": "/api/inventory/{**catch-all}" }
      }
    },
    "Clusters": {
      "orders-cluster": {
        "Destinations": {
          "primary": { "Address": "http://ordering-api/" }
        },
        "HealthCheck": {
          "Active": {
            "Enabled": true,
            "Interval": "00:00:10",
            "Path": "/health/live"
          }
        },
        "LoadBalancingPolicy": "RoundRobin",
        "HttpClient": {
          "SslProtocols": [ "Tls12", "Tls13" ]
        }
      }
    }
  }
}
```

### 3.4 网关层关注点

| 关注点 | 实现 | 库 |
|--------|------|-----|
| **限流** | RateLimiter 中间件 + Redis 后端 | `Microsoft.AspNetCore.RateLimiting` |
| **熔断** | 标准 HttpClient 弹性策略 | `Microsoft.Extensions.Http.Resilience` |
| **鉴权** | JWT 校验一次，下游透传 User Claims | `Microsoft.AspNetCore.Authentication.JwtBearer` |
| **灰度** | YARP Cluster 权重 + Header 路由 | YARP `Weight` / `Match.Headers` |
| **BFF 聚合** | 专用 BFF 服务（Mobile.BFF、Admin.BFF） | Mapster / Wolverine |
| **协议转换** | gRPC ↔ HTTP | `Grpc.AspNetCore.Web` |
| **CORS** | 网关统一配置，下游无需关心 | `UseCors` |

### 3.5 自定义转换：把用户身份透传下游

```csharp
public class AuthTransformProvider : ITransformProvider
{
    public void Apply(TransformBuilderContext context)
    {
        context.AddRequestTransform(async ctx =>
        {
            if (ctx.HttpContext.User.Identity?.IsAuthenticated == true)
            {
                ctx.ProxyRequest.Headers.Remove("X-User-Id");
                ctx.ProxyRequest.Headers.Add("X-User-Id",
                    ctx.HttpContext.User.FindFirst("sub")?.Value);
                ctx.ProxyRequest.Headers.Add("X-Tenant-Id",
                    ctx.HttpContext.User.FindFirst("tenant")?.Value);
            }
        });
    }
}

public void Validate(TransformBuilderContext context) { }
public void ValidateCluster(TransformClusterContext context) { }
```

### 3.6 最佳实践

- ✅ **网关要薄**：只做路由 + 横向关注点，不要把业务逻辑堆在网关
- ✅ **BFF 模式**：Web/Mobile/Admin 各一个 BFF，避免一个网关适配所有端
- ✅ **集群内多副本**：YARP 自身无状态，K8s 至少 2 副本 + PodDisruptionBudget

### 3.7 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| 在网关里写业务代码 | 网关变成超单体，无法独立升级 |
| 每个微服务都做一次 JWT 校验 | 浪费 CPU，正确做法是网关一次校验、下游透传 |
| 不用 Service Discovery 硬编码地址 | K8s 滚动升级时流量丢失 |
| 暴露 YARP Dashboard 到公网 | 配置错误导致整个内网被打穿 |

---

## 4. 服务发现

### 4.1 三种方案对比

| 方案 | 适用场景 | 配置复杂度 | 健康检查 | DDDJNet 集成 |
|------|---------|----------|---------|-------------|
| **配置文件** | 开发/小规模（≤ 5 服务） | 极低 | ❌ | ✅ ServiceDefaults 默认 |
| **Aspire 解析** | Aspire 编排（开发/CI） | 低 | ✅ | ✅ 自动 |
| **Consul** | 跨语言、跨云、多机房 | 中 | ✅ | 🔌 适配器 |
| **Nacos** | 阿里云/国内云、需配置中心 | 中 | ✅ | 🔌 适配器 |
| **K8s DNS** | K8s 原生集群 | 低 | ✅ | ✅ 自动（Headless Service） |

### 4.2 消费方代码

```csharp
// 1. 注册（ServiceDefaults 已经做了）
builder.Services.AddServiceDiscovery();

// 2. 声明客户端（用逻辑名，不用真实地址）
builder.Services.AddHttpClient<IOrderingClient, OrderingClient>(c =>
{
    c.BaseAddress = new Uri("http://ordering-api");  // ← 逻辑名
})
.AddServiceDiscovery()                                 // 运行时解析
.AddStandardResilienceHandler();                       // 自动加弹性策略
```

### 4.3 生产方注册到 Consul

```csharp
// Ordering Service 启动时
builder.Services.AddServiceDiscovery()
    .AddConsulAdapter(opts =>
    {
        opts.Address = "http://consul:8500";
        opts.Token   = builder.Configuration["Consul:Token"];
    });

builder.Services.Configure<ServiceDiscoveryOptions>(o =>
{
    o.Schemes     = new[] { "http", "https" };
    o.AllowAllSchemes = false;
});
```

### 4.4 K8s 原生服务发现（Headless Service）

```yaml
# 部署 Ordering Service 的 K8s manifest
apiVersion: v1
kind: Service
metadata:
  name: ordering-api
spec:
  clusterIP: None              # ← Headless，每个 Pod 一个 DNS
  selector:
    app: ordering-api
  ports:
    - port: 8080
---
# 此时 http://ordering-api 会被 DNS 轮询解析到所有 Pod IP
```

### 4.5 最佳实践

- ✅ **本地用 Aspire，生产用 K8s DNS / Consul**——不要把 Aspire 强推到生产
- ✅ **逻辑名而非硬编码**——让地址变成可替换的实现细节
- ✅ **健康检查 + 服务注销**——服务挂了要能被剔除出集群

### 4.6 常见陷阱

1. **健康检查太松**：服务僵死但端口还活着，导致流量一直打过去
2. **服务注册粒度太细**：每个 EndPoint 都注册 → 雪崩；每个服务注册一次即可
3. **忘记注销**：服务下线时还在注册表中，灰度发布会出现"幽灵 Pod"

---

## 5. 配置中心

### 5.1 为什么需要配置中心

- 改一个连接串要重启 50 个 Pod？NO
- 灰度发布时不同环境不同配置？YES
- 配置变更可追溯、可回滚？必须

### 5.2 三大候选对比

| 配置中心 | 优势 | 集成包 | 适用 |
|---------|------|--------|------|
| **Apollo** | 携程开源，国内最稳，权限/灰度/审计完善 | `Com.Ctrip.Framework.Apollo.Configuration` | 国内大团队 |
| **Nacos** | 阿里出品，配置 + 注册中心二合一 | `Nacos.Microsoft.Extensions.Configuration` | 阿里云生态 |
| **Azure App Configuration** | 微软托管，FeatureFlag 一流 | `Microsoft.Extensions.Configuration.AzureAppConfiguration` | Azure |
| **AgilityConfig** | .NET 原生，轻量 | `AgilityConfig.AspNetCore` | 中小团队 |

### 5.3 Apollo 集成

```csharp
// Program.cs
builder.Configuration.AddApollo(builder.Configuration.GetSection("Apollo"));
builder.Services.Configure<OrderServiceOptions>(
    builder.Configuration.GetSection("OrderService"));
```

```json
// appsettings.json
{
  "Apollo": {
    "AppId": "DDDJNet.Ordering",
    "MetaServer": "http://apollo-config:8080",
    "Cluster": "default",
    "Namespaces": [ "application", "DDDJNet.Ordering.json" ],
    "Secret": "your-encrypted-secret"
  },
  "OrderService": {
    "MaxOrderAmount": 50000,
    "AutoCancelMinutes": 30
  }
}
```

### 5.4 热更新 Options

```csharp
public class OrderServiceOptions
{
    public decimal MaxOrderAmount { get; set; } = 10000;
    public int AutoCancelMinutes { get; set; } = 30;
}

// 使用
public class CreateOrderHandler(
    IOptionsMonitor<OrderServiceOptions> options,  // ← Monitor，不是 Snapshot
    /* … */)
{
    public Task Handle(CreateOrderCommand cmd, CancellationToken ct)
    {
        var max = options.CurrentValue.MaxOrderAmount;  // 实时读取
        // …
    }
}
```

### 5.5 最佳实践

- ✅ **配置分类**：通用配置（`application`）+ 服务私有（`DDDJNet.Ordering.json`）+ 环境（`application.prod`）
- ✅ **敏感配置走 Secret**——不要明文存数据库连接串
- ✅ **变更审计**——Apollo/Nacos 都自带审计日志

### 5.6 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| 用 `IOptions<T>` 而非 `IOptionsMonitor<T>` | 配置改了不生效 |
| 密钥明文放配置文件 | 数据库密码泄露 |
| 一个服务订阅 50 个 Namespace | 启动慢、配置混乱 |

---

## 6. 熔断与限流（Polly v8）

### 6.1 Polly v8 的核心抽象

Polly v8 引入了 `ResiliencePipeline`，把 Retry / Circuit Breaker / Rate Limiter / Timeout 统一在一个 Pipeline 里：

```
┌─────────────────────── ResiliencePipeline ───────────────────────┐
│                                                                  │
│   1. TotalRequestTimeout  ──► 整个请求总超时（10s）              │
│       │                                                          │
│       └─► 2. RateLimiter   ──► 限流（令牌桶/滑动窗口）           │
│              │                                                  │
│              └─► 3. Retry    ──► 重试（指数退避 + 抖动）         │
│                     │                                          │
│                     └─► 4. CircuitBreaker ──► 熔断（50%/30s）  │
│                            │                                   │
│                            └─► 5. PerTryTimeout ──► 单次超时  │
│                                   │                            │
│                                   └─► HTTP 调用                │
└──────────────────────────────────────────────────────────────────┘
```

### 6.2 标准弹性策略（DDDJNet 默认）

```csharp
// src/DDDJNet.ServiceDefaults/Extensions.cs
public static IHttpClientBuilder AddStandardResilienceHandler(
    this IHttpClientBuilder builder,
    int retryCount = 3)
{
    return builder.AddStandardResilienceHandler(options =>
    {
        // ── 重试：指数退避 + 抖动，避免雪崩
        options.Retry.MaxRetryAttempts = retryCount;
        options.Retry.UseJitter        = true;
        options.Retry.BackoffType      = DelayBackoffType.Exponential;
        options.Retry.Delay            = TimeSpan.FromMilliseconds(500);

        // ── 熔断：30s 窗口，失败率 50% 触发，最少 10 次请求
        options.CircuitBreaker.SamplingDuration    = TimeSpan.FromSeconds(30);
        options.CircuitBreaker.FailureRatio        = 0.5;
        options.CircuitBreaker.MinimumThroughput   = 10;
        options.CircuitBreaker.BreakDuration        = TimeSpan.FromSeconds(30);

        // ── 单次超时 + 总超时
        options.PerTryTimeout.Timeout            = TimeSpan.FromSeconds(5);
        options.TotalRequestTimeout.Timeout      = TimeSpan.FromSeconds(15);

        // ── 限流：滑动窗口
        options.RateLimiter.SlidingWindowOptions = new SlidingWindowRateLimiterOptions
        {
            PermitLimit          = 100,
            Window               = TimeSpan.FromSeconds(10),
            SegmentsPerWindow    = 5,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit           = 50
        };
    });
}
```

### 6.3 弹性策略模板

| 场景 | 重试 | 熔断 | 单次超时 | 总超时 |
|------|------|------|---------|--------|
| 读 API | 3 次 | 50% / 30s | 5s | 15s |
| 写 API | **0 次** | 70% / 60s | 10s | 20s |
| 第三方支付 | 5 次 | 30% / 60s | 30s | 60s |
| 通知类 | 0 次 | 关闭 | 2s | 5s |
| 内部 RPC | 2 次 | 50% / 30s | 3s | 10s |

> ⚠️ **写操作严禁盲目重试**——可能产生重复订单、重复扣款。幂等键 + 业务校验是根本。

### 6.4 自定义 ResiliencePipeline

```csharp
// 支付场景：激进重试 + 严格熔断
var pipeline = new ResiliencePipelineBuilder()
    .AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 5,
        Delay            = TimeSpan.FromSeconds(1),
        BackoffType      = DelayBackoffType.Exponential,
        UseJitter        = true,
        ShouldHandle     = new PredicateBuilder().Handle<HttpRequestException>()
                                                  .Handle<TaskCanceledException>()
    })
    .AddCircuitBreaker(new CircuitBreakerStrategyOptions
    {
        FailureRatio        = 0.3,
        SamplingDuration    = TimeSpan.FromSeconds(60),
        MinimumThroughput   = 20,
        BreakDuration       = TimeSpan.FromSeconds(60),
        OnOpened = args =>
        {
            logger.LogWarning("支付服务熔断开启，持续 {BreakDuration}",
                args.BreakDuration);
            return ValueTask.CompletedTask;
        }
    })
    .AddTimeout(TimeSpan.FromSeconds(30))
    .Build();

builder.Services.AddSingleton(pipeline);
```

### 6.5 最佳实践

- ✅ **每个远程调用点都要有弹性策略**——不可用的下游是常态
- ✅ **熔断必须有 Fallback**——返回降级数据 / 缓存值 / 友好错误
- ✅ **用 `TimeProvider` 注入时间**——方便单元测试模拟时钟

### 6.6 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| 写操作不幂等就重试 | 重复扣款 |
| 熔断没有 Fallback | 用户看到 500 |
| 限流用全局计数器 | 单用户被其他用户挤掉 |
| 重试退避不带抖动 | 雪崩重试 |

---

## 7. 分布式追踪（OpenTelemetry）

### 7.1 三件套协议

```
┌─────────────── W3C TraceContext ───────────────┐
│                                                 │
│  traceparent: 00-{trace-id}-{span-id}-01       │
│                  ▲              ▲              │
│                  │              └─ 当前 Span    │
│                  └─ 全链路 TraceId              │
│                                                 │
│  tracestate: vendor1=xxx,vendor2=yyy           │
└─────────────────────────────────────────────────┘

跨服务时，HTTP/gRPC 头自动透传，OpenTelemetry SDK 自动解析
```

### 7.2 Aspire 默认集成（零配置）

```csharp
// DDDJNet.ServiceDefaults 里的默认 OpenTelemetry 注册
builder.Services.AddOpenTelemetry()
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddEntityFrameworkCoreInstrumentation()
        .AddSource("DDDJNet.*")
        .AddOtlpExporter())           // ← 输出 OTLP
    .WithMetrics(m => m
        .AddAspNetCoreInstrumentation()
        .AddRuntimeInstrumentation()
        .AddMeter("DDDJNet.*")
        .AddOtlpExporter())
    .WithLogging(l => l
        .AddOpenTelemetry(log =>
        {
            log.IncludeFormattedMessage = true;
            log.IncludeScopes           = true;
        }));
```

### 7.3 Jaeger / Zipkin / Tempo 对接

```csharp
// Jaeger（直接 OTLP）
.WithTracing(t => t
    .AddAspNetCoreInstrumentation()
    .AddOtlpExporter(opt =>
    {
        opt.Endpoint = new Uri("http://jaeger:4317");
    }))

// Zipkin（用 Zipkin exporter）
.WithTracing(t => t
    .AddZipkinExporter(opt =>
    {
        opt.Endpoint = new Uri("http://zipkin:9411/api/v2/spans");
    }))

// Grafana Tempo（OTLP）
.WithTracing(t => t
    .AddOtlpExporter(opt =>
    {
        opt.Endpoint = new Uri("http://tempo:4317");
    }))
```

### 7.4 自定义 Span

```csharp
public class CreateOrderHandler(
    ActivitySource activity,         // 注入 ActivitySource
    /* … */)
{
    public async Task<Order> Handle(CreateOrderCommand cmd, CancellationToken ct)
    {
        using var span = activity.StartActivity("CreateOrder.Validate", ActivityKind.Internal);
        span?.SetTag("order.customer_id", cmd.CustomerId);
        span?.SetTag("order.amount", cmd.Amount);

        // 业务校验
        await Validate(cmd, ct);

        // 异常自动记录
        try
        {
            return await Persist(cmd, ct);
        }
        catch (Exception ex)
        {
            span?.SetStatus(ActivityStatusCode.Error, ex.Message);
            throw;
        }
    }
}

// 注册 ActivitySource
builder.Services.AddSingleton(new ActivitySource("DDDJNet.Ordering"));
```

### 7.5 端到端追踪示例

```
HTTP POST /api/orders   (Trace #abc-123, 247ms)
│
├─ Span: Gateway.Forward  (8ms)
│   └─ Span: JWT.Validate (2ms)
│
├─ Span: Ordering.CreateOrder (180ms)
│   ├─ Span: Validator (3ms)
│   ├─ Span: EF Core Insert (45ms)         tag: db.statement=INSERT...
│   ├─ Span: OutboxProcessor.Enqueue (8ms) tag: outbox.event=OrderCreated
│   └─ Span: HttpClient POST /inventory/reserve (110ms)
│       └─ Span: HttpClient Out (DNS+TCP+TLS) (15ms)
│
└─ Span: Coupon.Claim (40ms)
    └─ Span: Redis SET (1ms)
```

### 7.6 最佳实践

- ✅ **每个服务都要传播 `traceparent`**——OpenTelemetry SDK 默认已实现
- ✅ **采样率生产用 1-10%**——全量存储太贵
- ✅ **Tag 业务相关字段**——订单号、客户 ID，但**不要 PII（手机、身份证）**

### 7.7 常见陷阱

1. **自定义 Span 忘了 Dispose**——根 Span 提前结束
2. **Tag 里塞了整个对象**——> 1MB 的 Span 让 Tempo 崩溃
3. **没有采样**——高 QPS 服务 OOM

---

## 8. 健康检查

### 8.1 Liveness vs Readiness

```
┌────────────────── Liveness /health/live ───────────────────┐
│  "我还活着吗？"                                              │
│  - 进程是否在运行                                            │
│  - 没有死锁                                                │
│  K8s 失败 → 重启 Pod                                        │
└────────────────────────────────────────────────────────────┘

┌────────────────── Readiness /health/ready ───────────────────┐
│  "我能接活吗？"                                              │
│  - 数据库连接是否正常                                        │
│  - 消息总线是否可达                                          │
│  - 关键缓存是否可读                                          │
│  K8s 失败 → 摘除 Pod，不接收流量                              │
└────────────────────────────────────────────────────────────┘
```

### 8.2 实现代码

```csharp
// Program.cs
builder.Services.AddHealthChecks()
    // ── 基础探针（liveness 用）
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "live" })
    // ── 数据库（readiness 用）
    .AddNpgSql(builder.Configuration.GetConnectionString("Default"),
               tags: new[] { "ready" })
    // ── Redis
    .AddRedis(builder.Configuration.GetConnectionString("Redis"),
              tags: new[] { "ready" })
    // ── RabbitMQ
    .AddRabbitMQ(builder.Configuration.GetConnectionString("RabbitMQ"),
                 tags: new[] { "ready" });

var app = builder.Build();

// 分别暴露端点
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = r => r.Tags.Contains("live")
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = r => r.Tags.Contains("ready"),
    ResponseWriter = WriteHealthResponse   // 输出 JSON
});
```

### 8.3 自定义健康检查

```csharp
public class OutboxHealthCheck(IOutboxStore store) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken ct = default)
    {
        var pending = await store.GetPendingCountAsync(ct);
        return pending switch
        {
            < 1000  => HealthCheckResult.Healthy($"Outbox: {pending}"),
            < 10000 => HealthCheckResult.Degraded($"Outbox: {pending}"),
            _       => HealthCheckResult.Unhealthy($"Outbox: {pending}")
        };
    }
}
```

### 8.4 Aspire 集成

Aspire 13 自动把 `/health/live` 和 `/health/ready` 接入 Dashboard，并显示在服务地图上。

### 8.5 K8s Probe 配置

```yaml
livenessProbe:
  httpGet: { path: /health/live, port: 8080 }
  initialDelaySeconds: 30
  periodSeconds: 10
  failureThreshold: 3
readinessProbe:
  httpGet: { path: /health/ready, port: 8080 }
  initialDelaySeconds: 5
  periodSeconds: 5
  failureThreshold: 2
  successThreshold: 1
```

### 8.6 最佳实践

- ✅ **Liveness 检查极轻**——只验"我还活着"
- ✅ **Readiness 检查关键依赖**——DB / Cache / MQ
- ✅ **失败时返回详细 JSON**——包含每个 Check 的状态

### 8.7 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| Liveness 检查数据库 | DB 抖一下 Pod 全重启，雪崩 |
| Readiness 不检查关键依赖 | 流量打到不健康 Pod |
| HealthCheck 超时不设 | 整个 K8s probe 阻塞 |

---

## 9. 分布式事件总线对比

### 9.1 四大候选

| 维度 | MassTransit | CAP | Wolverine | Brighter |
|------|-------------|-----|-----------|----------|
| **许可** | Apache-2.0 | MIT | **MIT** | MIT |
| **In-process dispatch** | ✅ | ❌ | ✅ | ✅ |
| **外部消息** | ✅ | ✅ | ✅ | ✅ |
| **Outbox** | ✅ | ✅ | ✅ **（内建默认）** | ✅ |
| **Saga** | ✅ Automatonymous | ⚠️ 有限 | ✅ **（内建）** | ⚠️ 弱 |
| **Broker 支持** | Rabbit/Kafka/SQS/ASB | Rabbit/Kafka/RocketMQ | Rabbit/Kafka/SQS/ASB | Rabbit/Kafka/SNS/SQS |
| **性能** | 中 | 中 | **极高（30ns/调用）** | 中 |
| **学习曲线** | 中 | 低 | 中-高 | 中 |
| **DDDJNet 推荐** | ✅ 备选 | ✅ 备选 | ⭐ **首选** | ✅ 备选 |

### 9.2 Wolverine（DDDJNet 默认推荐）

```csharp
// 1. 命令（in-process 也能用，distribute 自动序列化）
public record CreateOrder(Guid CustomerId, decimal Amount) : ICommand<Order>;

// 2. Handler（约定式，无接口）
public static class CreateOrderHandler
{
    public static async Task<OrderCreated> Handle(
        CreateOrder cmd,
        IDocumentSession session,        // Marten 注入
        IMessageBus bus,                 // 级联事件
        CancellationToken ct)
    {
        var order = new Order(cmd.CustomerId, cmd.Amount);
        session.Store(order);
        await session.SaveChangesAsync(ct);   // Outbox 自动同事务写入
        return new OrderCreated(order.Id);    // 返回值 = 级联事件
    }
}

// 3. 端点
app.MapPost("/orders", async (CreateOrder cmd, IMessageBus bus) =>
{
    var evt = await bus.InvokeAsync<OrderCreated>(cmd);
    return Results.Created($"/orders/{evt.OrderId}");
});
```

### 9.3 MassTransit

```csharp
// 1. 注册
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderCreatedConsumer>();
    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host("rabbitmq", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.UseMessageRetry(r => r.Exponential(5));
        cfg.UseEntityFrameworkOutbox<MyDbContext>(o =>
        {
            o.UsePostgres();
        });
    });
});

// 2. Consumer
public class OrderCreatedConsumer : IConsumer<OrderCreated>
{
    public Task Consume(ConsumeContext<OrderCreated> ctx) => /* … */;
}
```

### 9.4 CAP

```csharp
// 适合国内 + RocketMQ 项目
builder.Services.AddCap(x =>
{
    x.UsePostgres(builder.Configuration.GetConnectionString("Default"));
    x.UseRabbitMQ(opt =>
    {
        opt.HostName = "rabbitmq";
    });
});

// 发布
ICapPublisher _cap;
await _cap.PublishAsync<OrderCreated>("order.created", evt);

// 订阅
[CapSubscribe("order.created")]
public class OrderCreatedHandler : ICapSubscribe
{
    public Task ConsumerAsync(OrderCreated evt) => /* … */;
}
```

### 9.5 Brighter

```csharp
// 1. 注册
builder.Services.AddBrighter()
    .UseExternalBus(new RabbitMqProducerRegistryFactory(/* … */))
    .UseOutboxSweeper();

// 2. Handler（pipeline 模式）
public class CreateOrderHandler : RequestHandler<CreateOrder>
{
    public override CreateOrder Handle(CreateOrder command) { /* … */ }
}
```

### 9.6 选型建议

- **首选 Wolverine**（MIT、性能、内建 Outbox/Saga、与 Marten 同源）
- **已有 MassTransit 项目** 继续用，迁移成本高
- **国内 + 阿里云** 选 CAP
- **Darker（Brighter 的 Query 端）** 适合严格的 CQRS 分离

---

## 10. Outbox 模式

### 10.1 为什么需要 Outbox

> "更新数据库 + 发消息"两步操作要么都成功、要么都失败，**不能拆开**。

```
❌ 直接 Publish（无 Outbox）：
   Update DB  ✓
   Publish MQ ✗ (网络抖动)
   → 业务方看到"下单成功"，但库存服务不知道

✅ 有 Outbox：
   Update DB + Insert Outbox  ✓ (同一事务)
   后台 Worker 从 Outbox 投递到 MQ
   → 天然 exactly-once 语义
```

### 10.2 流程图

```
┌──────────┐                  ┌──────────┐
│ 聚合方法  │  RaiseEvent()    │ Outbox   │
│ (领域)   ├─────────────────►│ Table    │
└──────────┘                  └────┬─────┘
                                   │
                          ┌────────▼─────────┐
                          │ OutboxProcessor  │
                          │ (Background)     │
                          │ 轮询 / CDC / PG  │
                          └────────┬─────────┘
                                   │ Publish
                                   ▼
                          ┌─────────────────┐
                          │ RabbitMQ/Kafka  │
                          └─────────────────┘
```

### 10.3 DDDJNet 内置 Outbox（Wolverine）

```csharp
// Wolverine 默认开启 Transactional Outbox
builder.Services.AddWolverine(opts =>
{
    opts.PersistMessagesWithPostgresql(
        builder.Configuration.GetConnectionString("Default")!);

    // 配置 Outbox 行为
    opts.Policies.OnAnyForeignMessage().Customize(
        new EnqueueOutboxOnCommit());
});
```

### 10.4 自定义 Outbox（Polling Publisher）

```csharp
// 1. 表结构
CREATE TABLE outbox_messages (
    id           UUID PRIMARY KEY,
    message_type VARCHAR(256) NOT NULL,
    payload      JSONB         NOT NULL,
    created_at   TIMESTAMPTZ   NOT NULL DEFAULT now(),
    processed_at TIMESTAMPTZ
);
CREATE INDEX idx_outbox_unprocessed
    ON outbox_messages (created_at) WHERE processed_at IS NULL;

// 2. 写入（在同一事务）
public class OutboxInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken ct = default)
    {
        var ctx = eventData.Context!;
        var outboxEvents = ctx.ChangeTracker.Entries<AggregateRoot<Guid>>()
            .SelectMany(e => e.Entity.DomainEvents)
            .OfType<IntegrationEvent>()
            .ToList();

        foreach (var evt in outboxEvents)
        {
            ctx.Set<OutboxMessage>().Add(new OutboxMessage
            {
                Id           = Guid.CreateVersion7(),
                MessageType  = evt.GetType().FullName!,
                Payload      = JsonSerializer.Serialize(evt),
                CreatedAt    = DateTime.UtcNow
            });
        }
        return await base.SavingChangesAsync(eventData, result, ct);
    }
}

// 3. 后台 Worker 投递
public class OutboxProcessor(IServiceProvider sp) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            using var scope = sp.CreateScope();
            var db     = scope.ServiceProvider.GetRequiredService<MyDbContext>();
            var bus    = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<OutboxProcessor>>();

            var pending = await db.OutboxMessages
                .Where(m => m.ProcessedAt == null)
                .OrderBy(m => m.CreatedAt)
                .Take(100)
                .ToListAsync(ct);

            foreach (var msg in pending)
            {
                try
                {
                    var type = Type.GetType(msg.MessageType)!;
                    var evt  = JsonSerializer.Deserialize(msg.Payload, type)!;
                    await bus.PublishAsync(evt, type, ct);

                    msg.ProcessedAt = DateTime.UtcNow;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Outbox 投递失败 {Id}", msg.Id);
                    // 重试 / 进死信
                }
            }
            await db.SaveChangesAsync(ct);
            await Task.Delay(TimeSpan.FromSeconds(1), ct);
        }
    }
}
```

### 10.5 增强方案：CDC（Change Data Capture）

| 方案 | 特点 |
|------|------|
| **Polling** | 简单，但有 1-5s 延迟 |
| **Postgres LISTEN/NOTIFY** | 实时，Postgres 原生 |
| **Debezium + Kafka Connect** | 专业级，毫秒延迟，但引入新组件 |
| **Wolverine 内建** | EF Core SaveChanges 后立即入队，最快 |

### 10.6 幂等性

> 消费端必须幂等：MQ 至少一次投递是常态。

```csharp
// 消费端用 Inbox 表去重
public class InboxMessage
{
    public Guid MessageId { get; set; }  // 消息自带 ID
    public DateTime ProcessedAt { get; set; }
}

public async Task Handle(OrderCreated evt, MyDbContext db, CancellationToken ct)
{
    if (await db.InboxMessages.AnyAsync(x => x.MessageId == evt.EventId, ct))
        return;  // 已处理

    db.InboxMessages.Add(new InboxMessage { MessageId = evt.EventId, ProcessedAt = DateTime.UtcNow });
    // 业务处理…
    await db.SaveChangesAsync(ct);
}
```

### 10.7 最佳实践

- ✅ **消息写入与业务写入同事务**——Outbox 唯一正确的姿势
- ✅ **消费端用 Inbox 去重**——不要假设 MQ 给你 exactly-once
- ✅ **监控 Outbox 积压**——> 1000 必须告警

### 10.8 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| 先发 MQ 再写 DB | DB 写失败，MQ 已发，幽灵订单 |
| 消费端不幂等 | 重复扣款、重复发货 |
| Outbox 没用索引 | 扫描全表，CPU 爆 |

---

## 11. Saga 模式

### 11.1 为什么需要 Saga

微服务没有分布式事务（下单 → 锁库存 → 扣券 → 失败回滚），用 Saga 把一组本地事务串起来。

```
┌──────────────────────── 订单创建 Saga ────────────────────────┐
│                                                                │
│  1. OrderingService.CreateOrder      → 本地事务：写订单         │
│  2. InventoryService.Reserve         → 本地事务：扣库存         │
│  3. CouponService.Claim              → 本地事务：扣券           │
│  4. PaymentService.Charge            → 本地事务：扣款           │
│                                                                │
│  任意一步失败 → 触发反向补偿：                                    │
│  Payment.Refund → Coupon.Return → Inventory.Release → Order.Cancel
└────────────────────────────────────────────────────────────────┘
```

### 11.2 Choreography vs Orchestration

```
┌─────────── Choreography（编排：去中心化）───────────┐
│                                                       │
│   OrderService ──publish──► OrderCreated              │
│       │                                               │
│       │  InventoryService 订阅，自动 Reserve          │
│       │  成功 →  publish InventoryReserved            │
│       │  失败 →  publish InventoryReservationFailed    │
│       │  OrderService 订阅，触发取消                   │
│                                                       │
│   优点：服务自治，无中心协调器                          │
│   缺点：流程分散在多个服务，难调试                      │
└───────────────────────────────────────────────────────┘

┌─────────── Orchestration（编制：中心化）─────────────┐
│                                                       │
│   OrderSaga（独立服务 / 状态机）                       │
│       │                                               │
│       ├──► 调 Inventory.Reserve                       │
│       │       成功 → 调 Coupon.Claim                   │
│       │       失败 → 触发补偿                           │
│       └──► 调 Payment.Charge                          │
│               成功 → Saga 完成                         │
│               失败 → 全链路补偿                        │
│                                                       │
│   优点：流程清晰、便于调试                              │
│   缺点：Saga 本身是中心点，要保证高可用                  │
└───────────────────────────────────────────────────────┘
```

### 11.3 Wolverine Saga 示例（Orchestration）

```csharp
// 1. 定义 Saga 状态
public class OrderSaga : Saga
{
    public Guid OrderId { get; set; }
    public string State { get; set; } = "Pending";
    public decimal Amount { get; set; }

    // 2. 启动：OrderCreated
    public void Start(OrderCreated evt)
    {
        OrderId = evt.OrderId;
        Amount  = evt.Amount;
        State   = "ReservingInventory";

        // 发送命令
        Send(new ReserveInventory(OrderId, evt.Items));
    }

    // 3. InventoryReserved → 扣券
    public void Handle(InventoryReserved evt)
    {
        State = "ClaimingCoupon";
        Send(new ClaimCoupon(OrderId));
    }

    // 4. CouponClaimed → 扣款
    public void Handle(CouponClaimed evt)
    {
        State = "ChargingPayment";
        Send(new ChargePayment(OrderId, Amount));
    }

    // 5. PaymentCharged → 完成
    public void Handle(PaymentCharged evt)
    {
        State = "Completed";
        MarkCompleted();
    }

    // 6. 任意失败 → 补偿
    public void Handle(InventoryReservationFailed evt)
    {
        State = "Compensating";
        Send(new CancelOrder(OrderId, "库存不足"));
        MarkCompleted();
    }
}

// 7. 注册
builder.Services.AddWolverine(opts =>
{
    opts.AddSaga<OrderSaga>()
        .UseEntityFrameworkCoreStore<MyDbContext>();   // 状态存 DB
});
```

### 11.4 MassTransit Saga（Automatonymous）

```csharp
public class OrderStateMachine : MassTransitStateMachine<OrderState>
{
    public State ReservingInventory { get; private set; }
    public State Completed { get; private set; }

    public Event<OrderCreated> OrderCreated { get; private set; }
    public Event<InventoryReserved> InventoryReserved { get; private set; }

    public OrderStateMachine()
    {
        InstanceState(x => x.CurrentState);

        Event(() => OrderCreated, e => e.CorrelateById(ctx => ctx.Message.OrderId));
        Event(() => InventoryReserved, e => e.CorrelateById(ctx => ctx.Message.OrderId));

        Initially(
            When(OrderCreated)
                .Then(ctx => /* … */)
                .TransitionTo(ReservingInventory)
                .Publish(ctx => new ReserveInventory(ctx.Message.OrderId, ctx.Message.Items)));

        During(ReservingInventory,
            When(InventoryReserved)
                .TransitionTo(Completed)
                .Finalize());
    }
}
```

### 11.5 最佳实践

- ✅ **补偿操作要幂等**——失败重试不能"多退"
- ✅ **Saga 状态必须持久化**——服务重启后能从断点继续
- ✅ **超时机制**——某个 Step 卡住 N 分钟后强制补偿

### 11.6 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| Saga 没有超时 | 某 Step 卡死，整条订单永远 Pending |
| 补偿操作不可逆 | 用户体验差（"已扣款但订单取消"） |
| 状态用内存保存 | 服务重启状态丢失 |
| Saga 调用 Saga | 死循环 |

---

## 12. CQRS + Event Sourcing

### 12.1 CQRS：读写分离

```
┌─────────────────── CQRS 模式 ───────────────────┐
│                                                    │
│  Command 写侧：                                    │
│  CreateOrderCommand → OrderHandler → WriteDB       │
│                       │                            │
│                       └─ publish ──► Integration  │
│                                       Event        │
│                                                    │
│  Query 读侧：                                       │
│  GetOrderByIdQuery → OrderQueryHandler → ReadDB    │
│                              (可以是不同库)          │
│                                                    │
│  读侧通过 Projection 从事件流异步构建                │
└────────────────────────────────────────────────────┘
```

### 12.2 Event Sourcing：事件即真相

```csharp
// 1. 事件
public record OrderPlaced(Guid OrderId, Guid CustomerId, decimal Amount, DateTime At);
public record OrderConfirmed(Guid OrderId, DateTime At);
public record OrderShipped(Guid OrderId, string TrackingNumber, DateTime At);

// 2. Marten 事件流
using var session = store.LightweightSession();
session.Events.StartStream(orderId,
    new OrderPlaced(orderId, customerId, amount, DateTime.UtcNow));

// 3. 加载并重放
var stream = await session.Events.FetchStreamAsync(orderId);
var events = stream.Select(e => e.Data).Cast<OrderEvent>();
var order  = Order.Replay(events);

// 4. 追加新事件
session.Events.Append(orderId, new OrderConfirmed(orderId, DateTime.UtcNow));
await session.SaveChangesAsync();
```

### 12.3 Marten 集成 DDDJNet

```csharp
// Program.cs
builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("Default")!);

    // 内联 Projection（事务内构建读模型）
    opts.Projections.Add<OrderProjection>(ProjectionLifecycle.Inline);

    // 异步 Projection（最终一致，性能更好）
    opts.Projections.Add<OrderSummaryProjection>(ProjectionLifecycle.Async);

    // 快照（每 100 个事件一次）
    opts.Projections.Add<OrderSnapshot>(ProjectionLifecycle.Inline, 100);
});
```

### 12.4 读模型投影（Projection）

```csharp
public class OrderProjection : SingleStreamProjection<OrderReadModel, Guid>
{
    public OrderReadModel Create(OrderPlaced e) => new()
    {
        OrderId    = e.OrderId,
        CustomerId = e.CustomerId,
        Amount     = e.Amount,
        Status     = "Placed"
    };

    public void Apply(OrderConfirmed e, OrderReadModel model) =>
        model.Status = "Confirmed";

    public void Apply(OrderShipped e, OrderReadModel model) =>
        model.Status = "Shipped";
}
```

### 12.5 KurrentDB（EventStoreDB）集成

```csharp
// Kurrent 适合超大规模 / 多语言生态
var settings = EventStoreClientSettings.Create("kurrentdb:2113");
var client   = new EventStoreClient(settings);

await client.AppendToStreamAsync($"order-{orderId}", StreamState.Any,
    new[] { new EventData(Uuid.NewUuid(), "OrderPlaced", jsonData) });

var stream = client.ReadStreamAsync(Direction.Forwards, $"order-{orderId}", FromStream.Start);
```

### 12.6 选型对比

| 维度 | Marten | KurrentDB |
|------|--------|-----------|
| 基础设施 | PostgreSQL | 自建 Kurrent 集群 |
| 学习曲线 | 低（复用 EF Core） | 中 |
| 许可 | **MIT** | BSL 1.1（部分商业） |
| 性能 | 极高 | 极高 |
| DDDJNet 推荐 | ⭐ **首选** | 备选（大规模） |

### 12.7 最佳实践

- ✅ **领域事件必填 OrderId / AggregateId / EventId / OccurredAt**——保证可追溯
- ✅ **事件 schema 不可变**——改了就是新事件类型（`OrderPlacedV2`）
- ✅ **定期快照**——聚合根事件超过 100 个就要快照

### 12.8 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| 事件里存整个聚合根 | 事件膨胀、序列化慢 |
| 改了老事件的 schema | 投影全部报错 |
| 没有任何快照 | 加载 10000 个事件慢到不可用 |
| Projection 与事件不同步 | 读模型数据丢失 |

---

## 13. 可观测性三件套（Prometheus + Grafana + Loki）

### 13.1 三件套定位

```
┌──────── Metrics（数值）───────┐  ┌────── Logs（文本）──────┐  ┌────── Traces（链路）──────┐
│ Prometheus 采集                │  │ Loki 采集                │  │ Tempo / Jaeger            │
│  - Counter / Gauge / Histogram │  │  - 结构化日志             │  │  - Span 树                │
│  - /metrics 端点               │  │  - TraceId 关联           │  │  - 跨服务追踪             │
└──────────┬────────────────────┘  └──────────┬──────────────┘  └──────────┬──────────────┘
           └─────────────────┬───────────────┘────────────────────┘
                             ▼
                       ┌──────────┐
                       │ Grafana  │  ← 统一面板 / 告警
                       └──────────┘
```

### 13.2 Prometheus 抓取配置

```yaml
# prometheus/prometheus.yml
global:
  scrape_interval: 15s

scrape_configs:
  - job_name: 'ordering-api'
    metrics_path: /metrics
    static_configs:
      - targets: ['ordering-api:8080']
  - job_name: 'inventory-api'
    static_configs:
      - targets: ['inventory-api:8080']
```

### 13.3 .NET 暴露 Metrics

```csharp
// 1. 业务指标
public static class DDDJNetMetrics
{
    public static readonly Counter<long> OrdersCreated =
        Meter.CreateCounter<long>("dddjnet_orders_created_total",
            "次", "创建的订单数");
    public static readonly Histogram<double> OrderAmount =
        Meter.CreateHistogram<double>("dddjnet_order_amount",
            "元", "订单金额分布",
            new HistogramConfiguration
            {
                Buckets = new[] { 10d, 50d, 100d, 500d, 1000d, 5000d, 10000d }
            });
    public static readonly UpDownCounter<int> OutboxPending =
        Meter.CreateUpDownCounter<int>("dddjnet_outbox_pending",
            "条", "Outbox 积压数");
}

// 2. Prometheus exporter
builder.Services.AddOpenTelemetry()
    .WithMetrics(m => m
        .AddMeter("DDDJNet.*")
        .AddPrometheusExporter());

// 3. 暴露端点
app.MapPrometheusScrapingEndpoint();
```

### 13.4 Loki 日志采集（PLG 栈）

```csharp
// Serilog → Loki
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("service", "ordering-api")
    .Enrich.WithProperty("env", ctx.HostingEnvironment.EnvironmentName)
    .WriteTo.Console()
    .WriteTo.GrafanaLoki("http://loki:3100",
        new LokiSinkOptions
        {
            Labels = new[] { "service", "env", "level" }
        }));
```

```yaml
# promtail 配置
server:
  http_listen_port: 9080
positions:
  filename: /tmp/positions.yaml
clients:
  - url: http://loki:3100/loki/api/v1/push
scrape_configs:
  - job_name: dddjnet
    static_configs:
      - targets: [localhost]
        labels:
          job: dddjnet
          __path__: /var/log/dddjnet/*.log
```

### 13.5 Grafana Dashboard

`docs/assets/grafana-dddjnet.json` 提供的面板：

- 🚦 **服务健康总览** — QPS / P99 延迟 / 错误率（RED 指标）
- 📊 **业务漏斗** — 订单创建 → 支付 → 完成转化
- 💰 **GMV 实时大屏** — 5min 滚动窗口 GMV
- 🛒 **库存水位预警** — 库存 < 阈值告警
- 🎟️ **优惠券核销率** — 领取 / 使用 / 过期
- 📨 **消息积压监控** — Outbox / RabbitMQ Queue Depth

### 13.6 告警规则

```yaml
# prometheus/alert.rules.yml
groups:
  - name: dddjnet.rules
    rules:
      - alert: HighErrorRate
        expr: |
          sum(rate(http_requests_total{status=~"5.."}[5m]))
            / sum(rate(http_requests_total[5m])) > 0.05
        for: 2m
        labels: { severity: critical }
        annotations:
          summary: "{{ $labels.service }} 错误率超过 5%"

      - alert: HighP99Latency
        expr: |
          histogram_quantile(0.99,
            sum(rate(http_request_duration_seconds_bucket[5m])) by (le, service)
          ) > 1
        for: 5m
        labels: { severity: warning }
        annotations:
          summary: "{{ $labels.service }} P99 超过 1s"

      - alert: OutboxBacklog
        expr: dddjnet_outbox_pending > 10000
        for: 5m
        labels: { severity: critical }
```

### 13.7 最佳实践

- ✅ **RED 指标**——每个服务至少暴露 Rate / Errors / Duration
- ✅ **USE 指标**——资源层面：CPU / Memory / Disk / Network
- ✅ **日志要带 TraceId**——能用 TraceId 关联到具体请求

### 13.8 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| 只装 Metrics 不装 Logs | 出问题查不到上下文 |
| 日志不打 TraceId | 几十万条日志根本搜不到 |
| 指标维度无限膨胀 | Prometheus 内存爆炸 |
| 不设告警 | 半夜打电话 |

---

## 14. Kubernetes 部署

### 14.1 整体目录

```
helm/
├── dddjnet-ordering/
│   ├── Chart.yaml
│   ├── values.yaml
│   ├── values-dev.yaml
│   ├── values-prod.yaml
│   └── templates/
│       ├── deployment.yaml
│       ├── service.yaml
│       ├── ingress.yaml
│       ├── hpa.yaml
│       ├── pdb.yaml
│       ├── serviceaccount.yaml
│       ├── configmap.yaml
│       └── secret.yaml
```

### 14.2 Dockerfile（多阶段 + Native AOT）

```dockerfile
# ── 阶段 1：构建 ──
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore src/DDDJNet.Ordering.Service
RUN dotnet publish src/DDDJNet.Ordering.Service -c Release -o /app/publish \
    /p:PublishAot=true /p:PublishTrimmed=true

# ── 阶段 2：运行时（distroless，仅 ~50MB）──
FROM mcr.microsoft.com/dotnet/runtime-deps:10.0-alpine
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
USER 1000
ENTRYPOINT ["./DDDJNet.Ordering.Service"]
```

| 镜像类型 | 体积 | 启动时间 |
|---------|------|---------|
| 普通 SDK 镜像 | ~280 MB | ~1.5s |
| 多阶段 ASP.NET 镜像 | ~120 MB | ~500ms |
| **Native AOT + Alpine** | **~45 MB** | **<100ms** |

### 14.3 Deployment 模板

```yaml
# helm/dddjnet-ordering/templates/deployment.yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ordering-api
  labels: { app: ordering-api }
spec:
  replicas: 3
  strategy:
    type: RollingUpdate
    rollingUpdate:
      maxSurge: 1
      maxUnavailable: 0
  selector:
    matchLabels: { app: ordering-api }
  template:
    metadata:
      labels: { app: ordering-api }
      annotations:
        prometheus.io/scrape: "true"
        prometheus.io/path: "/metrics"
        prometheus.io/port: "8080"
    spec:
      serviceAccountName: ordering-api
      securityContext:
        runAsNonRoot: true
        runAsUser: 1000
      containers:
        - name: ordering-api
          image: dddjnet/ordering-api:0.3.0
          imagePullPolicy: IfNotPresent
          ports:
            - name: http
              containerPort: 8080
          env:
            - name: ASPNETCORE_ENVIRONMENT
              value: {{ .Values.env }}
            - name: ConnectionStrings__Default
              valueFrom:
                secretKeyRef:
                  name: ordering-db
                  key: connection
          readinessProbe:
            httpGet: { path: /health/ready, port: http }
            initialDelaySeconds: 5
            periodSeconds: 5
          livenessProbe:
            httpGet: { path: /health/live, port: http }
            initialDelaySeconds: 30
            periodSeconds: 10
          resources:
            requests: { cpu: 100m, memory: 128Mi }
            limits:   { cpu: 500m, memory: 512Mi }
          securityContext:
            allowPrivilegeEscalation: false
            readOnlyRootFilesystem: true
            capabilities:
              drop: ["ALL"]
```

### 14.4 HPA（自动水平扩缩）

```yaml
# hpa.yaml
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata:
  name: ordering-api
spec:
  scaleTargetRef:
    apiVersion: apps/v1
    kind: Deployment
    name: ordering-api
  minReplicas: 2
  maxReplicas: 20
  metrics:
    - type: Resource
      resource:
        name: cpu
        target: { type: Utilization, averageUtilization: 70 }
    - type: Pods
      pods:
        metric:
          name: http_requests_per_second
        target: { type: AverageValue, averageValue: "1000" }
  behavior:
    scaleDown:
      stabilizationWindowSeconds: 300
    scaleUp:
      stabilizationWindowSeconds: 30
```

### 14.5 PodDisruptionBudget

```yaml
# pdb.yaml
apiVersion: policy/v1
kind: PodDisruptionBudget
metadata:
  name: ordering-api
spec:
  minAvailable: 2         # 至少 2 个 Pod 可用
  selector:
    matchLabels: { app: ordering-api }
```

### 14.6 Service + Ingress

```yaml
# service.yaml
apiVersion: v1
kind: Service
metadata: { name: ordering-api }
spec:
  selector: { app: ordering-api }
  ports: [{ port: 80, targetPort: 8080 }]

---
# ingress.yaml
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: ordering-api
  annotations:
    nginx.ingress.kubernetes.io/rate-limit: "100"
    cert-manager.io/cluster-issuer: "letsencrypt-prod"
spec:
  ingressClassName: nginx
  tls: [{ hosts: [api.dddjnet.com], secretName: api-tls }]
  rules:
    - host: api.dddjnet.com
      http:
        paths:
          - path: /api/orders
            pathType: Prefix
            backend:
              service: { name: ordering-api, port: { number: 80 } }
```

### 14.7 最佳实践

- ✅ **多副本 + 反亲和**——避免单节点故障打死所有 Pod
- ✅ **requests/limits 都设**——避免资源争抢
- ✅ **PDB 必填**——保证滚动升级时至少 N 个可用
- ✅ **镜像用 digest 而非 tag**——`image: foo@sha256:xxx` 防止 tag 被覆盖

### 14.8 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| 1 个 Pod 跑生产 | 单点故障 |
| 不设 PDB | 节点维护时全部 Pod 被驱逐 |
| 用 `latest` tag | 镜像覆盖，调试困难 |
| Liveness 探测依赖外部服务 | 外部抖一下 Pod 全重启 |

---

## 15. 服务网格（Istio / Linkerd）

### 15.1 什么是服务网格

把服务间通信（重试、熔断、加密、可观测）从应用代码下沉到 Sidecar Proxy：

```
┌──────────── Pod ─────────────┐
│  ┌─────────────────────────┐  │
│  │   ordering-api (App)    │  │
│  └────────────┬────────────┘  │
│               │ localhost     │
│  ┌────────────▼────────────┐  │
│  │   Envoy / Linkerd2-proxy │  │  ← Sidecar
│  └────────────┬────────────┘  │
└───────────────┼──────────────┘
                │ mTLS
┌───────────────▼──────────────┐
│  inventory-api Pod            │
│  ...                          │
└───────────────────────────────┘
```

### 15.2 Istio 关键能力

| 能力 | 实现 | 配置 |
|------|------|------|
| **mTLS 双向认证** | Sidecar 自动协商 | `PeerAuthentication` |
| **流量切分（金丝雀）** | VirtualService 权重 | `VirtualService.spec.http[].route[].weight` |
| **熔断** | DestinationRule 连接池 | `outlierDetection` |
| **重试** | VirtualService retry | `retries: { attempts: 3, retryOn: 5xx }` |
| **超时** | VirtualService timeout | `timeout: 10s` |
| **可观测性** | Kiali + Jaeger + Prometheus | Sidecar 自动上报 |

### 15.3 金丝雀发布示例

```yaml
# 95% 流量到 v1，5% 到 v2
apiVersion: networking.istio.io/v1beta1
kind: VirtualService
metadata: { name: ordering-api }
spec:
  hosts: [ordering-api]
  http:
    - match: [{ headers: { x-user-tier: { exact: vip } } }]
      route: [{ destination: { host: ordering-api, subset: v2 } }]
    - route:
        - destination: { host: ordering-api, subset: v1 }
          weight: 95
        - destination: { host: ordering-api, subset: v2 }
          weight: 5

---
apiVersion: networking.istio.io/v1beta1
kind: DestinationRule
metadata: { name: ordering-api }
spec:
  host: ordering-api
  subsets:
    - name: v1
      labels: { version: v1 }
    - name: v2
      labels: { version: v2 }
```

### 15.4 Linkerd（轻量备选）

- 代理基于 Rust（Linkerd2-proxy），资源占用比 Envoy 低
- 自动 mTLS、自动重试、自动可观测性
- 比 Istio 简单，运维成本低

```bash
# 安装
linkerd install | kubectl apply -f -

# 注入
linkerd inject deploy/ordering-api | kubectl apply -f -
```

### 15.5 最佳实践

- ✅ **网格只做"网络层"**——业务逻辑不要放 Sidecar
- ✅ **入口流量用网关**（Istio Gateway / Linkerd Ingress）——不要 Sidecar 暴露
- ✅ **可观测性比弹性重要**——先看监控，再加规则

### 15.6 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| 应用层 + Sidecar 都加熔断 | 双重熔断，调试困难 |
| Sidecar 资源限制不设 | 节点资源被吃光 |
| 所有服务都进网格 | Sidecar 资源 / CPU 浪费 |

---

## 16. 多环境部署

### 16.1 环境分层

```
┌────────── Dev（开发）──────────┐
│  - 单节点 K8s / docker-compose  │
│  - 共享基础设施（DB / Redis）    │
│  - 每次提交自动部署              │
│  - 数据可重置                   │
└────────────────────────────────┘
                │
┌────────── Staging（预发）──────┐
│  - 完整 K8s 集群                 │
│  - 独立基础设施                  │
│  - 用生产规模 1/3 流量验证       │
│  - 性能 / 压测                  │
└────────────────────────────────┘
                │
┌────────── Production（生产）───┐
│  - 多 AZ / 多 Region            │
│  - 完整 SLA                     │
│  - 严格变更窗口                  │
│  - 灰度 / 金丝雀                │
└────────────────────────────────┘
```

### 16.2 配置分离

```yaml
# helm/values-dev.yaml
env: dev
replicaCount: 1
resources:
  requests: { cpu: 50m,  memory: 64Mi }
  limits:   { cpu: 200m, memory: 256Mi }
logLevel: Debug
tracingSamplingRatio: 1.0
featureFlags:
  NewCheckoutFlow: true

---
# helm/values-prod.yaml
env: prod
replicaCount: 6
resources:
  requests: { cpu: 500m, memory: 512Mi }
  limits:   { cpu: 2000m, memory: 2Gi }
logLevel: Warning
tracingSamplingRatio: 0.1
featureFlags:
  NewCheckoutFlow: false    # 灰度未通过，先关
```

### 16.3 环境感知代码

```csharp
// 1. 通过环境变量切分
var env = builder.Environment.EnvironmentName;
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Tracing:SamplingRatio"] = env == "Production" ? "0.1" : "1.0"
});

// 2. K8s Downward API 注入
env:
  - name: POD_NAME
    valueFrom: { fieldRef: { fieldPath: metadata.name } }
  - name: POD_NAMESPACE
    valueFrom: { fieldRef: { fieldPath: metadata.namespace } }

// 3. 不要用 IsDevelopment() 写业务分支
// ❌
if (env.IsDevelopment()) { /* 跳过校验 */ }
// ✅
if (config.GetValue<bool>("Features:StrictValidation")) { /* 显式 Feature Flag */ }
```

### 16.4 数据库迁移策略

```
Dev     → 自动应用 Migration（CI 阶段）
Staging → 自动应用 Migration（部署阶段）
Prod    → 手动审批 + 双窗口（先发兼容代码，再发 Migration）
```

```bash
# Prod 流程
1. 部署 V1 兼容代码（允许新旧字段共存）
2. 等待所有 Pod 升级
3. 手动执行 Migration
4. 部署 V2 代码（删除旧字段）
```

### 16.5 最佳实践

- ✅ **配置即环境**——不同环境用不同 `values.yaml`
- ✅ **配置不写代码**——Feature Flag 走 LaunchDarkly / Unleash
- ✅ **数据隔离**——Dev / Staging 严禁用生产数据（脱敏也不行，最好用合成数据）

---

## 17. CI/CD（GitHub Actions + ArgoCD）

### 17.1 流水线总览

```
┌────────────────── CI（GitHub Actions）──────────────────┐
│                                                          │
│  PR 提交 → Build → Unit Test → Lint → Docker Build     │
│       └─► Integration Test (Aspire)                      │
│       └─► Security Scan (Trivy)                          │
│       └─► Push Image (GHCR)                              │
│       └─► Update Helm values (image tag)                 │
│                                                          │
└──────────────────────────────────────────────────────────┘
                          │
                          ▼
┌────────────────── CD（ArgoCD GitOps）────────────────────┐
│                                                          │
│  监听 helm/ 目录的 Git 变更                              │
│  同步状态到 K8s 集群                                     │
│  失败自动回滚                                            │
│  Preview Environment：每个 PR 一个独立环境              │
│                                                          │
└──────────────────────────────────────────────────────────┘
```

### 17.2 GitHub Actions：构建 + 测试

```yaml
# .github/workflows/ordering-ci.yml
name: Ordering CI
on:
  pull_request: { branches: [main] }
  push: { branches: [main] }

jobs:
  build-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'

      - name: Restore
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore -c Release

      - name: Unit Test
        run: dotnet test --no-build -c Release --logger trx --collect:"XPlat Code Coverage"

      - name: SonarCloud Scan
        uses: sonarsource/sonarcloud-github-action@v2
        env:
          SONAR_TOKEN: ${{ secrets.SONAR_TOKEN }}

  integration:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - name: Integration Test (Aspire)
        run: |
          dotnet test tests/DDDJNet.IntegrationTests \
            --filter Category=Integration \
            --logger "console;verbosity=detailed"
```

### 17.3 Docker 镜像构建

```yaml
  docker:
    needs: build-test
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    steps:
      - uses: actions/checkout@v4

      - uses: docker/setup-buildx-action@v3

      - uses: docker/login-action@v3
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}

      - name: Build & Push
        uses: docker/build-push-action@v5
        with:
          context: .
          file: src/DDDJNet.Ordering.Service/Dockerfile
          push: true
          tags: |
            ghcr.io/dddjnet/ordering-api:${{ github.sha }}
            ghcr.io/dddjnet/ordering-api:latest
          cache-from: type=gha
          cache-to: type=gha,mode=max
          provenance: true
```

### 17.4 Helm + ArgoCD

```bash
# 1. 镜像构建完，更新 helm values
- name: Update Helm Values
  run: |
    yq -i '.image.tag = "${{ github.sha }}"' helm/dddjnet-ordering/values.yaml
    git config user.name "github-actions[bot]"
    git commit -am "ci: bump ordering-api to ${{ github.sha }}"
    git push
```

```yaml
# argocd-app.yaml
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata:
  name: ordering-api
  namespace: argocd
spec:
  project: default
  source:
    repoURL: https://github.com/dddjnet/helm-charts
    targetRevision: HEAD
    path: helm/dddjnet-ordering
  destination:
    server: https://kubernetes.default.svc
    namespace: dddjnet
  syncPolicy:
    automated:
      prune: true
      selfHeal: true
    syncOptions:
      - CreateNamespace=false
    retry:
      limit: 3
      backoff:
        duration: 30s
        factor: 2
```

### 17.5 Preview Environment（每个 PR 独立环境）

```yaml
# 1. PR 提交时自动部署 Preview
preview-env:
  if: github.event_name == 'pull_request'
  runs-on: ubuntu-latest
  steps:
    - name: Deploy Preview
      run: |
        helm upgrade --install ordering-pr-${{ github.event.number }} \
          helm/dddjnet-ordering \
          --set image.tag=${{ github.sha }} \
          --set ingress.host=pr-${{ github.event.number }}.preview.dddjnet.com \
          --namespace preview-pr-${{ github.event.number }} \
          --create-namespace
    - name: Comment PR
      uses: marocchino/sticky-pull-request-comment@v2
      with:
        message: |
          🚀 Preview deployed: https://pr-${{ github.event.number }}.preview.dddjnet.com

# 2. PR 关闭时清理
cleanup-preview:
  if: github.event_name == 'pull_request' && github.event.action == 'closed'
  runs-on: ubuntu-latest
  steps:
    - run: |
        helm uninstall ordering-pr-${{ github.event.number }} \
          --namespace preview-pr-${{ github.event.number }}
```

### 17.6 最佳实践

- ✅ **CI 跑测试 + 镜像，CD 跑部署**——职责分离
- ✅ **GitOps 单一事实源**——集群状态由 Git 决定，不允许 `kubectl apply`
- ✅ **Preview Environment**——每个 PR 一个独立域名，加速评审

### 17.7 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| CI / CD 同一个 Job | 失败难定位、回滚困难 |
| 用 `kubectl apply` 部署 | 漂移、无法审计 |
| 镜像 tag 用 `latest` | 不知道跑的是哪个版本 |
| Migration 跟代码一起自动跑 | 字段没兼容就炸 |

---

## 18. 安全（JWT / OAuth2 / mTLS）

### 18.1 认证体系全景

```
┌────────────── 认证 / 授权分层 ──────────────┐
│                                              │
│  1. 客户端 → API Gateway                    │
│     - 携带：JWT / API Key / mTLS 证书       │
│     - Gateway 验证签名、有效期、aud          │
│                                              │
│  2. Gateway → 下游微服务                     │
│     - 透传：User Claims（X-User-Id 等）     │
│     - 下游用 Claims 做授权                   │
│                                              │
│  3. 微服务 ↔ 微服务                         │
│     - mTLS 双向认证（Service Mesh 自动）     │
│     - 或 Workload Identity（SPIFFE/SPIRE）   │
│                                              │
│  4. 用户权限                                │
│     - RBAC / ABAC / ReBAC（Ory Keto）       │
└──────────────────────────────────────────────┘
```

### 18.2 JWT 认证

```csharp
// 1. 注册
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.Authority = "https://identity.dddjnet.com";
        opt.Audience  = "dddjnet-api";
        opt.RequireHttpsMetadata = !builder.Environment.IsDevelopment();

        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ClockSkew                = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("orders:write", p => p.RequireClaim("scope", "orders.write"));
    opt.AddPolicy("admin",       p => p.RequireRole("admin"));
});

// 2. 控制器
[Authorize(Policy = "orders:write")]
[HttpPost]
public async Task<IActionResult> Create(CreateOrderRequest req) { /* … */ }
```

### 18.3 OAuth2 授权码流程

```
User → App → /authorize → Identity Server
                            │
                            ▼
                       /login + consent
                            │
                            ▼
                       /callback?code=xxx
                            │
                            ▼
App → /token (code + client_secret) → access_token + refresh_token
                            │
                            ▼
App → Authorization: Bearer access_token → API
```

```csharp
// Identity Server 用 OpenIddict / Duende / Keycloak
// DDDJNet 推荐用 Keycloak（开源、功能全）
```

### 18.4 API Key 认证（服务间 / 第三方）

```csharp
// 1. 自定义 Handler
public class ApiKeyAuthHandler : AuthenticationHandler<ApiKeySchemeOptions>
{
    public ApiKeyAuthHandler(IOptionsMonitor<ApiKeySchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Api-Key", out var key))
            return Task.FromResult(AuthenticateResult.NoResult());

        var apiKey = key.ToString();
        var keyInfo = apiKeyStore.Validate(apiKey);  // 查 DB
        if (keyInfo is null) return Task.FromResult(AuthenticateResult.Fail("Invalid key"));

        var claims = new[] {
            new Claim("client_id", keyInfo.ClientId),
            new Claim("scope",     keyInfo.Scope)
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(principal, Scheme.Name)));
    }
}

// 2. 注册
builder.Services.AddAuthentication()
    .AddScheme<ApiKeySchemeOptions, ApiKeyAuthHandler>("ApiKey", null);
```

### 18.5 mTLS（服务间双向认证）

```csharp
// 1. K8s Sidecar（Istio / Linkerd 自动）
// 2. 应用层（dotnet run --additionalprocs 等）
builder.WebHost.ConfigureKestrel(opt =>
{
    opt.ConfigureHttpsDefaults(h =>
    {
        h.ClientCertificateMode = ClientCertificateMode.RequireCertificate;
        h.ClientCertificateValidation = (cert, chain, errors) =>
            cert.Subject == "CN=ordering-api" && chain.HasAnyTrustedIssuer();
    });
});

// 3. 客户端
var handler = new HttpClientHandler();
handler.ClientCertificates.Add(new X509Certificate2("client.pfx", "password"));
```

### 18.6 Secrets 管理

```bash
# 1. 绝不在代码 / 配置里写明文
# 2. 用 K8s Secret + Sealed Secrets
kubectl create secret generic ordering-db \
  --from-literal=connection='Host=...' \
  --dry-run=client -o yaml | kubeseal -o yaml > sealed-secret.yaml

# 3. 或用 Vault / Azure Key Vault
```

```csharp
// .NET 集成 Vault
builder.Configuration.AddVault(options =>
{
    options.Address = "https://vault.dddjnet.com";
    options.Token   = builder.Configuration["Vault:Token"];
    options.MountPoint = "secret";
});
```

### 18.7 安全 Checklist

| 项 | 推荐 |
|---|------|
| HTTPS | 全站强制，HTTP → 301 |
| HSTS | `Strict-Transport-Security: max-age=31536000` |
| CSP | `Content-Security-Policy: default-src 'self'` |
| CORS | 白名单，不要 `*` |
| CSRF | SPA + JWT 天然免疫，传统 MVC 加 anti-forgery |
| Rate Limiting | 网关层 + 应用层双重 |
| SQL 注入 | 参数化查询 / EF Core |
| XSS | 输出编码 / React 自动转义 |
| 依赖漏洞 | `dotnet list package --vulnerable` + Dependabot |
| 镜像扫描 | Trivy / Snyk |
| 日志脱敏 | 不要打印密码 / 身份证 / 手机号 |

### 18.8 最佳实践

- ✅ **网关统一认证**——下游服务只做授权
- ✅ **短期 access_token + 长期 refresh_token**——泄露影响小
- ✅ **mTLS 服务间**——网络层加密，零应用代码改造
- ✅ **最小权限**——服务账号只给必要的 Scope

### 18.9 常见陷阱

| ❌ 反模式 | 💥 后果 |
|----------|--------|
| JWT 不验签 | 任何人伪造 token |
| 长期 access_token（30天） | 泄露后无法快速撤销 |
| 把密钥 commit 到 Git | 数据库密码泄露 |
| CORS `*` + credentials | CSRF 攻击 |
| 不用 mTLS | 内网抓包就能拿到数据 |

---

## 附录 A：DDDJNet 微服务 Checklist

上线前自检：

- [ ] **架构**：DDD 分层清晰，Bounded Context 明确
- [ ] **可观测性**：Metrics / Logs / Traces 全部接入
- [ ] **健康检查**：`/health/live` 与 `/health/ready` 分离
- [ ] **弹性**：所有 HttpClient 都有重试 + 熔断 + 超时
- [ ] **幂等**：所有写操作支持幂等键
- [ ] **Outbox**：消息写入与业务事务绑定
- [ ] **服务发现**：用逻辑名，不硬编码地址
- [ ] **配置中心**：敏感配置走 Secret / Vault
- [ ] **CI/CD**：自动化测试 + 镜像扫描 + GitOps
- [ ] **HPA / PDB**：至少 2 副本 + PodDisruptionBudget
- [ ] **安全**：JWT + HTTPS + mTLS + Rate Limiting
- [ ] **混沌演练**：至少跑过一次故障注入

---

## 附录 B：推荐阅读

- 📘 [《微服务设计》Sam Newman](https://samnewman.io/books/microservices/)
- 📘 [《生产微服务》Susan J. Fowler](https://www.oreilly.com/library/view/production-ready-microservices/9781491965962/)
- 📘 [《微服务架构设计模式》Chris Richardson](https://microservices.io/patterns/)
- 📘 [Microsoft .NET Microservices eBook（中文）](https://learn.microsoft.com/zh-cn/dotnet/architecture/microservices/)
- 📘 [.NET Aspire 官方文档](https://learn.microsoft.com/zh-cn/dotnet/aspire/)
- 📘 [Polly v8 文档](https://www.pollydocs.org/)
- 📘 [Wolverine 文档](https://wolverinefx.io/)
- 📘 [Marten 文档](https://martendb.io/)
- 📘 [OpenTelemetry .NET 文档](https://opentelemetry.io/docs/languages/dotnet/)

---

## 19. Wolverine Saga 实战

> Saga 模式解决"分布式长事务"问题。Wolverine 的 Saga 是 .NET 圈最优雅的之一。

### 19.1 什么是 Saga

```
经典场景: 下单流程
  1. 创建订单(本地事务)
  2. 扣库存(远程调用)
  3. 扣优惠券(远程调用)
  4. 发起支付(远程调用)
  
如果第 3 步失败,前面 1+2 已经成功 → 如何回滚?
❌ 用分布式事务(2PC) → 太重
✅ 用 Saga: 失败时执行"补偿"操作
   - 订单:取消
   - 库存:补回
```

### 19.2 Wolverine Saga 三种风格

```csharp
// 1. Local Saga(进程内)
public record PlaceOrderSaga : Saga
{
    // 状态
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public bool InventoryReserved { get; set; }
    public bool PaymentCaptured { get; set; }

    // Start
    public void Start(PlaceOrderCommand cmd)
    {
        OrderId = cmd.OrderId;
        Amount = cmd.Amount;
    }

    // Step 1: 扣库存
    public async Task ReserveInventory(IInventoryService inv, CancellationToken ct)
    {
        await inv.ReserveAsync(OrderId);
        InventoryReserved = true;
    }

    // Step 2: 支付
    public async Task CapturePayment(IPaymentService pay, CancellationToken ct)
    {
        await pay.CaptureAsync(OrderId, Amount);
        PaymentCaptured = true;
    }

    // 补偿(失败时)
    public async Task Compensate(
        IInventoryService inv,
        IPaymentService pay,
        CancellationToken ct)
    {
        if (InventoryReserved) await inv.ReleaseAsync(OrderId);
        if (PaymentCaptured)   await pay.RefundAsync(OrderId);
    }
}

// 2. 启动 Saga
await bus.InvokeAsync(new PlaceOrderSagaState
{
    Saga = new PlaceOrderSaga { ... }
});

// 3. 异常处理
public class PlaceOrderSagaHandler
{
    public void OnException(PlaceOrderSaga saga, Exception ex)
    {
        // 触发补偿
        saga.Compensate(...);
    }
}
```

### 19.3 与 MassTransit / CAP 对比

| 维度 | **Wolverine** ⭐ | MassTransit | CAP |
|------|-----------------|-------------|-----|
| **许可证** | MIT | Apache 2.0 | MIT |
| **Saga 风格** | 简单 Saga 类 + Handler | State Machine (Automatonymous) | 流程编排 + 补偿 |
| **学习曲线** | 🟢 平缓 | 🟡 中等 | 🟢 平缓 |
| **Outbox 内置** | ✅ | ✅ | ✅ |
| **MQ 后端** | RabbitMQ / Kafka / Pulsar | RabbitMQ / Azure SB / Kafka | RabbitMQ / Kafka / Redis |
| **AOT** | ✅ | ⚠️ | ⚠️ |
| **性能** | ⚡ 极快 | 🟢 快 | 🟢 快 |
| **DDDJNet 默认** | 🔧 可选 | 🔧 可选 | 🔧 可选 |

> **DDDJNet 的建议**：
> - **简单 Saga**（< 5 步）→ **Wolverine**（MIT + 性能最佳）
> - **复杂 Saga**（> 5 步 / 需要可视化）→ **MassTransit + Automatonymous**
> - **强 Dashboard + 已有 CAP** → **CAP**

### 19.4 OutboxProcessor 改造为 Saga

```csharp
// 1) 替换 Wolverine
using var host = Host.CreateDefaultBuilder()
    .UseWolverine(opts =>
    {
        opts.UseEntityFrameworkCoreTransactions();
        opts.PublishMessage<OrderPlacedIntegrationEvent>()
            .ToRabbitQueue("orders");
    })
    .Build();

// 2) 自研 Outbox 改造为 Wolverine Outbox
// - 移除 OutboxProcessor
// - 用 [Transactional] attribute
// - 自动开启 EF Outbox
```

---

## 20. 事件总线选型矩阵

### 20.1 MassTransit vs Wolverine vs CAP 全方位对比

| 维度 | MassTransit | **Wolverine** | CAP |
|------|-------------|---------------|-----|
| **理念** | "完整生态" | "极简 + 高性能" | "开箱即用 + Dashboard" |
| **许可证** | Apache 2.0 | **MIT** | MIT |
| **学习曲线** | 🟡 中等 | 🟡 中等 | 🟢 平缓 |
| **生态成熟度** | ⭐⭐⭐⭐⭐ | ⭐⭐⭐ | ⭐⭐⭐⭐ |
| **性能** | 🟢 | **⚡ 极快** | 🟢 |
| **Saga** | ✅ Automatonymous | ✅ Saga 类 | ✅ 流程 |
| **Dashboard** | ⚠️ 需 RabbitMQ Management | ✅ 内置 | ✅ **最完善** |
| **AOT** | ⚠️ | ✅ | ⚠️ |
| **DDDJNet 集成** | 🔧 | 🔧 可选默认 | 🔧 |

### 20.2 选型决策树

```
开始
  │
  ├─ 想要 Dashboard? 
  │   └─ 是 → CAP
  │   └─ 否 ↓
  │
  ├─ 关注 AOT / 性能?
  │   └─ 是 → Wolverine
  │   └─ 否 ↓
  │
  ├─ 已有 MassTransit 经验?
  │   └─ 是 → MassTransit
  │   └─ 否 → Wolverine
  │
  └─ 默认推荐 → DDDJNet 自研 Outbox（最轻量）
```

### 20.3 实战：渐进迁移到 Wolverine

```csharp
// Step 1: 保留 MediatR, 新功能用 Wolverine
// Step 2: 旧 Handler 转换（codemod + 人工）
// Step 3: 移除 MediatR
```

> 详细迁移工具见 `docs/TOOLS-MIGRATION.md`（计划中）。

---

## 21. Polly v8 ResiliencePipeline 完整示例

### 21.1 核心概念

```csharp
// Polly v8 = 策略组合
var pipeline = new ResiliencePipelineBuilder()
    .AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true,
        ShouldHandle = new PredicateBuilder().Handle<HttpRequestException>()
    })
    .AddCircuitBreaker(new CircuitBreakerStrategyOptions
    {
        FailureRatio = 0.5,
        MinimumThroughput = 10,
        SamplingDuration = TimeSpan.FromSeconds(30),
        BreakDuration = TimeSpan.FromSeconds(30)
    })
    .AddTimeout(TimeSpan.FromSeconds(10))
    .Build();
```

### 21.2 HttpClient 集成

```csharp
builder.Services.AddHttpClient("inventory", c =>
{
    c.BaseAddress = new("https://inventory.svc.cluster.local");
})
.AddStandardResilienceHandler()  // Polly v8 内置标准策略
.AddResilienceHandler("custom", b =>
{
    b.AddRetry(retry => retry.MaxRetryAttempts = 5);
});
```

### 21.3 自定义策略

```csharp
public static class PollyResilienceExtensions
{
    public static ResiliencePipeline GetInventoryPipeline()
    {
        return new ResiliencePipelineBuilder()
            .AddRetry(new()
            {
                MaxRetryAttempts = 3,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                ShouldHandle = new PredicateBuilder()
                    .Handle<HttpRequestException>()
                    .Handle<TimeoutRejectedException>()
            })
            .AddCircuitBreaker(new()
            {
                FailureRatio = 0.5,
                MinimumThroughput = 10,
                SamplingDuration = TimeSpan.FromSeconds(30),
                BreakDuration = TimeSpan.FromSeconds(30),
                ShouldHandle = new PredicateBuilder().Handle<Exception>()
            })
            .AddTimeout(TimeSpan.FromSeconds(5))
            .Build();
    }
}

// 使用
await pipeline.ExecuteAsync(async ct =>
{
    var resp = await httpClient.GetAsync("inventory/stock", ct);
    resp.EnsureSuccessStatusCode();
});
```

### 21.4 监控 Polly 指标

```csharp
// Polly v8 自动暴露 OTel 指标
// - resilience.retry.attempts
// - resilience.circuit_breaker.state_changes
// - resilience.timeout.count

// 在 Grafana 中查看
// sum(rate(resilience_retry_attempts_total[5m])) by (outcome)
```

---

## 22. 分布式追踪 OTLP 端到端

### 22.1 OTLP 协议

```
App ──OTLP/gRPC──► OTel Collector ──► Tempo / Jaeger / SigNoz
                                ──► Prometheus / VictoriaMetrics
                                ──► Loki / Elasticsearch
```

### 22.2 端到端配置

```csharp
// 1) 应用层 (ServiceDefaults)
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r
        .AddService("ordering-api", serviceVersion: "1.0.0")
        .AddAttributes(new[] {
            new KeyValuePair<string, object>("deployment.environment", "prod")
        }))
    .WithTracing(t => t
        .AddSource("DDDJNet.*")
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddEntityFrameworkCoreInstrumentation()
        .AddOtlpExporter(o =>
        {
            o.Endpoint = new Uri("http://otel-collector:4317");
            o.Protocol = OtlpExportProtocol.Grpc;
        }))
    .WithMetrics(m => m
        .AddMeter("DDDJNet.*")
        .AddOtlpExporter(o => o.Endpoint = new Uri("http://otel-collector:4317")));
```

### 22.3 OTel Collector 配置

```yaml
# otel-collector-config.yaml
receivers:
  otlp:
    protocols:
      grpc:
        endpoint: 0.0.0.0:4317
      http:
        endpoint: 0.0.0.0:4318

processors:
  batch:
    timeout: 5s
    send_batch_size: 1000
  memory_limiter:
    check_interval: 1s
    limit_percentage: 80
    spike_limit_percentage: 20
  resource:
    attributes:
      - key: deployment.environment
        from_attribute: env
        action: insert
  tail_sampling:
    decision_wait: 10s
    num_traces: 100000
    expected_new_traces_per_sec: 1000
    policies:
      - name: errors
        type: status_code
        status_code: { status_codes: [ERROR] }
      - name: slow
        type: latency
        latency: { threshold_ms: 1000 }

exporters:
  otlp/tempo:
    endpoint: tempo:4317
    tls: { insecure: true }
  prometheus:
    endpoint: 0.0.0.0:8889
  logging:
    verbosity: basic

service:
  pipelines:
    traces:
      receivers: [otlp]
      processors: [memory_limiter, batch, tail_sampling]
      exporters: [otlp/tempo]
    metrics:
      receivers: [otlp]
      processors: [memory_limiter, batch]
      exporters: [prometheus]
```

### 22.4 跨服务 Trace 传播

```csharp
// 1) 自动: HttpClient + W3C TraceContext
// OpenTelemetry SDK 默认注入 traceparent header

// 2) 手动: Outbox 消息带 CorrelationId
var msg = OutboxMessage.FromEvent(
    @event, payload,
    correlationId: Activity.Current?.TraceId.ToString());

// 3) 消费端: 恢复 Parent
using var activity = DDDJNetTelemetry.ActivitySource.StartActivity(
    "consume",
    ActivityKind.Consumer,
    parentContext: ActivityContext.Parse(msg.CorrelationId, null));
```

---

## 23. K8s 生产级 Helm Chart 完整字段

> DDDJNet 已经自带 helm chart（`helm/dddjnet-api/`），下面是生产级配置的完整字段说明。

### 23.1 Chart.yaml

```yaml
apiVersion: v2
name: dddjnet-ordering
description: DDDJNet Ordering Service
type: application
version: 1.0.0
appVersion: "1.0.0"
keywords:
  - dotnet
  - ddd
  - microservices
maintainers:
  - name: DDDJNet Team
    email: hello@dddjnet.com
dependencies:
  - name: postgresql
    version: 15.x.x
    repository: https://charts.bitnami.com/bitnami
    condition: postgresql.enabled
```

### 23.2 values.yaml（生产级）

```yaml
# 副本数
replicaCount: 3

image:
  repository: dddjnet/ordering-api
  tag: "1.0.0"
  pullPolicy: IfNotPresent

# 镜像拉取 Secret
imagePullSecrets:
  - name: dddjnet-registry

# 镜像安全
securityContext:
  runAsNonRoot: true
  runAsUser: 1001
  runAsGroup: 1001
  fsGroup: 1001
  allowPrivilegeEscalation: false
  readOnlyRootFilesystem: true
  capabilities:
    drop: [ALL]

# 资源限制
resources:
  requests:
    cpu: 500m
    memory: 512Mi
    ephemeral-storage: 1Gi
  limits:
    cpu: 2000m
    memory: 2Gi
    ephemeral-storage: 2Gi

# Pod 反亲和性（打散到不同节点）
affinity:
  podAntiAffinity:
    preferredDuringSchedulingIgnoredDuringExecution:
      - weight: 100
        podAffinityTerm:
          labelSelector:
            matchExpressions:
              - key: app
                operator: In
                values: [ordering-api]
          topologyKey: kubernetes.io/hostname

# 拓扑分布约束
topologySpreadConstraints:
  - maxSkew: 1
    topologyKey: topology.kubernetes.io/zone
    whenUnsatisfiable: DoNotSchedule
    labelSelector:
      matchLabels:
        app: ordering-api

# Pod 中断预算（K8s 升级时保留）
podDisruptionBudget:
  enabled: true
  minAvailable: 1

# 探针
livenessProbe:
  httpGet:
    path: /health/live
    port: http
  initialDelaySeconds: 30
  periodSeconds: 10
  timeoutSeconds: 3
  failureThreshold: 3

readinessProbe:
  httpGet:
    path: /health/ready
    port: http
  initialDelaySeconds: 5
  periodSeconds: 5
  timeoutSeconds: 3
  failureThreshold: 3

startupProbe:
  httpGet:
    path: /health/startup
    port: http
  initialDelaySeconds: 10
  periodSeconds: 5
  failureThreshold: 30  # 启动慢要给足时间

# Service
service:
  type: ClusterIP
  port: 80
  targetPort: 8080

# Ingress
ingress:
  enabled: true
  className: nginx
  annotations:
    cert-manager.io/cluster-issuer: letsencrypt-prod
    nginx.ingress.kubernetes.io/rate-limit: "100"
    nginx.ingress.kubernetes.io/ssl-redirect: "true"
  hosts:
    - host: api.dddjnet.com
      paths:
        - path: /ordering
          pathType: Prefix
  tls:
    - secretName: api-dddjnet-tls
      hosts: [api.dddjnet.com]

# HPA
autoscaling:
  enabled: true
  minReplicas: 3
  maxReplicas: 20
  targetCPUUtilizationPercentage: 70
  targetMemoryUtilizationPercentage: 80
  behavior:
    scaleDown:
      stabilizationWindowSeconds: 300
    scaleUp:
      stabilizationWindowSeconds: 30

# ServiceAccount
serviceAccount:
  create: true
  name: ordering-api
  annotations:
    iam.amazonaws.com/role: ordering-api-role

# 安全
podSecurityContext:
  fsGroup: 1001
  seccompProfile:
    type: RuntimeDefault

# 网络策略
networkPolicy:
  enabled: true
  policyTypes:
    - Ingress
    - Egress
  ingress:
    - from:
        - namespaceSelector:
            matchLabels:
              name: ingress
        - podSelector:
            matchLabels:
              app: gateway
      ports:
        - port: 8080
  egress:
    - to:
        - namespaceSelector: {}
      ports:
        - port: 5432  # PostgreSQL
        - port: 6379  # Redis
        - port: 5672  # RabbitMQ

# 环境变量
env:
  - name: ASPNETCORE_ENVIRONMENT
    value: Production
  - name: ASPNETCORE_URLS
    value: http://+:8080
  - name: DOTNET_gcHeapHardLimit
    value: "1500000000"  # 1.5GB
  - name: DOTNET_GCDynamicAdaptationMode
    value: "1"
  - name: OTEL_EXPORTER_OTLP_ENDPOINT
    value: http://otel-collector:4317
  - name: OTEL_TRACES_SAMPLER
    value: parentbased_traceidratio
  - name: OTEL_TRACES_SAMPLER_ARG
    value: "0.1"  # 10% 采样

envFrom:
  - secretRef:
      name: ordering-secrets
  - configMapRef:
      name: ordering-config

# 持久卷
persistence:
  enabled: true
  size: 10Gi
  storageClass: gp3
  accessModes: [ReadWriteOnce]

# Service Monitor (Prometheus)
serviceMonitor:
  enabled: true
  interval: 30s
  path: /metrics

# Pod Disruption Budget
podDisruptionBudget:
  enabled: true
  minAvailable: 1
```

### 23.3 Helm 部署命令

```bash
# 1) 渲染
helm template ordering ./helm/dddjnet-api \
  --values values-prod.yaml \
  --namespace dddjnet-prod

# 2) 干跑
helm install ordering ./helm/dddjnet-api \
  --values values-prod.yaml \
  --namespace dddjnet-prod \
  --dry-run --debug

# 3) 真正部署
helm install ordering ./helm/dddjnet-api \
  --values values-prod.yaml \
  --namespace dddjnet-prod \
  --create-namespace

# 4) 升级
helm upgrade ordering ./helm/dddjnet-api \
  --values values-prod.yaml \
  --namespace dddjnet-prod

# 5) 回滚
helm history ordering -n dddjnet-prod
helm rollback ordering 2 -n dddjnet-prod
```

---

## 24. GitOps / ArgoCD 部署

### 24.1 GitOps 是什么

```
开发者 push 代码
    │
    ▼
CI (GitHub Actions) 编译 + 测 + 推送镜像 + 更新 manifest 仓库
    │
    ▼
ArgoCD 监听 manifest 仓库变化 → 自动同步到 K8s
    │
    ▼
K8s 部署完成
```

**好处**：K8s 集群状态完全由 Git 决定，可回滚、可审计。

### 24.2 仓库结构

```
.
├── dddjnet-services/          # 应用代码
├── dddjnet-manifests/         # K8s manifest + Helm values（ArgoCD 监听这个）
│   ├── apps/
│   │   ├── ordering/
│   │   │   ├── values-dev.yaml
│   │   │   ├── values-staging.yaml
│   │   │   └── values-prod.yaml
│   │   └── inventory/
│   ├── argocd/
│   │   ├── appset.yaml
│   │   └── projects.yaml
│   └── secrets/               # 用 Sealed Secrets
└── dddjnet-terraform/         # 基础设施
```

### 24.3 ApplicationSet（多环境自动部署）

```yaml
# argocd/appset.yaml
apiVersion: argoproj.io/v1alpha1
kind: ApplicationSet
metadata:
  name: dddjnet-apps
  namespace: argocd
spec:
  template:
    metadata:
      name: 'ordering-{{env}}'
    spec:
      project: dddjnet
      source:
        repoURL: https://github.com/dddjnet/dddjnet-manifests
        targetRevision: HEAD
        path: apps/ordering
        helm:
          valueFiles:
            - values-{{env}}.yaml
      destination:
        server: https://kubernetes.default.svc
        namespace: 'dddjnet-{{env}}'
      syncPolicy:
        automated:
          prune: true
          selfHeal: true
        syncOptions:
          - CreateNamespace=true
  generators:
    - list:
        elements:
          - env: dev
            cluster: dev-cluster
          - env: staging
            cluster: staging-cluster
          - env: prod
            cluster: prod-cluster
```

### 24.4 CI 更新 manifest

```yaml
# .github/workflows/release.yaml
name: Release
on:
  push:
    tags: ['v*.*.*']

jobs:
  release:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - name: Build & Push Image
        run: |
          docker build -t dddjnet/ordering-api:${{ github.ref_name }} .
          docker push dddjnet/ordering-api:${{ github.ref_name }}

      - name: Update Helm Values
        run: |
          cd dddjnet-manifests
          yq -i '.image.tag = "${{ github.ref_name }}"' apps/ordering/values-prod.yaml
          git config user.name "github-actions"
          git config user.email "actions@github.com"
          git commit -am "chore: bump ordering-api to ${{ github.ref_name }}"
          git push
```

### 24.5 ArgoCD 通知

```yaml
# 通知到 Slack
apiVersion: v1
kind: ConfigMap
metadata:
  name: argocd-notifications-cm
  namespace: argocd
data:
  service.slack: |
    token: $slack-token
  trigger.sync-failed: |
    - when: app.status.syncResult.status == 'Failed'
      send: [app-sync-failed]
  template.app-sync-failed: |
    message: |
      ❌ Sync failed for {{.app.metadata.name}}
      Error: {{.app.status.syncResult.message}}
    slack:
      attachments: |
        [{
          "color": "danger",
          "fields": [
            {"title": "App", "value": "{{.app.metadata.name}}"},
            {"title": "Revision", "value": "{{.app.status.sync.revision}}"}
          ]
        }]
```

### 24.6 渐进式发布（Argo Rollouts）

```yaml
apiVersion: argoproj.io/v1alpha1
kind: Rollout
metadata:
  name: ordering-api
spec:
  replicas: 5
  strategy:
    canary:
      steps:
        - setWeight: 5      # 5% 流量
        - pause: { duration: 5m }
        - setWeight: 25
        - pause: { duration: 5m }
        - setWeight: 50
        - pause: { duration: 10m }
        - setWeight: 100
  selector:
    matchLabels:
      app: ordering-api
  template:
    metadata:
      labels:
        app: ordering-api
    spec:
      containers:
        - name: api
          image: dddjnet/ordering-api:1.0.0
```

---

## 25. YARP 2.3+ 完整示例

> YARP 2.3 在 2026 已经发布，DDDJNet 默认网关用 YARP。

### 25.1 完整配置

```json
// appsettings.json
{
  "ReverseProxy": {
    "Routes": {
      "ordering-route": {
        "ClusterId": "ordering-cluster",
        "Match": {
          "Path": "/api/v1/orders/{**catch-all}",
          "Headers": [{ "Name": "X-Api-Version", "Values": ["1", "1.0"] }]
        },
        "Transforms": [
          { "PathRemovePrefix": "/api/v1/orders" },
          { "RequestHeader": "X-Forwarded-For", "Set": "{RemoteIpAddress}" },
          { "RequestHeader": "X-Tenant-Id", "Set": "{Headers.X-Tenant-Id}" }
        ],
        "RateLimiterPolicy": "ordering-policy"
      }
    },
    "Clusters": {
      "ordering-cluster": {
        "Destinations": {
          "ordering-1": { "Address": "http://ordering-1.svc.cluster.local/" },
          "ordering-2": { "Address": "http://ordering-2.svc.cluster.local/" }
        },
        "HealthCheck": {
          "Active": {
            "Enabled": true,
            "Interval": "00:00:10",
            "Timeout": "00:00:05",
            "Path": "/health/live"
          }
        },
        "LoadBalancingPolicy": "PowerOfTwoChoices",
        "SessionAffinity": {
          "Enabled": true,
          "Policy": "Cookie"
        }
      }
    }
  }
}
```

### 25.2 代码配置（动态）

```csharp
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddDynamicConfig()  // 支持动态配置
    .AddRateLimiter(opt =>
    {
        opt.AddFixedWindowLimiter("ordering-policy", l => l
        {
            l.PermitLimit = 1000;
            l.Window = TimeSpan.FromMinutes(1);
        });
    });
```

### 25.3 进阶：GraphQL 聚合

```csharp
// 用 Hot Chocolate 在网关层聚合
public class OrderingGraphQLQuery
{
    public async Task<OrderDto> GetOrder(string id, [Service] IHttpClientFactory http)
    {
        // 调用 ordering + inventory + coupon，合并返回
        var order = await http.GetFromJsonAsync<OrderDto>($"ordering/{id}");
        var stock = await http.GetFromJsonAsync<StockDto>($"inventory/{order.ProductId}");
        return order with { Stock = stock };
    }
}
```

---

## 26. 微服务 Checklist（生产级）

### 26.1 上线前自检

#### 架构

- [ ] DDD 分层清晰，Bounded Context 明确
- [ ] 服务间用事件 + API，**不直接查 DB**
- [ ] 每个服务有独立数据库
- [ ] Outbox + Inbox 必做
- [ ] Saga 处理跨服务事务

#### 可观测性

- [ ] OTel + OTLP + Collector
- [ ] Trace 跨服务传播（traceparent）
- [ ] Metrics: RED（Rate / Error / Duration）
- [ ] Logs: 结构化 + 集中式
- [ ] 健康检查 /health/live + /health/ready 分离

#### 弹性

- [ ] HttpClient + ResiliencePipeline
- [ ] 重试 + 熔断 + 超时 + 限流
- [ ] 幂等键（Idempotency-Key）

#### 部署

- [ ] 镜像 Distroless + 非 root
- [ ] 镜像扫描（Trivy）CRITICAL = 0
- [ ] HPA + PDB
- [ ] NetworkPolicy
- [ ] mTLS 服务间
- [ ] Secrets 走 Vault / KMS
- [ ] GitOps 自动化部署

#### 监控

- [ ] Prometheus + Grafana
- [ ] SLO 仪表盘
- [ ] 告警（PagerDuty / 飞书）
- [ ] 混沌演练

#### 团队

- [ ] On-call 排班
- [ ] Runbook（故障处理手册）
- [ ] 定期故障复盘

---



<div align="center">

[⬅️ 返回 README](../README.md) · [🎯 最佳实践](./BEST-PRACTICES.md) · [🗺️ 路线图](./ROADMAP.md)

**微服务不是为了拆而拆，是为了"独立演进、独立伸缩、独立失败"。**

</div>
