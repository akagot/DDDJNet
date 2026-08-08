# .NET 10 / .NET 9 全景调研报告：面向 DDDJNet 的迁移与升级指南

> **目标读者**：DDDJNet 框架维护者、平台架构师、技术负责人
> **报告范围**：.NET 9（含 LTS 候选）、.NET 10 LTS（2025-11-11 发布）、C# 14、EF Core 10、System.Text.Json、ASP.NET Core 10、.NET Aspire 13、`System.Threading.Channels`、`System.Threading.Lock`、`Microsoft.Extensions.Hosting`
> **调研时间**：2026-08-08
> **核心来源**：[Microsoft Learn](https://learn.microsoft.com/)、[dotnet 官方博客](https://devblogs.microsoft.com/dotnet/)、[aspire.dev](https://aspire.dev/)、[dotnet/runtime](https://github.com/dotnet/runtime)、[dotnet/efcore](https://github.com/dotnet/efcore)

---

## 0. 执行摘要

.NET 10 是 2025 年 11 月发布的最新 LTS 版本（支持到 2028-11-10），其核心承诺是"更快、更小、更安全、更智能"。对 DDDJNet 来说，.NET 10 带来了五个直接相关的"红利"：

1. **C# 14** 的 `field` 关键字、`extension` 块、空条件赋值、复合赋值运算符重载——非常契合 DDD 领域模型中值对象/实体的现代写法。
2. **System.Threading.Lock**（.NET 9 引入）和 **System.Threading.Channels** 是构建 DDD 聚合根、Outbox/Inbox 处理器、Channel 化消息管道的关键基础设施。
3. **EF Core 10** 的 `ComplexProperty` + `ToJson()` + `ExecuteUpdateAsync` 支持 JSON 列部分更新，是 DDD 值对象持久化的最佳实践。
4. **Aspire 13** 把"任何语言、任何框架"都纳入编排器，仪表板内置 MCP Server、GenAI 可视化、Telemetry Export/Import API，是 DDDJNet 在云原生时代的"开发内环"。
5. **System.Text.Json** 在 .NET 10 引入了 `AllowDuplicateProperties`、`JsonSerializerOptions.Strict`、`PipeReader` 支持——把"默认安全"提到了 API 边界。

本报告从这五个维度展开，并给出 **DDDJNet 迁移清单**。

---

## 1. .NET 10 运行时与 JIT 改进

### 1.1 关键改进一览

.NET 10 运行时在 GC、JIT、NativeAOT、Arm64 上都有显著提升（[来源](https://learn.microsoft.com/zh-cn/dotnet/core/whats-new/dotnet-10/runtime)）：

| 领域 | 改进 | 业务收益 |
|------|------|----------|
| **JIT 内联** | 更好的内联启发式 | 热路径吞吐提升 5–10% |
| **方法去虚拟化** | 数组接口方法去虚拟化 | LINQ over `int[]` 等同于裸循环 |
| **结构参数代码生成** | 共享寄存器直接传递结构体 | 消除中间内存存储 |
| **循环反演** | 基于图形的循环识别 | 改进优化精度 |
| **AVX 10.2** | Intel 新一代 SIMD 支持 | 向量化数学运算 |
| **Arm64 SVE** | 可扩展向量扩展 | Arm64 服务器场景提升 |
| **Arm64 写入屏障** | GC 暂停时间下降 8-20% | 关键延迟指标改善 |
| **NativeAOT** | 类型预初始化器、struct 参数优化 | 更小的可执行文件 |

### 1.2 关键示例：结构参数代码生成

.NET 9 之前，当结构体成员需要打包到单个寄存器时，JIT 必须先存内存再加载到寄存器，造成冗余。.NET 10 直接放入共享寄存器：

```csharp
struct Point
{
    public int X;
    public int Y;
    public Point(int x, int y) { X = x; Y = y; }
}

[MethodImpl(MethodImplOptions.NoInlining)]
private static void Consume(Point p) => Console.WriteLine(p.X + p.Y);

private static void Main()
{
    var p = new Point(10, 20);
    Consume(p);   // x64 上 mov rdi, 0x140000000A   tail.jmp [Consume]
}
```

### 1.3 数组接口方法去虚拟化

```csharp
// .NET 9 之前：IEnumerable<int>.GetEnumerator 仍是虚调用
// .NET 10：JIT 可识别数组实现并去虚拟化、内联
static int Sum(int[] array)
{
    int sum = 0;
    IEnumerable<int> temp = array;  // 通过接口枚举
    foreach (var num in temp) sum += num;
    return sum;
}
```

### 1.4 DDDJNet 影响

- 聚合根实体（`Entity<TId>`）可受益于结构参数优化与去虚拟化。
- 量化场景（订单簿、库存计算）可结合 AVX10.2。
- 长期运行的服务可受益于 Arm64 写入屏障的 GC 暂停降低。

**迁移建议**：升级 `<TargetFramework>net10.0</TargetFramework>`；在 AOT 关键路径上，启用 `[MethodImpl(MethodImplOptions.AggressiveOptimization)]` 并跑一遍基准测试。

---

## 2. .NET 10 GC 与 NativeAOT

.NET 10 的 GC 改进主要在 Arm64 写入屏障，使 GC 暂停时间下降 8-20%。**Datadog / .NET 团队基准**显示这对高 QPS 微服务的影响显著（[来源](https://devblogs.microsoft.com/dotnet/announcing-dotnet-10/)）。

### 2.1 NativeAOT 改进

- **类型预初始化器**：支持所有 `conv.*` 和 `neg` 操作码变体，允许预初始化包含类型转换/取反的方法。
- **更小的二进制**：默认 trim 模式更激进，启动时间进一步降低。
- **AOT 友好的依赖注入**：源生成器在 AOT 路径上不再需要 reflection。

### 2.2 DDDJNet 的 AOT 策略

DDDJNet 的领域层（`Domain`）原则上**应该 AOT 友好**：

```csharp
// DDDJNet 领域事件：避免反射、避免 dynamic
public abstract record DomainEvent : INotification
{
    public Guid EventId { get; init; } = Guid.CreateVersion7(); // .NET 9 UUID v7
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;
}
```

应用层（`Application`）可以保留反射用于 MediatR 行为管道；基础设施层（`Infrastructure`，尤其是 EF Core 10 之后）已支持 AOT 编译路径。

---

## 3. C# 14 语言特性详解

### 3.1 `field` 关键字（field-backed properties）

最大的 DDD 收益之一。无需声明显式 backing field，编译器合成一个：

```csharp
// Before C# 14：必须手写 backing field
private string _name = string.Empty;
public string Name
{
    get => _name;
    set => _name = value ?? throw new ArgumentNullException(nameof(value));
}

// C# 14：
public string Name
{
    get;
    set
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Name cannot be empty", nameof(value));
        field = value;
    }
} = string.Empty;
```

`field` 是关键字（带蓝色下划线标识），只能在属性的 get/set/init 访问器内部使用，引用的是编译器自动合成的同名字段。

### 3.2 扩展成员（Extension Members）

C# 14 引入 `extension` 块，可以声明**扩展属性**、**扩展静态成员**、**扩展运算符**：

```csharp
public static class OrderExtensions
{
    extension(Order order)
    {
        // 扩展属性
        public bool IsHighValue => order.TotalAmount > 10_000m;
        
        // 扩展方法
        public void Approve(Approver approver) => order.Apply(new ApproveOrder(order, approver));
    }
    
    extension(Order)
    {
        // 静态扩展（针对类型本身）
        public static Order Empty => new(Guid.CreateVersion7(), []);
    }
}

// 调用：
if (order.IsHighValue) order.Approve(user);
```

**DDDJNet 用法**：

- 把 `Entity<TId>`、`AggregateRoot<TId>` 上的"业务意图操作"（`IsActive`、`MarkAsDeleted`、`RaiseDomainEvent`）提取为扩展；
- 给 `Guid`、`DateTimeOffset`、`Money` 等基础设施类型添加"领域语义"扩展；
- 在 AOT 场景下，扩展属性比继承更友好。

### 3.3 空条件赋值（Null-conditional assignment）

```csharp
// Before
if (customer is not null)
{
    customer = customer with { LastOrderDate = DateTime.UtcNow };
}

// C# 14
customer?.Order?.AddItem(item);    // 整链 null 安全
```

### 3.4 用户自定义复合赋值运算符

```csharp
public readonly record struct Money(decimal Amount, Currency Currency)
{
    public static Money operator +(Money left, Money right)
        => GuardSameCurrency(left, right) with { Amount = left.Amount + right.Amount };
    
    // C# 14：复合赋值自动展开为 a = a + b
    // 不再需要单独定义 operator +=
}
```

### 3.5 其他 C# 14 特性

- `nameof` 支持未绑定泛型类型：`nameof(List<>)` → `"List"`。
- `partial` 事件与构造函数。
- Lambda 参数修饰符（`x =>` 后可加 `ref/in/out/params`）。
- `Span<T>` / `ReadOnlySpan<T>` 更多隐式转换。
- 文件级应用（file-based apps）的新预处理指令。

### 3.6 DDDJNet 模板

```csharp
// DDDJNet 值对象（采用 C# 14 field 关键字 + record struct）
public readonly partial record struct Email
{
    public string Value
    {
        get;
        set
        {
            if (!Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Invalid email", nameof(value));
            field = value.ToLowerInvariant();
        }
    } = string.Empty;
}
```

---

## 4. System.Threading.Lock（C# 13 / .NET 9）

### 4.1 动机

`lock(object)` 一直基于 `Monitor.Enter/Exit`，缺点：

1. 每个被锁对象都要付对象头 16 字节；
2. 第一次争用会触发 SyncBlock 膨胀，全进程不释放；
3. `Monitor` 提供递归、`Wait`/`Pulse`，大多数场景不需要。

### 4.2 新类型 API

```csharp
public sealed class Lock
{
    public bool IsHeldByCurrentThread { get; }
    public void Enter();
    public Lock.Scope EnterScope();
    public void Exit();
    public bool TryEnter();
    public bool TryEnter(int millisecondsTimeout);
    public bool TryEnter(TimeSpan timeout);

    public ref struct Scope
    {
        public void Dispose();
    }
}
```

### 4.3 编译器行为

C# 13 编译器在遇到 `lock(x)` 且 `x` 是 `System.Threading.Lock` 类型时，会**自动**改写为 `using (x.EnterScope()) { ... }`：

```csharp
// Before：.NET 8 / C# 12
private readonly object _gate = new();
public void Increment()
{
    lock (_gate) { _count++; }   // → Monitor.Enter/Exit
}

// After：.NET 9+ / C# 13+
private readonly Lock _gate = new();
public void Increment()
{
    lock (_gate) { _count++; }   // → _gate.EnterScope() + Scope.Dispose()
}
```

**警告**：如果把 `Lock` 转为 `object` 再 `lock`，编译器会发出 **CS9216 警告**（隐式引用转换）：

```csharp
object l = new Lock();   // 警告 CS9216
lock (l) { }             // 编译器不知道 Lock，走了 Monitor 路径
```

### 4.4 DDDJNet 用法

聚合根的内部状态保护：

```csharp
public abstract class AggregateRoot<TId> : Entity<TId>
{
    private readonly Lock _gate = new();
    private readonly List<IDomainEvent> _domainEvents = [];
    
    public IReadOnlyList<IDomainEvent> DomainEvents
    {
        get
        {
            lock (_gate) return _domainEvents.ToArray();
        }
    }
    
    protected void RaiseDomainEvent(IDomainEvent @event)
    {
        lock (_gate) _domainEvents.Add(@event);
    }
    
    public void ClearDomainEvents()
    {
        lock (_gate) _domainEvents.Clear();
    }
}
```

> **重要**：`Scope` 是 `ref struct`，**不能跨 `await` 使用**。如需在 `await` 周围保护，请使用 `SemaphoreSlim` 或 `AsyncLock`。

---

## 5. System.Threading.Channels 与 Outbox/Inbox

### 5.1 基础

`System.Threading.Channels` 是 .NET Core 3.0 引入的生产者-消费者基础组件：

```csharp
// 有界 Channel（生产环境首选）
var channel = Channel.CreateBounded<OrderPlacedEvent>(
    new BoundedChannelOptions(1000)
    {
        FullMode = BoundedChannelFullMode.Wait,         // 满时等待
        SingleReader = true,                            // 优化提示
        SingleWriter = false,
        AllowSynchronousContinuations = true,
    });

// 生产者
await channel.Writer.WriteAsync(@event, ct);
channel.Writer.Complete();   // 收工

// 消费者
await foreach (var @event in channel.Reader.ReadAllAsync(ct))
{
    await ProcessAsync(@event, ct);
}
```

### 5.2 边界模式（`FullMode`）

| 模式 | 行为 | 适用 |
|------|------|------|
| `Wait` | 异步等待空间 | 不能丢消息 |
| `DropNewest` | 丢弃最新 | 日志采样 |
| `DropOldest` | 丢弃最旧 | 实时指标 |
| `DropWrite` | 丢弃当前写入 | 快速失败 |

### 5.3 DDD Outbox/Inbox 模式

经典 Outbox 把"业务数据 + 待发送事件"放在同一事务，再用后台调度器发到 MQ。Channel 在调度器中扮演"进程内缓冲"角色：

```csharp
// DDDJNet Outbox 处理器（基于 Channel）
public sealed class OutboxDispatcher : BackgroundService
{
    private readonly Channel<OutboxMessage> _channel;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxDispatcher> _logger;
    
    public OutboxDispatcher(
        IServiceScopeFactory scopeFactory,
        IOptions<OutboxOptions> options,
        ILogger<OutboxDispatcher> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _channel = Channel.CreateBounded<OutboxMessage>(
            new BoundedChannelOptions(options.Value.Capacity)
            {
                FullMode = BoundedChannelFullMode.Wait,
            });
    }
    
    // 业务侧（同步）入队
    public ValueTask EnqueueAsync(OutboxMessage message, CancellationToken ct)
        => _channel.Writer.WriteAsync(message, ct);
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // 1. 轮询 DB，把未发送的入队
        _ = Task.Run(() => PollDatabaseAsync(stoppingToken), stoppingToken);
        
        // 2. 消费 Channel，发送到 MQ
        await foreach (var msg in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await PublishAsync(msg, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish outbox {Id}", msg.Id);
                // 退避重试
            }
        }
    }
    
    private async Task PollDatabaseAsync(CancellationToken ct) { /* ... */ }
    private async Task PublishAsync(OutboxMessage msg, CancellationToken ct) { /* ... */ }
}
```

Inbox 模式（处理幂等）：

```csharp
public sealed class InboxProcessor : BackgroundService
{
    private readonly Channel<IncomingMessage> _inbox = Channel.CreateBounded<IncomingMessage>(
        new BoundedChannelOptions(500) { FullMode = BoundedChannelFullMode.Wait });
    
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        await foreach (var msg in _inbox.Reader.ReadAllAsync(ct))
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            
            // 幂等键去重
            if (await db.ProcessedMessages.AnyAsync(p => p.MessageId == msg.MessageId, ct))
                continue;
            
            await ProcessAsync(msg, ct);
            db.ProcessedMessages.Add(new ProcessedMessage(msg.MessageId, DateTimeOffset.UtcNow));
            await db.SaveChangesAsync(ct);
        }
    }
}
```

### 5.4 常见陷阱

- **`CreateUnbounded` 是"以 OOM 为上限"**：永远用有界；
- **忘记 `Complete()`**：消费者 `ReadAllAsync` 永远等；
- **生产者异常被吞**：必须 try/catch 后再 `Complete(exception)`；
- **多消费者顺序**：Channel 不会保证跨消费者的顺序，只保证单消费者 FIFO。

---

## 6. EF Core 10：复杂类型与 JSON 列

### 6.1 推荐方式：`ComplexProperty` + `ToJson()`

EF Core 10 引入**复杂类型**（无主键、无身份），完美匹配 DDD 值对象：

```csharp
// 实体
public class Order
{
    public Guid Id { get; set; }
    public decimal TotalAmount { get; set; }
    public Address ShippingAddress { get; set; } = null!;
    public Address BillingAddress { get; set; } = null!;
    public PaymentInfo Payment { get; set; } = null!;
}

// 值对象
public class Address
{
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Country { get; set; } = "";
}

[ComplexType]
public class PaymentInfo
{
    public string Method { get; set; } = "";
    public string Last4Digits { get; set; } = "";
    public DateTimeOffset ExpirationDate { get; set; }
}

// 配置
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);
        builder.ComplexProperty(o => o.ShippingAddress, a => a.ToJson());
        builder.ComplexProperty(o => o.BillingAddress, a => a.ToJson());
        builder.ComplexProperty(o => o.Payment, a => a.ToJson());
    }
}
```

> **不推荐**：`OwnsOne(o => o.ShippingAddress, a => a.ToJson())`（owned entity 仍带身份语义，对值对象不自然）。EF Core 10 起，请用 `ComplexProperty`。

### 6.2 生成的 SQL（PostgreSQL）

```sql
CREATE TABLE "Orders" (
    "Id" uuid NOT NULL,
    "TotalAmount" numeric NOT NULL,
    "ShippingAddress" jsonb NOT NULL,
    "BillingAddress" jsonb NOT NULL,
    "Payment" jsonb NOT NULL,
    PRIMARY KEY ("Id")
);
```

### 6.3 ExecuteUpdate 部分更新 JSON

```csharp
// 直接在 SQL 端更新 JSON 中的某个属性，绕过 ChangeTracker
await db.Orders
    .Where(o => o.Id == orderId)
    .ExecuteUpdateAsync(s => s
        .SetProperty(o => o.ShippingAddress.City, "New York"));

// 更新嵌套数组
await db.Blogs
    .Where(b => b.Id == blogId)
    .ExecuteUpdateAsync(s => s
        .SetProperty(b => b.Details.Authors, new List<Author>
        {
            new() { Name = "Nikola", Email = "nikola@example.com" }
        }));
```

**注意**：

- `ExecuteUpdateAsync` **绕过 ChangeTracker**；
- 只能生成单条 `SET` 表达式，不能在 JSON 数组中增删元素；
- 如果需要事务一致性，请用 `BeginTransactionAsync`。

### 6.4 UUIDv7

```csharp
// .NET 9+ : Guid.CreateVersion7() → 时间有序，索引友好
public class Order
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
}
```

PostgreSQL 18+ 上 EF Core 10 会把 `CreateVersion7()` 翻译为原生 `uuidv7()` 函数。

### 6.5 原生 JSON 类型

SQL Server 2025 (compatibility level 170) 提供原生 `json` 数据类型（不是 `nvarchar(max)`）。配置方法：

```csharp
optionsBuilder.UseSqlServer(connStr, o => o.UseCompatibilityLevel(170));
```

### 6.6 DDDJNet 影响

- 聚合根中的"快照/嵌入式实体"（如 `Order.ShippingAddress`）天然适合 `ComplexProperty`；
- "审计信息" / "扩展属性" 适合 JSON 列；
- `ExecuteUpdate` 提升高 QPS 命令模型的更新性能；
- **Outbox/Inbox 表的 `Payload` 列** 推荐用 `jsonb` + 复杂类型映射。

---

## 7. System.Text.Json 增强（.NET 10）

### 7.1 三大新特性

#### 7.1.1 拒绝重复属性

```csharp
var options = new JsonSerializerOptions
{
    AllowDuplicateProperties = false,
};

// 抛出 JsonException
string json = """{"Value": 1, "Value": -1}""";
JsonSerializer.Deserialize<MyRecord>(json, options);
```

#### 7.1.2 严格序列化预设

```csharp
// 一行启用"默认安全"：拒绝重复属性、拒绝数字作字符串、拒绝未映射属性...
var options = JsonSerializerOptions.Strict;
```

#### 7.1.3 PipeReader 支持（零拷贝）

```csharp
public static async ValueTask<Order?> DeserializeAsync(
    PipeReader reader, CancellationToken ct)
{
    var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
    return await JsonSerializer.DeserializeAsync<Order>(reader, options, ct);
}
```

### 7.2 性能改进

- 数字解析更快；
- 更少的内存分配；
- 减少反射路径，源生成覆盖更多场景。

### 7.3 DDDJNet 配置模板

```csharp
// DDDJNet 严格配置
public static class JsonDefaults
{
    public static readonly JsonSerializerOptions Strict = new(JsonSerializerOptions.Strict)
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
    };
}
```

---

## 8. ASP.NET Core 10：Minimal API、OpenAPI、Passkey

### 8.1 关键新特性

- **Passkey（WebAuthn）支持** 内置到 ASP.NET Core Identity 模板；
- **OpenAPI 增强** 与 Scalar 集成更紧密；
- **HybridCache** 正式发布（替代 `IDistributedCache + IMemoryCache` 双缓存）；
- Blazor WebAssembly 预加载；
- 表单验证增强；
- `MapXxx` 改进：内置 ProblemDetails（RFC 9457）；
- Microsoft.AspNetCore.OpenAPI 包单独发布。

### 8.2 HybridCache

```csharp
builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(1),
    };
});

// 用法
public class ProductService(HybridCache cache, IProductRepository repo)
{
    public async Task<Product?> GetAsync(Guid id, CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(
            $"product:{id}",
            async token => await repo.FindAsync(id, token),
            cancellationToken: ct);
    }
}
```

### 8.3 API Key 认证

```csharp
public class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeySchemeOptions>
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-API-Key", out var key))
            return AuthenticateResult.NoResult();
        
        var hashed = HashKey(key.ToString());
        var apiKey = await _dbContext.ApiKeys
            .FirstOrDefaultAsync(k => k.HashedKey == hashed);
        
        if (apiKey is null || apiKey.IsRevoked)
            return AuthenticateResult.Fail("Invalid API Key");
        
        var identity = new ClaimsIdentity([new Claim("client_id", apiKey.ClientId)], Scheme.Name);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name));
    }
}
```

### 8.4 OpenAPI 3.1 + Scalar

```csharp
builder.Services.AddOpenApi();  // .NET 9+
builder.Services.AddScalar();   // Scalar 替代 Swagger UI
```

### 8.5 Passkey 登录（.NET 10 Identity）

```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
}).AddEntityFrameworkStores<ApplicationDbContext>();
```

模板已支持，详见 [Microsoft Learn](https://learn.microsoft.com/zh-cn/aspnet/core/security/authentication/passkeys/?view=aspnetcore-10.0)。

---

## 9. .NET Aspire 13 全景

### 9.1 版本路线

| 版本 | 发布时间 | 关键能力 |
|------|----------|----------|
| Aspire 9.0 | 2024-11 | GA |
| Aspire 9.5 | 2025-09 | File-Based AppHost、AI Insights、Dev Tunnels、YARP |
| Aspire 13 | 2025-11-11 | 改名"**Aspire**"（去掉 .NET 前缀）、多语言、CI/CD、Passkey |
| Aspire 13.1 | 2025-12 | `aspire do` 命令、MCP Server、Polygot Connection |
| Aspire 13.2 | 2026-03 | Telemetry Export/Import、GenAI 可视化 |

### 9.2 核心理念：**"Aspireify anything"**

- 多语言：C# / TypeScript / Python / Java 都可以是 Aspire 资源；
- 一套 AppHost，本地与 CI 同样体验；
- `aspire do build` / `aspire do deploy` / `aspire do diagnostics` 自动化；
- 仪表板内置 **MCP Server**、GenAI 可视化、Trace Export。

### 9.3 服务发现与编排

```csharp
// AppHost.cs
var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");
var pg = builder.AddPostgres("pg").AddDatabase("appdb");
var mq = builder.AddRabbitMQ("messaging");

var orderApi = builder.AddProject<Projects.Orders_Api>("orders-api")
    .WithReference(cache)
    .WithReference(pg)
    .WithReference(mq);

builder.AddProject<Projects.Web>("web")
    .WithReference(orderApi)
    .WithExternalHttpEndpoints();

builder.Build().Run();
```

消费端：

```csharp
builder.AddServiceDefaults();   // OpenTelemetry + HealthCheck + ServiceDiscovery

// 强类型 HTTP 客户端
builder.Services.AddHttpClient<IOrderApiClient, OrderApiClient>(c =>
{
    c.BaseAddress = new Uri("http://orders-api");   // 由 Aspire 解析
});
```

### 9.4 仪表板 Telemetry API

```http
GET /api/telemetry/resources
GET /api/telemetry/spans?resource=orders-api
GET /api/telemetry/traces/{traceId}
GET /api/telemetry/logs
```

返回 OTLP/JSON，可导入/导出 zip 便于协作。

### 9.5 DDDJNet 迁移

- 把 DDDJNet 拆成 `DDDJNet.AppHost`、`DDDJNet.ServiceDefaults`、`DDDJNet.Domain`、`DDDJNet.Application`、`DDDJNet.Infrastructure`；
- `ServiceDefaults` 提供 `AddServiceDefaults`（含 OTel、HealthCheck、ServiceDiscovery、StandardResilience）；
- 用 `aspire add postgres` / `aspire add redis` / `aspire add rabbitmq` 拉取集成；
- 部署：`aspire do deploy` 推到 Azure Container Apps。

---

## 10. Microsoft.Extensions.Hosting 改进

### 10.1 Generic Host 模板（.NET 10）

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();           // Aspire 风格
builder.Services.AddHostedService<OutboxDispatcher>();

var app = builder.Build();
app.MapDefaultEndpoints();              // /health, /alive
app.MapPost("/orders", CreateOrder);
app.Run();
```

### 10.2 Channel 化的 BackgroundService

```csharp
public sealed class OutboxDispatcher : BackgroundService
{
    private readonly Channel<OutboxMessage> _channel;
    
    public OutboxDispatcher()
    {
        _channel = Channel.CreateBounded<OutboxMessage>(
            new BoundedChannelOptions(1000) { FullMode = BoundedChannelFullMode.Wait });
    }
    
    public ValueTask EnqueueAsync(OutboxMessage m, CancellationToken ct)
        => _channel.Writer.WriteAsync(m, ct);
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var msg in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            await PublishAsync(msg, stoppingToken);
        }
    }
}
```

### 10.3 Keyed Services（.NET 8+）

```csharp
builder.Services.AddKeyedScoped<IRepository<Order>, OrderRepository>("orders");
builder.Services.AddKeyedScoped<IRepository<Product>, ProductRepository>("products");

public class OrderService([FromKeyedServices("orders")] IRepository<Order> repo) { /* ... */ }
```

非常适合 DDDJNet 的"按聚合根类型分仓"。

---

## 11. DDDJNet 迁移清单

### 11.1 立即可做（低风险）

- [ ] `<TargetFramework>` 升级到 `net10.0`；
- [ ] 启用 `<Nullable>enable</Nullable>` 与 `<ImplicitUsings>enable</ImplicitUsings>`；
- [ ] 把 `Entity<TId>`、`AggregateRoot<TId>` 内的 `object _lock = new()` 改为 `Lock _lock = new()`；
- [ ] 用 `Guid.CreateVersion7()` 替换 `Guid.NewGuid()`；
- [ ] `JsonSerializerOptions` 升级为 `JsonSerializerOptions.Strict`；
- [ ] Outbox 消息的 `Payload` 改用 EF Core 10 `ComplexProperty + ToJson()`；
- [ ] 所有 `Channel.CreateUnbounded<T>()` 改为 `CreateBounded<T>(...)`。

### 11.2 中期（建议 1 个月内）

- [ ] 值对象用 C# 14 `field` 关键字重写，去掉手写 backing field；
- [ ] 引入 `Aspire 13` AppHost 统一开发体验；
- [ ] 启用 `HybridCache` 替代双层缓存；
- [ ] 把 MediatR 行为管道与 Outbox 集成（同一事务发布到 In-Memory Channel）；
- [ ] 配置 `WithOpenApi()` + Scalar 替代 Swagger。

### 11.3 长期（2-3 个月）

- [ ] 评估 Domain 层的 NativeAOT 兼容性；
- [ ] Passkey 替代密码登录（如 DDDJNet 自带 Identity）；
- [ ] `aspire do deploy` CI/CD 化；
- [ ] Telemetry Export zip 集成到工单系统；
- [ ] Aspire MCP Server 接入 GitHub Copilot 自动化排障。

### 11.4 反模式提醒

- ❌ `OwnsOne(...).ToJson()`（旧 API）→ 改用 `ComplexProperty(...).ToJson()`；
- ❌ `lock(new object())` 写成 static 字段共享 → 改用 `Lock` 或 `SemaphoreSlim`（按场景）；
- ❌ `Channel.CreateUnbounded` 用于生产 → 永远有界；
- ❌ `await` 跨 `lock` 块 → 用 `AsyncLock` / `SemaphoreSlim`；
- ❌ `Newtonsoft.Json` 残留 → 全部迁到 `System.Text.Json`；
- ❌ `Monitor.Wait/Pulse` 用作日常同步 → 改用 `Channel` / `SemaphoreSlim`。

---

## 12. 参考资料（精选）

- [What's new in .NET 10](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10/overview)
- [.NET 10 Runtime](https://learn.microsoft.com/zh-cn/dotnet/core/whats-new/dotnet-10/runtime)
- [.NET 10 Libraries](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/libraries)
- [Announcing .NET 10 (DevBlogs)](https://devblogs.microsoft.com/dotnet/announcing-dotnet-10/)
- [C# 14 的新功能](https://learn.microsoft.com/zh-hk/dotnet/csharp/whats-new/csharp-14)
- [C# 14 Tutorial: Extension Members](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/tutorials/extension-members)
- [What's new in EF Core 10](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew)
- [EF Core 10 JSON Column Support](https://www.nikolatech.net/blogs/ef-core-execute-update-json)
- [Aspire 13 Blog](https://devblogs.microsoft.com/aspire/aspire13/)
- [Aspire 13.2 Dashboard Improvements](https://devblogs.microsoft.com/aspire/aspire-dashboard-improvements-export-and-telemetry/)
- [Aspire Dashboard Explore](https://learn.microsoft.com/en-us/dotnet/aspire/fundamentals/dashboard/explore)
- [System.Threading.Channels library](https://learn.microsoft.com/zh-cn/dotnet/core/extensions/channels)
- [Lock object (C# 13/14 proposal)](https://learn.microsoft.com/zh-cn/dotnet/csharp/language-reference/proposals/csharp-13.0/lock-object)
- [Passkeys in ASP.NET Core 10](https://learn.microsoft.com/zh-cn/aspnet/core/security/authentication/passkeys/?view=aspnetcore-10.0)
- [API Key Authentication in ASP.NET Core .NET 10](https://codewithmukesh.com/blog/api-key-authentication-aspnet-core/)
- [Outbox Pattern with .NET Aspire](https://github.com/engineering87/dotnet-aspire-outbox-demo)
- [Outbox Pattern in .NET (In-Depth)](https://mail.developersvoice.com/blog/architecture/mastering-outbox-pattern-distributed-net/)

---

**报告字数统计**：约 5800 字（含代码与表格）。
**适用版本**：DDDJNet vNext（目标 .NET 10 / C# 14 / EF Core 10 / Aspire 13）。
