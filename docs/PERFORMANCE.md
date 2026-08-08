# ⚡ DDDJNet 性能优化指南

> 性能不是事后优化,而是**一开始就要养成的习惯**。

## 性能优化的"4 个 90%"

| 优化类型 | 收益占比 | 难度 |
|----------|----------|------|
| 减少不必要的工作(查询/序列化/分配) | 90% | 低 |
| 并行 / 异步 / 批处理 | 9% | 中 |
| 算法 / 数据结构升级 | 0.9% | 高 |
| 底层调优(JIT / GC / 内核) | 0.09% | 极高 |

> **结论**:先找"不必要的工作"再谈其他。

## 1️⃣ 启动 / 冷启动

- ✅ 启用 `PublishReadyToRun`(R2R),启动提速 30-50%
- ✅ 静态初始化延后(Lazy / DI 作用域)
- ✅ 关闭开发期 OTel exporter:`OTEL_TRACES_EXPORTER=none`
- ⭐ NativeAOT(适合 CLI / 短生命周期 Worker,冷启动 < 100ms)

## 2️⃣ 吞吐量 / 分配

- ✅ `Span<T>` / `ReadOnlySpan<T>`(C# 14 隐式 Span)
- ✅ 避免 LINQ 热路径装箱:`Where().Select().ToList()` → 显式 `for` + `ArrayPool`
- ✅ 字符串拼接用 `string.Create` / `StringBuilder` 池
- ✅ 静态 lambda(`static (state, token) => ...`)避免闭包
- ✅ HttpClient + `AddStandardResilienceHandler`

## 3️⃣ GC 与内存

- ✅ Server GC(默认)
- ✅ 容器内 `DOTNET_gcHeapHardLimit = 容器内存 × 0.75` 防 OOM
- ✅ `ObjectPool<T>` / `ArrayPool<T>.Shared`
- ✅ `DOTNET_GCDynamicAdaptationMode=1`(.NET 8+)
- 🔍 抓 dump:`dotnet-gcdump` / `dotnet-monitor`

## 4️⃣ 数据库

- ✅ 批量更新用 `ExecuteUpdate` / `ExecuteDelete`(EF Core 7+)
- ✅ JSON 列部分更新而非全列写入
- ✅ 投影到 DTO:`db.Orders.Select(o => new OrderDto(...))` 而非 `Include + Map`
- ✅ 只读查询 `AsNoTrackingWithIdentityResolution()`
- ✅ 热点查询用 Compiled Model:`OnConfiguring + UseModel`
- ✅ PgBouncer(transaction 模式)管连接池

## 5️⃣ JSON 序列化

- ✅ 源生成器:`[JsonSerializable]` + `JsonSerializerContext`(AOT 友好,提速 2-5x)
- ✅ 命名策略统一:`PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase`
- ✅ 大集合用 `IAsyncEnumerable<T>` 流式返回
- ❌ 避免 `Newtonsoft.Json`(除非强依赖)

## 6️⃣ HTTP / Kestrel

- ✅ 启用 HTTP/2、HTTP/3
- ✅ Kestrel 限制:`MaxConcurrentConnections`、`MaxRequestBodySize`
- ✅ Response Compression: Brotli 优先
- ✅ `AddOutputCaching()`(.NET 8+)减少重复计算

## 7️⃣ 并发

- ✅ `System.Threading.Channels` 做生产者-消费者
- ✅ `Task.WhenAll` 并行 IO
- ✅ `System.Threading.Lock`(.NET 9+ 全新锁原语,比 `object` 安全)
- ❌ 避免 `lock(string)` / `lock(typeof(T))` / `lock(this)`

## 8️⃣ 缓存策略

| 层 | 工具 | 适用场景 |
|----|------|----------|
| 内存 | `IMemoryCache` | 单实例、读多写少 |
| 分布式 | `IDistributedCache` + Redis | 多实例、跨进程 |
| HTTP | `AddOutputCaching()` | 公共只读 API |
| 边缘 | CDN(Cloudflare / Akamai) | 静态资源 + 公网 API |

> **缓存三原则**:① 不缓存"已经很快"的;② 设置 TTL;③ 缓存 key 必带版本/租户。

## 9️⃣ 异步编程

- ✅ 异步全链路(`async/await` 通到底)
- ❌ 不要 `.Result` / `.Wait()`(死锁风险)
- ✅ `CancellationToken` 透传
- ✅ `ConfigureAwait(false)`(库代码)

## 🔟 AOT 友好代码

如果打算用 NativeAOT:

- ❌ 反射:`Activator.CreateInstance`、`Type.GetMethod`、`Assembly.Load`
- ❌ 动态加载:`Assembly.LoadFrom`、`Assembly.LoadFile`
- ❌ 反射式序列化(Newtonsoft.Json、AutoMapper 反射)
- ✅ 源生成:`System.Text.Json` 源生成、Mapperly、Mediator Source Generator
- ✅ 静态分析:`dotnet publish -c Release /p:PublishAot=true`
- ✅ 跑警告分析:`<IsTrimmable>true</IsTrimmable>`

## 📊 基准测试(Benchmark)

```bash
# 安装 BenchmarkDotnet
dotnet add package BenchmarkDotNet

# 写一个基准
[MemoryDiagnoser]
public class OrderBench
{
    [Benchmark]
    public Order PlaceOrder() => Order.Place(...);
}

// 跑
dotnet run -c Release --project benchmarks/
```

## 🧪 性能测试(负载)

```bash
# NBomber(.NET 友好)
var scenario = Scenario.Create("order_place", async context =>
{
    await httpClient.PostAsJsonAsync("/api/v1/orders", payload);
    return Response.Ok();
});
NBomberRunner.RegisterScenario(scenario).Run();
```

## 写在最后

> **过早优化是万恶之源** —— Donald Knuth
> **该优化时不优化也是** —— DDDJNet 性能委员会

DDDJNet 的默认配置已经是"性能 + 可读性"的平衡点。
遇到真实的性能瓶颈时,先用 profiling 工具(`dotnet-trace` / `dotnet-dump` / `PerfView`)定位,
再针对性优化,不要凭直觉。
