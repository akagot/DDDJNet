# 🚦 DDDJNet 限流完全指南

> **保护你的服务不被流量冲垮——三档策略 + 动态配置 + OTel 联动。**

---

## 📑 目录

- [为什么需要限流](#为什么需要限流)
- [.NET 8+ 内置限流原语](#net-8-内置限流原语)
- [DDDJNet 三档默认策略](#dddjnet-三档默认策略)
- [动态配置](#动态配置)
- [分区限流(按 User/IP/Key)](#分区限流按-useripkey)
- [应用策略到端点](#应用策略到端点)
- [自定义拒绝响应](#自定义拒绝响应)
- [OpenTelemetry 关联](#opentelemetry-关联)
- [分布式限流(Redis)](#分布式限流-redis)
- [最佳实践清单](#最佳实践清单)
- [完整示例](#完整示例)

---

## 为什么需要限流?

> **限流不是"反用户",是"保服务"**。

没有限流的危害:
- 🔥 一个爬虫把 DB 打满,所有用户都进不来
- 🔥 一个客户端 bug 进入死循环,把 CPU 100%
- 🔥 营销活动瞬间峰值 100x,服务雪崩

**DDDJNet 提供 3 个内置策略 + 1 个可扩展框架**,覆盖 90% 场景。

---

## .NET 8+ 内置限流原语

`System.Threading.RateLimiting`(.NET 7+ 内置,8 完善):

| 算法 | 适用 | 特点 |
|------|------|------|
| **固定窗口** (`FixedWindow`) | 平滑流量 | 简单、可能边界突刺 |
| **滑动窗口** (`SlidingWindow`) | 精确控制 | 平滑,内存略高 |
| **令牌桶** (`TokenBucket`) | 允许突发 | 灵活,工业标准 |
| **并发** (`Concurrency`) | 保护下游 | "在飞请求数" |

**AspNetCore.RateLimiting** 把这些暴露为 Middleware,按 Policy 挂载。

---

## DDDJNet 三档默认策略

`src/DDDJNet.Api/Common/RateLimitingExtensions.cs`:

```csharp
public static class RateLimitingExtensions
{
    public const string GlobalPolicyName     = "global";
    public const string AnonymousPolicyName  = "anonymous";
    public const string WritePolicyName      = "write";

    public static IServiceCollection AddDDDJNetRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // 1. 全局:按用户/IP 令牌桶
            options.AddPolicy(GlobalPolicyName, httpContext =>
            {
                var key = httpContext.User.Identity?.Name
                    ?? httpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "anonymous";
                return RateLimitPartition.GetTokenBucketLimiter(key, _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = 100,                       // 桶容量
                    ReplenishmentPeriod = TimeSpan.FromSeconds(1),
                    TokensPerPeriod = 100,                  // 1 秒补 100 个
                    QueueLimit = 10,                        // 排队深度
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                });
            });

            // 2. 匿名用户更严(每 IP 20/min)
            options.AddPolicy(AnonymousPolicyName, httpContext =>
            {
                if (httpContext.User.Identity?.IsAuthenticated == true)
                    return RateLimitPartition.GetNoLimiter("authed");
                var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 20,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                });
            });

            // 3. 写接口(POST/PUT/DELETE):60/min
            options.AddPolicy(WritePolicyName, httpContext =>
            {
                var key = httpContext.User.Identity?.Name
                    ?? httpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "anonymous";
                return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 60,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                });
            });

            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.Headers["Retry-After"] = "60";
                await context.HttpContext.Response.WriteAsync("Too many requests. Please retry later.", ct);
            };
        });
        return services;
    }
}
```

### 策略对比

| 策略 | 算法 | 适用 | 默认配额 |
|------|------|------|----------|
| **Global** | 令牌桶 | 所有用户 | 100 req/s,可排队 10 |
| **Anonymous** | 固定窗口 | 未登录 IP | 20 req/min |
| **Write** | 固定窗口 | 写操作 | 60 req/min |

---

## 动态配置

把限流参数从 `appsettings.json` 读取,运行时可改:

```json
// appsettings.json
{
  "RateLimiting": {
    "Global": { "PermitsPerSecond": 100, "QueueLimit": 10 },
    "Anonymous": { "PermitLimit": 20, "WindowMinutes": 1 },
    "Write": { "PermitLimit": 60, "WindowMinutes": 1 }
  }
}
```

```csharp
public static IServiceCollection AddDDDJNetRateLimiting(
    this IServiceCollection services,
    IConfiguration config)
{
    var rl = config.GetSection("RateLimiting");
    var globalPermits = rl.GetValue<int>("Global:PermitsPerSecond", 100);
    var globalQueue = rl.GetValue<int>("Global:QueueLimit", 10);
    var anonPermits = rl.GetValue<int>("Anonymous:PermitLimit", 20);
    var writePermits = rl.GetValue<int>("Write:PermitLimit", 60);

    services.AddRateLimiter(options =>
    {
        options.AddPolicy(GlobalPolicyName, httpContext => /* 用 globalPermits/globalQueue */);
        // ...
    });
    return services;
}
```

### 热更新(IOptionsMonitor)

```csharp
options.AddPolicy(GlobalPolicyName, httpContext =>
{
    var opts = httpContext.RequestServices
        .GetRequiredService<IOptionsMonitor<RateLimitOptions>>()
        .CurrentValue;
    return RateLimitPartition.GetTokenBucketLimiter(key, _ => new TokenBucketRateLimiterOptions
    {
        TokenLimit = opts.Global.PermitsPerSecond,
        // ...
    });
});
```

> ⚠️ 注意:`RateLimitPartition.Get*Limiter` 工厂每次请求都会调用,所以"动态"是真正的"动态"。

---

## 分区限流(按 User/IP/Key)

`RateLimitPartition.Get*Limiter` 的第一个参数是"分区键"——**每个 key 独立计数**。

```csharp
// 按 user name
var key = httpContext.User.Identity?.Name ?? "anonymous";

// 按 IP(注意 X-Forwarded-For)
var key = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

// 按租户(多租户)
var key = httpContext.GetTenantId() ?? "default";

// 按 API Key
var key = httpContext.Request.Headers["X-Api-Key"].ToString();

// 按 endpoint
var key = $"{httpContext.Request.Method}:{httpContext.Request.Path}";

// 组合
var key = $"{tenantId}:{userId}:{endpoint}";
```

### 按角色分层

```csharp
options.AddPolicy("tiered", httpContext =>
{
    var role = httpContext.User.FindFirstValue(ClaimTypes.Role);
    var (permits, window) = role switch
    {
        "admin"  => (10_000, TimeSpan.FromMinutes(1)),
        "vip"    => (1_000, TimeSpan.FromMinutes(1)),
        "premium"=> (500,   TimeSpan.FromMinutes(1)),
        _        => (60,    TimeSpan.FromMinutes(1))
    };
    var key = httpContext.User.Identity?.Name ?? "anon";
    return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
    {
        PermitLimit = permits, Window = window, QueueLimit = 0
    });
});
```

---

## 应用策略到端点

### 启用中间件

```csharp
// Program.cs
app.UseRateLimiter();
```

### 端点级别

```csharp
// 用 DDDJNet 内置策略
app.MapPost("/api/v1/orders", CreateOrder)
   .RequireRateLimiting(RateLimitingExtensions.WritePolicyName);

app.MapGet("/api/v1/products", GetProducts)
   .RequireRateLimiting(RateLimitingExtensions.GlobalPolicyName);

app.MapGet("/api/v1/public/news", GetPublicNews)
   .RequireRateLimiting(RateLimitingExtensions.AnonymousPolicyName);
```

### 全局应用

```csharp
// 所有写接口自动限流
app.MapGroup("/api/v1")
   .RequireRateLimiting(RateLimitingExtensions.WritePolicyName)
   .MapPost("/orders", CreateOrder)
   .MapPut("/orders/{id}", UpdateOrder)
   .MapDelete("/orders/{id}", DeleteOrder);
```

### 自定义策略(行内)

```csharp
app.MapGet("/api/v1/search", Search)
   .RequireRateLimiting("search");

options.AddPolicy("search", httpContext =>
    RateLimitPartition.GetSlidingWindowLimiter(
        partitionKey: httpContext.User.Identity?.Name ?? "anon",
        factory: _ => new SlidingWindowRateLimiterOptions
        {
            PermitLimit = 30,
            Window = TimeSpan.FromMinutes(1),
            SegmentsPerWindow = 6, // 10 秒一个 segment
            QueueLimit = 5
        }));
```

---

## 自定义拒绝响应

默认返回 429 + "Too many requests"。**改成 ProblemDetails**:

```csharp
options.OnRejected = async (context, ct) =>
{
    var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var ra)
        ? (int)ra.TotalSeconds : 60;

    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
    context.HttpContext.Response.Headers["Retry-After"] = retryAfter.ToString();
    context.HttpContext.Response.ContentType = "application/problem+json; charset=utf-8";

    var body = new
    {
        type   = "https://docs.dddjnet.com/errors/rate_limited",
        title  = "rate_limited",
        status = 429,
        detail = "请求过于频繁,请稍后再试。",
        retryAfterSeconds = retryAfter
    };
    await context.HttpContext.Response.WriteAsJsonAsync(body, cancellationToken: ct);
};
```

---

## OpenTelemetry 关联

`AspNetCore.RateLimiting` 在 .NET 9+ 自动发出指标:

```
aspnetcore_rate_limiting_lease_queued_total
aspnetcore_rate_limiting_lease_failed_total
aspnetcore_rate_limiting_request_total{policy="global"}
```

Prometheus 查询:

```promql
# 限流命中率(被拒绝的比例)
sum(rate(aspnetcore_rate_limiting_lease_failed_total[5m]))
/
sum(rate(aspnetcore_rate_limiting_request_total[5m]))
```

### 自定义埋点

```csharp
options.OnRejected = (context, ct) =>
{
    var policy = context.HttpContext.GetEndpoint()?
        .Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName;
    Activity.Current?.SetTag("rate_limit.rejected", true);
    Activity.Current?.SetTag("rate_limit.policy", policy);
    return ValueTask.CompletedTask;
};
```

---

## 分布式限流(Redis)

.NET 内置限流是**进程内**的,多实例部署时**每个实例独立计数**。

要做"全局 1000 req/s"(10 个实例 × 100/s),需要分布式方案:

### 方案 1:`RedisRateLimiting` 包

```bash
dotnet add package RedisRateLimiting
```

```csharp
builder.Services.AddRedisRateLimiting(options =>
{
    options.ConnectionMultiplexerFactory = () =>
        ConnectionMultiplexer.Connect("localhost:6379");
    options.GlobalRateLimit = 1000;  // 全局 1000 req/s
});
```

### 方案 2:自实现(滑动窗口算法)

```csharp
public sealed class RedisSlidingWindow
{
    private readonly IConnectionMultiplexer _redis;
    public async Task<bool> TryAcquireAsync(string key, int permits, TimeSpan window)
    {
        var db = _redis.GetDatabase();
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var windowMs = (long)window.TotalMilliseconds;

        var batch = db.CreateBatch();
        var zremTask = batch.SortedSetRemoveRangeByScoreAsync(key, 0, now - windowMs);
        var zcountTask = batch.SortedSetLengthAsync(key, now - windowMs, now);
        var zaddTask = batch.SortedSetAddAsync(key, Guid.NewGuid().ToString(), now);
        var expireTask = batch.KeyExpireAsync(key, window);
        batch.Execute();

        await Task.WhenAll(zremTask, zcountTask, zaddTask, expireTask);
        return await zcountTask < permits;
    }
}
```

> 💡 DDDJNet 推荐:多实例小规模(< 50 实例)用进程内就够;大规模才需要 Redis。

---

## 最佳实践清单

### ✅ DO

1. **三层防护** = `RateLimiting` + `AspNetCore.RateLimiting` + 反向代理(Nginx/Envoy)
2. **限流策略**:`匿名更严 + 写接口更严 + 全局兜底`
3. **Retry-After 头** 一定要设置,告诉客户端等多久
4. **429 响应体用 ProblemDetails**(与其他错误一致)
5. **OpenTelemetry 埋点**(记录 policy、key、剩余配额)
6. **配额按"分区键"分桶**(user / ip / tenant / api key)
7. **配置外置**(appsettings + IOptionsMonitor)
8. **关键业务(支付/下单)单独限流**,比 Global 严 5-10 倍
9. **限流命中时记录 OTel Event**(便于排查)
10. **多实例部署时考虑分布式限流**

### ❌ DON'T

1. **不要在 GET 上挂"Write 限流"**——写策略比读严,会误伤
2. **不要给 health/metrics 限流**——会让 LB 健康检查失败
3. **不要 QueueLimit > TokenLimit**——会无限排队
4. **不要用魔法数字**(100、60、20 都要有命名常量)
5. **不要忘记 `UseRateLimiter` 中间件**(否则策略不生效)
6. **不要把限流逻辑写在 Handler 里**——应该在 Endpoint 层
7. **不要让限流成为"隐性 Bug"**——配置变更要发版就麻烦了

---

## 完整示例

### 场景:电商 API 完整限流

```csharp
// Program.cs
builder.Services.AddDDDJNetRateLimiting(builder.Configuration);

var app = builder.Build();
app.UseRateLimiter();

// 公开 API(匿名)
app.MapGet("/api/v1/public/banners", GetBanners)
   .RequireRateLimiting(RateLimitingExtensions.AnonymousPolicyName);

// 商品查询(全局)
app.MapGet("/api/v1/products", ListProducts)
   .RequireRateLimiting(RateLimitingExtensions.GlobalPolicyName);

app.MapGet("/api/v1/products/{id:guid}", GetProduct)
   .RequireRateLimiting(RateLimitingExtensions.GlobalPolicyName);

// 购物车/订单(写策略)
app.MapPost("/api/v1/orders", CreateOrder)
   .RequireRateLimiting(RateLimitingExtensions.WritePolicyName);

app.MapPut("/api/v1/orders/{id:guid}", UpdateOrder)
   .RequireRateLimiting(RateLimitingExtensions.WritePolicyName);

app.MapDelete("/api/v1/orders/{id:guid}", CancelOrder)
   .RequireRateLimiting(RateLimitingExtensions.WritePolicyName);

// 支付(更严:5/min)
app.MapPost("/api/v1/payments", CreatePayment)
   .RequireRateLimiting("payment");

// 健康检查 / 指标(不限流)
app.MapHealthChecks("/health/live");
app.MapMetrics(); // Prometheus
```

```json
// appsettings.json
{
  "RateLimiting": {
    "Global":     { "PermitsPerSecond": 200, "QueueLimit": 20 },
    "Anonymous":  { "PermitLimit": 30, "WindowMinutes": 1 },
    "Write":      { "PermitLimit": 60, "WindowMinutes": 1 },
    "Payment":    { "PermitLimit": 5,  "WindowMinutes": 1 }
  }
}
```

---

## 与其他保护机制组合

```
┌──────────────────────────────────────────────┐
│  Layer 0: 反向代理(Nginx/Envoy)              │  ← 全局粗粒度
│            └─ 10k QPS 限流,丢弃 80%          │
├──────────────────────────────────────────────┤
│  Layer 1: API 网关(YARP)                     │  ← 按路由限流
│            └─ /api/payments: 100 QPS         │
├──────────────────────────────────────────────┤
│  Layer 2: AspNetCore RateLimiting            │  ← 进程内细粒度
│            └─ Global / Anonymous / Write     │
├──────────────────────────────────────────────┤
│  Layer 3: Polly ResiliencePipeline           │  ← 外部调用保护
│            └─ Retry / CircuitBreaker / Timeout│
├──────────────────────────────────────────────┤
│  Layer 4: EF Core / Database                 │  ← 资源保护
│            └─ CommandTimeout / ConnectionPool│
└──────────────────────────────────────────────┘
```

---

## 相关文档

- [.NET RateLimiting 官方文档](https://learn.microsoft.com/aspnet/core/performance/rate-limit)
- [Polly 弹性管道](./PERFORMANCE.md#polly-弹性管道)
- [可观测性](./OBSERVABILITY.md)
- [安全最佳实践](./SECURITY.md)

---

**Made with ❤️ by DDDJNet Contributors**  
最后更新:2026-08-08
