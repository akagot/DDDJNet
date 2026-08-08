# 💾 DDDJNet 缓存策略完全指南

> **让每一次"读"都快如闪电——HybridCache + 智能失效,告别雪崩、击穿、穿透。**

---

## 📑 目录

- [为什么需要缓存?](#为什么需要缓存)
- [DDDJNet 缓存体系全景](#dddjnet-缓存体系全景)
- [L1 内存缓存 (IMemoryCache)](#l1-内存缓存-imemorycache)
- [L2 分布式缓存 (IDistributedCache + Redis)](#l2-分布式缓存-idistributedcache--redis)
- [HybridCache:微软官方 L1+L2 二级缓存](#hybridcache微软官方-l1l2-二级缓存)
- [OutputCache:端点级响应缓存(.NET 8+)](#outputcache端点级响应缓存-net-8)
- [端点级缓存过滤器](#端点级缓存过滤器)
- [缓存标签与智能失效](#缓存标签与智能失效)
- [防雪崩 / 击穿 / 穿透](#防雪崩--击穿--穿透)
- [OpenTelemetry 关联](#opentelemetry-关联)
- [最佳实践清单](#最佳实践清单)
- [完整示例](#完整示例)

---

## 为什么需要缓存?

一个 100 QPS 的查询,数据库耗时 50ms → **5 个并发连接**。  
加上缓存(命中 5ms)→ **0.5 个连接** → 同样的硬件,**QPS 提升 10 倍**。

但缓存也是"魔鬼":
- ❌ **雪崩**:同一时刻大量 key 过期,全部打到 DB
- ❌ **击穿**:热点 key 过期瞬间,并发请求"击穿"到 DB
- ❌ **穿透**:查询不存在的数据,缓存形同虚设
- ❌ **一致性**:缓存与 DB 数据不一致

**DDDJNet 的答案是**:用微软官方 `HybridCache` + `OutputCache` + **端点级缓存过滤器**,把"90% 的样板代码"消掉。

---

## DDDJNet 缓存体系全景

```
┌──────────────────────────────────────────────────────────┐
│  Client (浏览器/移动端)                                  │
└──────────────┬───────────────────────────────────────────┘
               │
               ▼
┌──────────────────────────────────────────────────────────┐
│  API Endpoint                                            │
│  ├── OutputCache (端点级响应缓存, .NET 8+ 内置)          │
│  ├── CachedEndpointFilter (按 HTTP method+path 缓存)     │
│  └── HybridCache (业务级 L1+L2 二级缓存)                │
│       ├── L1: 进程内存 (IMemoryCache, 5-30s TTL)         │
│       └── L2: Redis / Garnet (30s-数小时 TTL)           │
└──────────────┬───────────────────────────────────────────┘
               │
               ▼
┌──────────────────────────────────────────────────────────┐
│  Application Handler (MediatR)                           │
│  └── HybridCache.GetOrCreateAsync<T>(key, factory)       │
└──────────────┬───────────────────────────────────────────┘
               │
               ▼
┌──────────────────────────────────────────────────────────┐
│  EF Core / Database                                      │
└──────────────────────────────────────────────────────────┘
```

**策略**:
- **OutputCache**:整页 / 整端点响应,变化频率低(列表/详情/字典)
- **CachedEndpointFilter**:按 HTTP 签名生成 key,适合 Minimal API
- **HybridCache**:业务级任意对象,L1 + L2 透明

---

## L1 内存缓存 (IMemoryCache)

进程内缓存,**最快但不可共享**(多实例部署时各自一份)。

```csharp
using Microsoft.Extensions.Caching.Memory;

public sealed class GetProductHandler : IRequestHandler<GetProductQuery, Result<ProductDto>>
{
    private readonly IMemoryCache _cache;
    private readonly IProductRepository _repo;

    public GetProductHandler(IMemoryCache cache, IProductRepository repo)
    {
        _cache = cache;
        _repo = repo;
    }

    public async Task<Result<ProductDto>> Handle(GetProductQuery q, CancellationToken ct)
    {
        var key = $"product:{q.Id}";

        if (_cache.TryGetValue(key, out ProductDto? cached))
            return Result<ProductDto>.Success(cached!);

        var product = await _repo.GetByIdAsync(new ProductId(q.Id), ct);
        if (product is null)
            return Result<ProductDto>.Failure(new Error(ErrorType.NotFound, "product.not_found", "商品不存在。"));

        var dto = ProductMapper.ToDto(product);
        _cache.Set(key, dto, TimeSpan.FromMinutes(5)); // 5 分钟过期
        return Result<ProductDto>.Success(dto);
    }
}
```

### 优缺点

| 优点 | 缺点 |
|------|------|
| 零延迟(纳秒级) | 进程隔离,多实例不一致 |
| 零依赖 | 占用进程内存 |
| 简单直接 | 部署/重启会清空 |

> 💡 适合"几乎不变的数据"或"作为 L1 兜底"。

---

## L2 分布式缓存 (IDistributedCache + Redis)

跨进程共享,标准方案是 Redis。

### 启用 Redis

```csharp
// Program.cs
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis")
        ?? "localhost:6379";
    options.InstanceName = "DDDJNet:";
});
```

### 简单使用

```csharp
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

public sealed class GetConfigHandler : IRequestHandler<GetConfigQuery, Result<ConfigDto>>
{
    private readonly IDistributedCache _cache;
    private readonly IConfigRepository _repo;

    public GetConfigHandler(IDistributedCache cache, IConfigRepository repo)
    {
        _cache = cache;
        _repo = repo;
    }

    public async Task<Result<ConfigDto>> Handle(GetConfigQuery q, CancellationToken ct)
    {
        var key = $"config:{q.TenantId}:{q.Key}";
        var json = await _cache.GetStringAsync(key, ct);

        if (json is not null)
        {
            var cached = JsonSerializer.Deserialize<ConfigDto>(json);
            if (cached is not null)
                return Result<ConfigDto>.Success(cached);
        }

        var entity = await _repo.GetAsync(q.TenantId, q.Key, ct);
        if (entity is null)
            return Result<ConfigDto>.Failure("config.not_found", "配置不存在。");

        var dto = ConfigMapper.ToDto(entity);
        var serialized = JsonSerializer.Serialize(dto);
        await _cache.SetStringAsync(key, serialized, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
        }, ct);
        return Result<ConfigDto>.Success(dto);
    }
}
```

> ⚠️ 每次手写序列化/反序列化很啰嗦?**用 HybridCache,一步搞定**。

---

## HybridCache:微软官方 L1+L2 二级缓存

`.NET 9+` 内置的"统一 API"——**一次调用,L1 + L2 透明**。

### 启用

```bash
dotnet add package Microsoft.Extensions.Caching.Hybrid
```

```csharp
// Program.cs
builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(10),       // L2 过期时间
        LocalCacheExpiration = TimeSpan.FromSeconds(30) // L1 过期时间
    };
});
```

### 一行代码搞定

```csharp
using Microsoft.Extensions.Caching.Hybrid;

public sealed class GetProductHandler : IRequestHandler<GetProductQuery, Result<ProductDto>>
{
    private readonly HybridCache _cache;
    private readonly IProductRepository _repo;

    public GetProductHandler(HybridCache cache, IProductRepository repo)
    {
        _cache = cache;
        _repo = repo;
    }

    public async Task<Result<ProductDto>> Handle(GetProductQuery q, CancellationToken ct)
    {
        var key = $"product:{q.Id}";

        // ✅ L1 命中(进程内存)→ 5ns
        // ✅ L2 命中(Redis)→ 1ms
        // ❌ 都未命中 → 调 factory,异步回填 L1 + L2
        var dto = await _cache.GetOrCreateAsync<ProductDto?>(
            key,
            async ct2 =>
            {
                var product = await _repo.GetByIdAsync(new ProductId(q.Id), ct2);
                return product is null ? null : ProductMapper.ToDto(product);
            },
            cancellationToken: ct);

        if (dto is null)
            return Result<ProductDto>.Failure("product.not_found", "商品不存在。");

        return Result<ProductDto>.Success(dto);
    }
}
```

### 失效

```csharp
// 单个 key 失效
await _cache.RemoveAsync($"product:{productId}");

// 按 tag 批量失效(★ 杀手锏)
await _cache.RemoveByTagAsync("products");
```

**DDDJNet 推荐**:任何"读多写少"的数据,都用 `HybridCache`。

---

## OutputCache:端点级响应缓存(.NET 8+)

整页响应级缓存,**最快**——直接复用上次的 HTTP 响应,根本不走业务代码。

### 启用

```csharp
// Program.cs
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("ProductList", builder =>
        builder.Expire(TimeSpan.FromMinutes(5))
               .SetVaryByQuery("page", "size")            // 不同 query string 各自缓存
               .SetVaryByHeader("Accept-Language")        // 不同语言各自缓存
               .Tag("products"));                         // 支持标签失效
});
```

### 在端点上应用

```csharp
app.MapGet("/api/v1/products", GetProducts)
   .CacheOutput("ProductList"); // ← 整页缓存 5 分钟

// 或者行内配置
app.MapGet("/api/v1/products/{id:guid}", GetProductById)
   .CacheOutput(b => b.Expire(TimeSpan.FromMinutes(10)).SetVaryByRouteValue("id"));
```

### 失效

```csharp
// 在更新商品的 Handler 中
public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Result>
{
    private readonly IOutputCacheStore _store;

    public async Task<Result> Handle(UpdateProductCommand cmd, CancellationToken ct)
    {
        // ... 更新数据库
        await _store.EvictByTagAsync("products", ct); // ← 让所有 products 缓存失效
        return Result.Success();
    }
}
```

> ⚠️ OutputCache **会缓存整个 HTTP 响应**(含 headers),适合"GET 列表/详情",不适合"带用户上下文的请求"。

---

## 端点级缓存过滤器

DDDJNet 内置 `CachedEndpointFilter`,用 Endpoint Filter 形态做缓存。

`src/DDDJNet.Api/Common/CachedEndpointFilter.cs`:

```csharp
public sealed class CachedEndpointFilter(IMemoryCache cache) : IEndpointFilter
{
    private readonly IMemoryCache _cache = cache;
    private readonly TimeSpan _defaultTtl = TimeSpan.FromMinutes(5);

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var key = BuildKey(context);
        if (_cache.TryGetValue(key, out object? cached))
            return cached;

        var result = await next(context);
        if (result is not null)
            _cache.Set(key, result, _defaultTtl);
        return result;
    }

    private static string BuildKey(EndpointFilterInvocationContext context)
    {
        var method = context.HttpContext.Request.Method;
        var path = context.HttpContext.Request.Path;
        var query = context.HttpContext.Request.QueryString;
        return $"cached:{method}:{path}{query}";
    }
}
```

### 用法

```csharp
// 单端点
app.MapGet("/api/v1/dict/status", GetStatusDict)
   .AddEndpointFilter<CachedEndpointFilter>();

// 全局(慎用)
app.MapGroup("/api/v1/dict")
   .AddEndpointFilter<CachedEndpointFilter>()
   .MapGet("/status", GetStatusDict);
```

**升级版 `HybridCachedEndpointFilter`**:用 `HybridCache` 替代 `IMemoryCache`,自动获得 L1+L2:

```csharp
app.MapGet("/api/v1/products", GetProducts)
   .AddEndpointFilter<HybridCachedEndpointFilter>();
```

---

## 缓存标签与智能失效

**DDDJNet 推荐**用 **HybridCache 的 Tag 机制**:

```csharp
// 写入时打 tag
await _cache.GetOrCreateAsync(
    $"products:list:{category}",
    async ct => await _repo.ListAsync(category, ct),
    tags: new[] { "products", $"category:{category}" });
```

```csharp
// 更新商品时按 tag 失效
await _cache.RemoveByTagAsync("products");                  // 所有商品缓存
await _cache.RemoveByTagAsync($"category:{category}");     // 特定分类
```

**OutputCache 同样支持 Tag**:

```csharp
options.AddPolicy("ProductList", b => b.Tag("products"));
// 失效
await _store.EvictByTagAsync("products", ct);
```

---

## 防雪崩 / 击穿 / 穿透

| 风险 | 原因 | DDDJNet 解决方案 |
|------|------|------------------|
| **雪崩** | 大量 key 同时过期 | **TTL 加随机抖动**:`Expire = TimeSpan.FromMinutes(5) + Random(0, 30s)` |
| **击穿** | 热点 key 过期瞬间 | **HybridCache 内置 stampede 保护**(单飞模式,只一个请求去 DB) |
| **穿透** | 查询不存在的数据 | **负缓存**:把 `null` 也缓存,设较短 TTL |
| **一致性** | 缓存与 DB 不一致 | **失效而非更新**:写时 `RemoveByTag`,读时 `GetOrCreate` |

### 雪崩防护代码

```csharp
public static TimeSpan WithJitter(this TimeSpan baseTtl)
{
    var jitterSeconds = Random.Shared.Next(0, 30);
    return baseTtl + TimeSpan.FromSeconds(jitterSeconds);
}

options.DefaultEntryOptions = new HybridCacheEntryOptions
{
    Expiration = TimeSpan.FromMinutes(10).WithJitter(),         // L2
    LocalCacheExpiration = TimeSpan.FromSeconds(30).WithJitter() // L1
};
```

### 击穿防护(HybridCache 自带)

`HybridCache.GetOrCreateAsync` 内部用 `SemaphoreSlim` 实现"单飞":同一时刻多个并发请求,**只有一个会触发 factory**,其他等待结果。

### 穿透防护(负缓存)

```csharp
var dto = await _cache.GetOrCreateAsync<ProductDto?>(
    key,
    async ct =>
    {
        var product = await _repo.GetByIdAsync(new ProductId(q.Id), ct);
        return product is null ? null : ProductMapper.ToDto(product);
    },
    options: new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(2) // ← null 也缓存 2 分钟
    },
    cancellationToken: ct);

return dto is null
    ? Result<ProductDto>.Failure("product.not_found", "商品不存在。")
    : Result<ProductDto>.Success(dto);
```

---

## OpenTelemetry 关联

`HybridCache` 自动发出以下指标(可通过 OTel 收集):

```
cache.get           { cache.hit, cache.layer, cache.key }
cache.set           { cache.layer }
cache.remove        { cache.reason }
```

在 Grafana 中看:

```promql
# 缓存命中率
rate(cache_get_total{result="hit"}[5m]) / rate(cache_get_total[5m])
```

---

## 最佳实践清单

### ✅ DO

1. **首选 HybridCache**,而不是手写 IMemoryCache + IDistributedCache
2. **TTL 加随机抖动**(防雪崩)
3. **负缓存也设置短 TTL**(防穿透)
4. **写时失效而非更新**(RemoveByTag,不要 Set 新值)
5. **缓存 key 包含租户 ID**(多租户隔离):`$"product:{tenantId}:{productId}"`
6. **缓存 DTO/PO,而不是 Entity**(避免 EF 跟踪冲突)
7. **用 Tag 分类**(产品、订单、字典),便于批量失效
8. **OutputCache 用于"GET 整页响应"**,HybridCache 用于"业务对象"
9. **缓存用户级别数据要带 userId**(防串号)
10. **监控命中率**(小于 50% 就要调 TTL)

### ❌ DON'T

1. **不要缓存"几乎不变"的超大对象**(直接打到内存上限)
2. **不要在 Entity 上加 `[JsonIgnore]` 之外的所有字段**(缓存应该是 DTO)
3. **不要忘记 `IAsyncDisposable`**(HybridCache 内部已管理,但要注意 `await using`)
4. **不要把 `IStronglyTypedId` 直接序列化进缓存**(先转 DTO)
5. **不要在 GET 之外用 OutputCache**(POST/PUT/DELETE 没意义)
6. **不要让缓存的 key 包含敏感信息**(虽然 L1/L2 都加密,但 key 可见)

---

## 完整示例

### 场景:商品列表(分页 + 缓存 + 失效)

```csharp
// 1. Query
public sealed record ListProductsQuery(int Page, int Size) : IRequest<Result<PagedResult<ProductDto>>>;

// 2. Handler
public sealed class ListProductsHandler : IRequestHandler<ListProductsQuery, Result<PagedResult<ProductDto>>>
{
    private readonly HybridCache _cache;
    private readonly IProductRepository _repo;

    public ListProductsHandler(HybridCache cache, IProductRepository repo)
    {
        _cache = cache;
        _repo = repo;
    }

    public async Task<Result<PagedResult<ProductDto>>> Handle(ListProductsQuery q, CancellationToken ct)
    {
        var key = $"products:list:p{q.Page}:s{q.Size}";

        var result = await _cache.GetOrCreateAsync(
            key,
            async ct2 =>
            {
                var spec = new ProductListPagedSpec(q.Page, q.Size);
                var items = await _repo.ListAsync(spec, ct2);
                return new PagedResult<ProductDto>(
                    items.Select(ProductMapper.ToDto).ToList(),
                    await _repo.CountAsync(spec, ct2),
                    q.Page, q.Size);
            },
            tags: new[] { "products" },
            cancellationToken: ct);

        return Result<PagedResult<ProductDto>>.Success(result);
    }
}

// 3. 端点
app.MapGet("/api/v1/products", async (
    [AsParameters] ListProductsQuery q,
    ISender sender,
    CancellationToken ct) =>
{
    var result = await sender.Send(q, ct);
    return result.ToHttpResult();
}).CacheOutput(b => b.Expire(TimeSpan.FromMinutes(2)).SetVaryByQuery("page", "size").Tag("products"));

// 4. 失效(在更新商品时)
public class UpdateProductHandler
{
    public async Task<Result> Handle(UpdateProductCommand cmd, CancellationToken ct)
    {
        // ... 更新 DB
        await _cache.RemoveByTagAsync("products", ct);
        return Result.Success();
    }
}
```

---

## 决策树

```
我要缓存什么?
│
├── 整页 HTTP 响应(GET 列表/详情)
│   └── OutputCache (最快)
│
├── 业务对象(DTO/查询结果)
│   ├── 多实例部署? ──是──> HybridCache (L1+L2)
│   └── 单实例?      ──是──> IMemoryCache
│
└── 配置/字典(几乎不变)
    └── IMemoryCache (永久 + 文件监听失效)
```

---

## 相关文档

- [OutputCache 官方文档](https://learn.microsoft.com/aspnet/core/performance/caching/output)
- [HybridCache 官方文档](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid)
- [性能优化](./PERFORMANCE.md)
- [Redis 集成](./MICROSERVICES.md#redis-集成)

---

**Made with ❤️ by DDDJNet Contributors**  
最后更新:2026-08-08
