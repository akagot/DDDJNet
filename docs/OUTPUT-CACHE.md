# ⚡ DDDJNet OutputCache 完全指南

> **让整页 HTTP 响应"飞"起来——.NET 8+ 内置 OutputCache + 端点级细粒度控制,10x 性能提升的银弹。**

---

## 📑 目录

- [为什么需要 OutputCache?](#为什么需要-outputcache)
- [OutputCache vs HybridCache](#outputcache-vs-hybridcache)
- [.NET 8+ 内置 OutputCache 原语](#net-8-内置-outputcache-原语)
- [DDDJNet 推荐配置](#dddjnet-推荐配置)
- [Policy 详解](#policy-详解)
- [Vary 维度:精准控制缓存键](#vary-维度精准控制缓存键)
- [Tag 失效:一触即发的全局清空](#tag-失效一触即发的全局清空)
- [自定义存储后端](#自定义存储后端)
- [鉴权 / 多租户场景](#鉴权--多租户场景)
- [OpenTelemetry 关联](#opentelemetry-关联)
- [最佳实践清单](#最佳实践清单)
- [完整示例](#完整示例)
- [常见陷阱](#常见陷阱)

---

## 为什么需要 OutputCache?

普通的 `HybridCache` 缓存**业务对象**,但**序列化 + 反序列化**仍要耗时。
OutputCache 缓存**整个 HTTP 响应**(状态码 + headers + body),**直接复用,零业务代码**。

```
传统链路 (100ms):
GET /api/products
  → ASP.NET 路由 (1ms)
  → 端点过滤器 (1ms)
  → MediatR 派发 (1ms)
  → Handler (50ms) ← DB 查询
  → Result 转换 (1ms)
  → JSON 序列化 (5ms)
  → 网络传输 (40ms)

OutputCache 命中 (3ms):
GET /api/products
  → ASP.NET 路由 (1ms)
  → OutputCache 拦截 ✓
  → 直接返回缓存响应 (2ms)
```

**收益**:99% 的列表 / 详情页响应时间从 100ms 降到 3ms,**QPS 提升 30 倍**。

---

## OutputCache vs HybridCache

| 维度 | OutputCache | HybridCache |
|------|-------------|-------------|
| **缓存对象** | 整个 HTTP 响应 | 任意业务对象 |
| **存储** | `IOutputCacheStore` (默认进程内) | `IDistributedCache` (默认 Redis) |
| **粒度** | 端点 / Policy | 任意 key |
| **Vary 维度** | Query / Header / Route / Cookie | 自己构造 key |
| **Tag 失效** | ✅ `EvictByTagAsync` | ✅ `RemoveByTagAsync` |
| **适用** | GET 整页响应 | 业务对象复用 |
| **AOT 友好** | ✅ | ✅ |
| **典型场景** | 商品列表 / 详情 / 字典 | 单条记录 / 复杂查询结果 |

> 💡 DDDJNet 组合拳:`OutputCache` 兜住"GET 整页",`HybridCache` 兜住"业务对象"。

---

## .NET 8+ 内置 OutputCache 原语

### 启用

```bash
# 不需要额外包,.NET 8+ SDK 自带
dotnet add package Microsoft.AspNetCore.OutputCaching
```

```csharp
// Program.cs
builder.Services.AddOutputCache(options =>
{
    // 全局默认 Policy
    options.AddBasePolicy(builder => builder.Expire(TimeSpan.FromSeconds(60)));
    
    // 命名 Policy(可复用)
    options.AddPolicy("ProductList", builder =>
        builder.Expire(TimeSpan.FromMinutes(5))
               .SetVaryByQuery("page", "size"));
});

var app = builder.Build();
app.UseOutputCache(); // ⚠️ 必须在 UseRouting 之后、MapXxx 之前
```

### 端点应用

```csharp
// 用命名 Policy
app.MapGet("/api/v1/products", ListProducts)
   .CacheOutput("ProductList");

// 行内 Policy
app.MapGet("/api/v1/products/{id:guid}", GetProduct)
   .CacheOutput(b => b.Expire(TimeSpan.FromMinutes(10))
                       .SetVaryByRouteValue("id"));
```

---

## DDDJNet 推荐配置

`src/DDDJNet.Api/Common/OutputCacheConfiguration.cs`:

```csharp
public static class OutputCacheConfiguration
{
    public const string ProductListPolicy = "ProductList";
    public const string ProductDetailPolicy = "ProductDetail";
    public const string DictionaryPolicy = "Dictionary";

    public static IServiceCollection AddDDDJNetOutputCaching(this IServiceCollection services)
    {
        services.AddOutputCache(options =>
        {
            // 1. 商品列表:5 分钟,按 page/size 区分
            options.AddPolicy(ProductListPolicy, b => b
                .Expire(TimeSpan.FromMinutes(5))
                .SetVaryByQuery("page", "size")
                .SetVaryByHeader("Accept-Language")
                .Tag("products"));

            // 2. 商品详情:10 分钟,按 id 区分
            options.AddPolicy(ProductDetailPolicy, b => b
                .Expire(TimeSpan.FromMinutes(10))
                .SetVaryByRouteValue("id")
                .Tag("products"));

            // 3. 字典(状态/地区/类目):1 小时,基本不变
            options.AddPolicy(DictionaryPolicy, b => b
                .Expire(TimeSpan.FromHours(1))
                .SetVaryByQuery("type")
                .Tag("dictionaries"));

            // 全局默认
            options.AddBasePolicy(b => b.Expire(TimeSpan.FromSeconds(30)));
        });
        return services;
    }
}
```

---

## Policy 详解

### `Expire` — 过期时间

```csharp
b.Expire(TimeSpan.FromMinutes(5));        // 绝对过期
b.Expire(TimeSpan.FromMinutes(5).WithJitter()); // 加抖动防雪崩
```

### `SetVaryByQuery` — 按 Query 参数区分

```csharp
b.SetVaryByQuery("page", "size");
// /api/products?page=1&size=20 → cache A
// /api/products?page=2&size=20 → cache B
// /api/products?page=1&size=50 → cache C
```

### `SetVaryByHeader` — 按 Header 区分

```csharp
b.SetVaryByHeader("Accept-Language");
// Accept-Language: zh-CN → cache A
// Accept-Language: en-US → cache B
```

### `SetVaryByRouteValue` — 按路由参数区分

```csharp
b.SetVaryByRouteValue("id");
// /api/products/123 → cache A
// /api/products/456 → cache B
```

### `SetVaryByValue` — 按自定义 key 区分

```csharp
b.SetVaryByValue("tenantId", httpContext => httpContext.GetTenantId() ?? "default");
```

### `Tag` — 失效分组

```csharp
b.Tag("products");  // 多个 tag 用逗号分隔
```

### `VaryByHost` — 按域名(多租户场景)

```csharp
b.VaryByHost(); // 不同 host 各自缓存
```

### `AllowCacheLookup` / `AllowCacheStorage` — 细粒度控制

```csharp
b.AddPolicy<MyCustomPolicy>(); // 自定义 Policy
```

---

## Vary 维度:精准控制缓存键

`OutputCache` 自动构造的缓存键 = **HTTP Method + Path + Vary 维度**。

```csharp
app.MapGet("/api/v1/products", ListProducts)
   .CacheOutput(b => b
       .Expire(TimeSpan.FromMinutes(5))
       .SetVaryByQuery("page", "size", "category")
       .SetVaryByHeader("Accept-Language", "X-Tenant-Id")
       .SetVaryByRouteValue()  // 全路由参数
       .SetVaryByValue("userRole", ctx => ctx.User.FindFirstValue(ClaimTypes.Role) ?? "anon")
       .Tag("products"));
```

**生成的缓存键示例**:
```
GET:/api/v1/products
  ?page=1&size=20&category=electronics
  Accept-Language=zh-CN
  X-Tenant-Id=tenant-123
  userRole=vip
  → key: "out:GET:/api/v1/products:p1:s20:c1:zh-CN:t1:vip"
```

---

## Tag 失效:一触即发的全局清空

### 在端点上挂 tag

```csharp
options.AddPolicy("ProductList", b => b
    .Expire(TimeSpan.FromMinutes(5))
    .Tag("products", "category-electronics"));
```

### 在写操作中失效

```csharp
public sealed class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Result>
{
    private readonly IOutputCacheStore _cache;
    private readonly IProductRepository _repo;

    public UpdateProductHandler(IOutputCacheStore cache, IProductRepository repo)
    {
        _cache = cache;
        _repo = repo;
    }

    public async Task<Result> Handle(UpdateProductCommand cmd, CancellationToken ct)
    {
        await _repo.UpdateAsync(cmd, ct);

        // 让所有 products 相关缓存失效
        await _cache.EvictByTagAsync("products", ct);

        return Result.Success();
    }
}
```

### 多个 tag

```csharp
await _cache.EvictByTagAsync("products", ct);
await _cache.EvictByTagAsync("category-electronics", ct);
```

---

## 自定义存储后端

默认是**进程内**(`MemoryOutputCacheStore`),多实例部署时缓存各自一份。
生产环境推荐 **Redis / SQL Server / NCache**。

### Redis 存储(官方支持)

```bash
dotnet add package Microsoft.AspNetCore.OutputCaching.StackExchangeRedis
```

```csharp
builder.Services.AddStackExchangeRedisCache(opts =>
{
    opts.Configuration = "localhost:6379";
});
builder.Services.AddOutputCache()
    .AddStackExchangeRedisOutputCache(opts =>
    {
        opts.ConnectionMultiplexerFactory = () =>
            ConnectionMultiplexer.Connect("localhost:6379");
    });
```

### 自实现存储(教学示例)

```csharp
public sealed class MyCustomCacheStore : IOutputCacheStore
{
    private readonly IMemoryCache _cache;
    public MyCustomCacheStore(IMemoryCache cache) => _cache = cache;

    public async ValueTask<byte[]?> GetAsync(string key, CancellationToken ct)
    {
        return await Task.FromResult(_cache.Get<byte[]>(key));
    }

    public async ValueTask SetAsync(string key, byte[] value, string[]? tags, TimeSpan validFor, CancellationToken ct)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = validFor
        };
        _cache.Set(key, value, options);
        await Task.CompletedTask;
    }

    public async ValueTask EvictByTagAsync(string tag, CancellationToken ct)
    {
        // 自实现 tag 索引...
        await Task.CompletedTask;
    }
}
```

---

## 鉴权 / 多租户场景

### 场景 1:登录用户独立缓存

```csharp
options.AddPolicy("UserProfile", b => b
    .Expire(TimeSpan.FromMinutes(5))
    .SetVaryByValue("userId", ctx => ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anon"));
```

### 场景 2:多租户

```csharp
options.AddPolicy("TenantProducts", b => b
    .Expire(TimeSpan.FromMinutes(5))
    .SetVaryByHeader("X-Tenant-Id")
    .Tag("products"));
```

### 场景 3:不缓存 POST/PUT/DELETE

`OutputCache` **默认不缓存非 GET 请求**,但可以显式禁用:

```csharp
app.MapPost("/api/v1/orders", CreateOrder)
   .CacheOutput(b => b.NoCache()); // ← 显式声明
```

### 场景 4:登录后跳过缓存

```csharp
options.AddPolicy("UserScoped", b => b
    .Expire(TimeSpan.FromMinutes(5))
    .AddPolicy<SkipIfAuthenticatedPolicy>()); // 自定义
```

---

## OpenTelemetry 关联

.NET 8+ OutputCache 自动发出指标:

```
aspnetcore_output_cache_requests{policy="ProductList",result="hit"}
aspnetcore_output_cache_requests{policy="ProductList",result="miss"}
aspnetcore_output_cache_store_size_bytes
```

### Prometheus 查询

```promql
# 缓存命中率
sum(rate(aspnetcore_output_cache_requests{result="hit"}[5m]))
/
sum(rate(aspnetcore_output_cache_requests[5m]))

# 各 Policy 命中率
sum by (policy) (rate(aspnetcore_output_cache_requests{result="hit"}[5m]))
/
sum by (policy) (rate(aspnetcore_output_cache_requests[5m]))
```

### Grafana 面板建议

- 📊 命中率(全站 / 各 Policy)
- 📊 平均响应时间(命中 vs 未命中)
- 📊 缓存条目数 / 字节数
- 📊 失效频率(EvictByTag 调用次数)

---

## 最佳实践清单

### ✅ DO

1. **GET 列表 / 详情才用 OutputCache**(其他 HTTP method 没必要)
2. **配置多个命名 Policy**,按场景精细化
3. **必须用 Tag**,否则失效困难
4. **按 Tenant / User / Language Vary**(否则串号)
5. **TTL 加随机抖动**(防雪崩)
6. **响应头加 `X-Cache: HIT|MISS`**(便于排错)
7. **多实例部署用 Redis 存储**(共享缓存)
8. **监控命中率**,< 50% 要调 Policy
9. **写操作同时 `EvictByTag`**,保证一致性
10. **结合 HybridCache 一起用**(OutputCache 兜页,HybridCache 兜对象)

### ❌ DON'T

1. **不要在响应中混入用户私有数据**(除非 VaryBy User)
2. **不要缓存 `Set-Cookie` 头**(会重复 set)
3. **不要缓存 5xx 响应**(会刷很久的错误)
4. **不要忘记 `UseOutputCache` 中间件**
5. **不要让 `Expire` 长于"业务真实变化周期"**(否则用户看到旧数据)
6. **不要对 WebSocket / SSE 用 OutputCache**
7. **不要缓存分页 + 实时排序的列表**(会导致数据错乱)
8. **不要在 Header 里设 `Cache-Control: no-store` 的端点上用 OutputCache**

---

## 完整示例

### 场景 1:商品列表(分页 + 缓存 + 失效)

```csharp
// 1. Policy
options.AddPolicy("ProductList", b => b
    .Expire(TimeSpan.FromMinutes(5).WithJitter())
    .SetVaryByQuery("page", "size", "category")
    .SetVaryByHeader("Accept-Language")
    .Tag("products"));

// 2. 端点
app.MapGet("/api/v1/products", async (
    [AsParameters] ListProductsQuery q,
    ISender sender,
    HttpContext http,
    CancellationToken ct) =>
{
    var result = await sender.Send(q, ct);

    // 可选:显式标记命中/未命中
    http.Response.Headers["X-Cache"] =
        http.Response.Headers.ContainsKey("X-OutputCache") ? "HIT" : "MISS";

    return result.ToHttpResult();
}).CacheOutput("ProductList");

// 3. 失效(在更新商品时)
public sealed class UpdateProductHandler
{
    public async Task<Result> Handle(UpdateProductCommand cmd, CancellationToken ct)
    {
        await _repo.UpdateAsync(cmd, ct);
        await _cache.EvictByTagAsync("products", ct); // ← 一键全清
        return Result.Success();
    }
}
```

### 场景 2:字典(几乎不变,长缓存)

```csharp
// 1. Policy
options.AddPolicy("Dictionary", b => b
    .Expire(TimeSpan.FromHours(1).WithJitter())
    .SetVaryByQuery("type")
    .Tag("dictionaries"));

// 2. 端点
app.MapGet("/api/v1/dict/{type}", GetDict)
   .CacheOutput("Dictionary");

// 3. 字典更新(极少触发)
await _cache.EvictByTagAsync("dictionaries", ct);
```

### 场景 3:多租户 SaaS

```csharp
// 1. Policy
options.AddPolicy("TenantProducts", b => b
    .Expire(TimeSpan.FromMinutes(5))
    .SetVaryByHeader("X-Tenant-Id")
    .Tag("products"));

// 2. 端点
app.MapGet("/api/v1/products", ListProducts)
   .CacheOutput("TenantProducts");
```

---

## 常见陷阱

### 陷阱 1:缓存了"用户上下文"导致串号

```csharp
// ❌ 反例:没 Vary User,所有用户共享缓存
app.MapGet("/api/v1/me/profile", GetMyProfile)
   .CacheOutput(b => b.Expire(TimeSpan.FromMinutes(5)));
// 用户 A 看到用户 B 的资料!

// ✅ 正例:显式 Vary UserId
app.MapGet("/api/v1/me/profile", GetMyProfile)
   .CacheOutput(b => b
       .Expire(TimeSpan.FromMinutes(5))
       .SetVaryByValue("userId", ctx => ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anon"));
```

### 陷阱 2:Tag 没配,失效失败

```csharp
// ❌ 反例:UpdateProduct 时清不掉
options.AddPolicy("ProductList", b => b.Expire(TimeSpan.FromMinutes(5))); // 没 Tag
await _cache.EvictByTagAsync("products", ct); // ← 找不到任何匹配,啥也没清

// ✅ 正例:Policy 加 Tag
options.AddPolicy("ProductList", b => b.Expire(TimeSpan.FromMinutes(5)).Tag("products"));
```

### 陷阱 3:忘了 `UseOutputCache`

```csharp
// ❌ 反例:中间件没挂,Policy 不生效
var app = builder.Build();
app.MapGet("/api/v1/products", ...).CacheOutput("ProductList");

// ✅ 正例
var app = builder.Build();
app.UseOutputCache(); // ← 必须有
app.MapGet("/api/v1/products", ...).CacheOutput("ProductList");
```

### 陷阱 4:缓存 5xx 错误

```csharp
// ❌ 反例:500 也会被缓存,服务恢复后用户拿到的还是 500
app.MapGet("/api/v1/products", ...).CacheOutput("ProductList");

// ✅ 正例:用 NoCache 或在中间件层排除
app.MapGet("/api/v1/products", ...)
   .CacheOutput(b => b
       .Expire(TimeSpan.FromMinutes(5))
       .AddPolicy<ExcludeErrorsPolicy>());

// 或全局中间件
public sealed class ExcludeErrorsPolicy : IOutputCachePolicy
{
    public ValueTask<bool> IsRequestCacheable(...) =>
        ValueTask.FromResult(/* 检查 status */);
    // ...
}
```

### 陷阱 5:进程内缓存多实例不一致

```csharp
// ❌ 反例:10 个实例,各自缓存,各 5 分钟 → 同一接口最多有 10 个不同版本的响应
services.AddOutputCache(); // 默认 InMemory

// ✅ 正例:用 Redis 共享
services.AddOutputCache()
    .AddStackExchangeRedisOutputCache(opts => { ... });
```

---

## 与其他保护机制组合

```
┌──────────────────────────────────────────────┐
│  Layer 0: 反向代理 (Nginx/Envoy/CDN)         │  ← 整页缓存,跨用户
│            └─ Cache-Control: public, max-age │
├──────────────────────────────────────────────┤
│  Layer 1: OutputCache                       │  ← 端点级响应缓存
│            └─ 整页响应,可按 User/Tenant 变  │
├──────────────────────────────────────────────┤
│  Layer 2: HybridCache                       │  ← 业务对象缓存
│            └─ DTO/PO,跨 Handler 共享        │
├──────────────────────────────────────────────┤
│  Layer 3: RateLimiting                       │  ← 流量限制
│            └─ 防雪崩/防爬虫                  │
├──────────────────────────────────────────────┤
│  Layer 4: Polly ResiliencePipeline          │  ← 外部调用保护
│            └─ Retry/CB/Timeout              │
└──────────────────────────────────────────────┘
```

---

## 决策树

```
我要缓存什么?
│
├── 整页 HTTP 响应 (GET 列表/详情/字典)
│   ├── 多用户共享? ──是──> OutputCache (无 Vary)
│   ├── 按用户隔离? ──是──> OutputCache (VaryByUser)
│   ├── 按租户隔离? ──是──> OutputCache (VaryByHeader X-Tenant-Id)
│   └── 按语言隔离? ──是──> OutputCache (VaryByHeader Accept-Language)
│
├── 业务对象 (DTO/复杂查询)
│   ├── 多实例部署? ──是──> HybridCache (L1+L2)
│   └── 单实例?      ──是──> IMemoryCache
│
└── 配置/字典 (几乎不变)
    └── OutputCache (1 小时 TTL + Tag 失效)
```

---

## 相关文档

- [OutputCache 官方文档](https://learn.microsoft.com/aspnet/core/performance/caching/output)
- [缓存策略全解](./CACHING.md)
- [混合缓存 HybridCache](./CACHING.md#hybridcache微软官方-l1l2-二级缓存)
- [性能优化](./PERFORMANCE.md)
- [可观测性](./OBSERVABILITY.md)

---

**Made with ❤️ by DDDJNet Contributors**
最后更新:2026-08-08
