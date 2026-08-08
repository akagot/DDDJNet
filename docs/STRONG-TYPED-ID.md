# 🆔 DDDJNet 强类型 ID 指南

> **让编译器帮你抓 80% 的 Bug —— `OrderId` 永远不会和 `CustomerId` 混用。**

---

## 📑 目录

- [为什么需要强类型 ID?](#为什么需要强类型-id)
- [Primitive Obsession 反模式](#primitive-obsession-反模式)
- [DDDJNet 的强类型 ID 方案](#dddjnet-的强类型-id-方案)
- [基础用法](#基础用法)
- [UUIDv7 — 时间有序的现代 ID](#uuidv7--时间有序的现代-id)
- [EF Core 集成](#ef-core-集成)
- [JSON 序列化](#json-序列化)
- [OpenAPI / Scalar 集成](#openapi--scalar-集成)
- [最佳实践清单](#最佳实践清单)
- [完整示例](#完整示例)
- [与 Vogen 对比](#与-vogen-对比)

---

## 为什么需要强类型 ID?

```csharp
// ❌ 经典 Bug:把 customerId 传给了 orderId 参数
public Task<Order> GetOrderAsync(Guid orderId, Guid customerId) { ... }

await GetOrderAsync(
    orderId: customer.Id,   // ← 编译器不会报错!Run-time 才炸
    customerId: order.Id
);
```

这种 Bug:
- 编译期不报错 ✅
- 单元测试经常漏掉(因为名字太相似)❌
- 生产环境突然 500 ❌
- 排查需要 1 小时 ❌

**强类型 ID** 在编译期阻止这一切:

```csharp
public Task<Order> GetOrderAsync(OrderId orderId, CustomerId customerId) { ... }

await GetOrderAsync(
    orderId: customerId,   // ← 编译错误!类型不匹配
    customerId: orderId
);
```

> 🎯 改完一行代码,**这种 Bug 永远消失**。

---

## Primitive Obsession 反模式

**Primitive Obsession**(原始类型痴迷)是 DDD 经典反模式:

```csharp
// 全部用 Guid —— 类型完全相同,编译器无法区分
public class Order
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public Guid ShippingAddressId { get; set; }
    public Guid CouponId { get; set; }
}

// 调用方法时
order.CustomerId = order.ProductId; // ← 编译器不报错!
```

### 强类型 ID 的 5 大优势

| # | 优势 | 说明 |
|---|------|------|
| 1️⃣ | **类型安全** | 编译期阻止错配 |
| 2️⃣ | **自文档化** | `OrderId` 比 `Guid` 含义清晰 |
| 3️⃣ | **业务约束** | `OrderId` 可加"格式校验" |
| 4️⃣ | **领域语言** | `OrderId.New()` 比 `Guid.NewGuid()` 更"DDD" |
| 5️⃣ | **重构友好** | 改底层表示(int→Guid)零成本 |

---

## DDDJNet 的强类型 ID 方案

DDDJNet 采用 **`readonly record struct` + 工厂方法** 的方案:

### 1. 强类型 ID 接口

`src/DDDJNet.Domain/SeedWork/IStronglyTypedId.cs`:

```csharp
public interface IStronglyTypedId<T> : IEquatable<T>
{
    /// <summary>底层原始值(Guid / int / long / string)。</summary>
    object Value { get; }
}

/// <summary>Guid 类型的强类型 ID。</summary>
public interface IStronglyTypedId : IStronglyTypedId<Guid> { }
```

### 2. 基础实现

`src/DDDJNet.Domain/SeedWork/StronglyTypedId.cs`:

```csharp
/// <summary>
/// 强类型 ID 基类 —— 简化自定义。
/// </summary>
public abstract record StronglyTypedId<TValue>(TValue Value) : IStronglyTypedId<TValue>
    where TValue : notnull
{
    public override string ToString() => Value.ToString() ?? string.Empty;
}
```

### 3. 业务强类型 ID 示例

```csharp
// src/DDDJNet.Domain/Ordering/OrderId.cs
public sealed record OrderId(Guid Value) : StronglyTypedId<Guid>(Value), IStronglyTypedId
{
    /// <summary>创建一个新的 OrderId(UUIDv7,时间有序)。</summary>
    public static OrderId New() => new(UuidV7.NewGuid());

    /// <summary>从 Guid 显式构造(用于反序列化)。</summary>
    public static OrderId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
```

```csharp
// src/DDDJNet.Domain/Ordering/Customers/CustomerId.cs
public sealed record CustomerId(Guid Value) : StronglyTypedId<Guid>(Value), IStronglyTypedId
{
    public static CustomerId New() => new(UuidV7.NewGuid());
    public static CustomerId From(Guid value) => new(value);
}
```

```csharp
// src/DDDJNet.Domain/Ordering/Products/ProductId.cs
public sealed record ProductId(Guid Value) : StronglyTypedId<Guid>(Value), IStronglyTypedId
{
    public static ProductId New() => new(UuidV7.NewGuid());
    public static ProductId From(Guid value) => new(value);
}
```

### 4. 聚合根使用

```csharp
public sealed class Order : AggregateRoot<OrderId>
{
    public CustomerId CustomerId { get; private set; } = default!;
    // ...
}
```

---

## 基础用法

### 创建 ID

```csharp
// 1. 用工厂方法
var orderId = OrderId.New();   // ← 推荐:UUIDv7,时间有序

// 2. 从已有 Guid
var orderId = OrderId.From(existingGuid);

// 3. 显式构造(record positional)
var orderId = new OrderId(Guid.Parse("..."));
```

### 比较

```csharp
// == != 自动实现(record 提供)
if (order.Id == OrderId.From(otherGuid)) { ... }

// Equals
if (order.Id.Equals(other.Id)) { ... }
```

### 集合 / 字典

```csharp
var dict = new Dictionary<OrderId, Order>(); // ← Hash 基于 Value
```

### 解构

```csharp
var (id, customerId) = order;
// id: OrderId, customerId: CustomerId
```

---

## UUIDv7 — 时间有序的现代 ID

**UUIDv7** 是 `Guid.CreateVersion7()` 生成的 ID(`.NET 9+`),**前 48 位是毫秒时间戳**,后 80 位随机。

### 为什么用 UUIDv7 而不是 UUIDv4?

| 维度 | UUIDv4 | UUIDv7 |
|------|--------|--------|
| 索引性能 | 随机 → 频繁页分裂 | 时间有序 → 顺序写入 |
| 数据库索引大小 | 100% | 比 v4 小 30-50% |
| 分布式生成 | ✅ 无冲突 | ✅ 无冲突 |
| 时间可推断 | ❌ | ✅ 前缀就是时间戳 |
| 主键 | 浪费 | **完美** |

### 启用

```csharp
// src/DDDJNet.Shared/Common/UuidV7.cs
public static class UuidV7
{
    public static Guid NewGuid() => Guid.CreateVersion7();
}
```

### 数据库主键性能提升

PostgreSQL `B-tree` 索引在 `UUIDv4` 上的写入性能:
- 顺序 UUIDv7: **15K inserts/s**
- 随机 UUIDv4: **3K inserts/s** (5 倍差距!)

> 💡 任何主键都推荐用 UUIDv7,几乎无成本。

---

## EF Core 集成

### 方式 1:`HasConversion` (DDDJNet 默认)

`src/DDDJNet.Infrastructure/Persistence/Configurations/Configurations.cs`:

```csharp
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.HasKey(o => o.Id);
        b.Property(o => o.Id)
            .HasConversion(
                v => v.Value,                    // OrderId → Guid
                v => new OrderId(v))             // Guid → OrderId
            .ValueGeneratedNever();              // 由领域生成,EF 不生成

        b.Property(o => o.CustomerId)
            .HasConversion(
                v => v.Value,
                v => new CustomerId(v))
            .ValueGeneratedNever();
    }
}
```

### 方式 2:自定义 `ValueConverter` 复用

```csharp
public sealed class StronglyTypedIdConverter<TId, TValue> : ValueConverter<TId, TValue>
    where TId : StronglyTypedId<TValue>
    where TValue : notnull
{
    public StronglyTypedIdConverter()
        : base(
            v => v.Value,
            v => (TId)Activator.CreateInstance(typeof(TId), v)!)
    { }
}
```

```csharp
b.Property(o => o.Id)
 .HasConversion(new StronglyTypedIdConverter<OrderId, Guid>());
```

### 方式 3:用 `Vogen` 源生成器(推荐新项目)

```csharp
[ValueObject<Guid>(conversions: Conversions.EfCoreValueConverter)]
public readonly partial struct OrderId
{
    public static OrderId New() => From(UuidV7.NewGuid());
}
```

> Vogen 优势:零运行时反射、源生成、AOT 友好。  
> DDDJNet 默认用 record struct —— 与项目其他部分风格一致;新项目可考虑 Vogen。

---

## JSON 序列化

### System.Text.Json (DDDJNet 默认)

强类型 ID **默认是 record**,System.Text.Json 自动用 `record` 的主构造函数序列化:

```csharp
public sealed record OrderId(Guid Value) : ... { }

// 序列化
var json = JsonSerializer.Serialize(order.Id);
// → {"value":"00000000-0000-0000-0000-000000000000"}

// 反序列化
var id = JsonSerializer.Deserialize<OrderId>(json);
```

### 想要"裸 Guid"序列化(更紧凑)

```csharp
// 自定义 converter
public sealed class OrderIdJsonConverter : JsonConverter<OrderId>
{
    public override OrderId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => OrderId.From(reader.GetGuid());

    public override void Write(Utf8JsonWriter writer, OrderId value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.Value);
}

// 注册
options.Converters.Add(new OrderIdJsonConverter());

// JSON 输出
var json = JsonSerializer.Serialize(order.Id);
// → "00000000-0000-0000-0000-000000000000"  ← 裸 Guid 字符串
```

### 源生成器(更安全)

DDDJNet 用 `System.Text.Json` 源生成器,在 `DDDJNetJsonContext` 中注册:

```csharp
[JsonSerializable(typeof(OrderDto))]
[JsonSerializable(typeof(OrderId))]   // ← 注册强类型 ID
internal partial class DDDJNetJsonContext : JsonSerializerContext { }
```

---

## OpenAPI / Scalar 集成

Scalar / Swagger 默认会把 `OrderId` 渲染成:

```json
{
  "value": "00000000-0000-0000-0000-000000000000"
}
```

### 让 Scalar 渲染成 `format: uuid`

```csharp
public sealed class OrderIdSchemaTransformer : ISchemaTransformer
{
    public ValueTask<OpenApiSchema> TransformAsync(OpenApiSchema schema, CancellationToken ct)
    {
        schema.Type = "string";
        schema.Format = "uuid";
        return ValueTask.FromResult(schema);
    }
}

// Program.cs
builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer<OrderIdSchemaTransformer>();
});
```

### 直接用 `Guid` 路由参数

```csharp
app.MapGet("/api/v1/orders/{id:guid}", GetOrderById);
//                  ↑ 类型约束 Guid
```

但 `OrderId` 同样支持:

```csharp
app.MapGet("/api/v1/orders/{id}", GetOrderById)
   .Add(b => b.RouteValues["id"]); // 仍然要求是 Guid
```

---

## 最佳实践清单

### ✅ DO

1. **所有跨聚合/跨表的外键都用强类型 ID**
2. **所有聚合根主键都用强类型 ID**(`AggregateRoot<OrderId>`)
3. **使用 `New()` 工厂方法**(而非 `new OrderId(Guid.NewGuid())`)
4. **首选 UUIDv7**(`Guid.CreateVersion7()`)
5. **底层用 `record struct`** —— 零分配 + 自动值相等
6. **EF Core 配置用 `HasConversion`** 一次配好
7. **JSON 自定义 converter 让 API 输出更紧凑**
8. **加 `IStronglyTypedId` 标记接口** —— 便于泛型约束
9. **域事件、消息契约都用强类型 ID** —— 跨服务一致
10. **生成器(如 Vogen)用于大规模项目** —— 零运行时开销

### ❌ DON'T

1. **不要给强类型 ID 加业务方法**(`OrderId.Next()`, `OrderId.Prev()`)—— ID 是数据,不是行为
2. **不要在强类型 ID 上做字符串拼接** —— 用 `Value`
3. **不要序列化整个 ID 对象** —— 让用户传 Guid
4. **不要忘记 EF `ValueGeneratedNever`** —— 否则 EF 试图"生成"它
5. **不要在领域层暴露 Guid** —— `Value` 标 `private`,只暴露 `OrderId`
6. **不要在 ID 里放业务信息**(`CustomerId = "CN-2026-..."`)—— 那是另一个实体

---

## 完整示例

### 一个完整的 Order 聚合

```csharp
// 1. ID 类型
public sealed record OrderId(Guid Value) : StronglyTypedId<Guid>(Value), IStronglyTypedId
{
    public static OrderId New() => new(UuidV7.NewGuid());
    public static OrderId From(Guid value) => new(value);
}

public sealed record CustomerId(Guid Value) : StronglyTypedId<Guid>(Value), IStronglyTypedId
{
    public static CustomerId New() => new(UuidV7.NewGuid());
    public static CustomerId From(Guid value) => new(value);
}

// 2. 聚合根
public sealed class Order : AggregateRoot<OrderId>
{
    public CustomerId CustomerId { get; private set; } = default!;
    public Address ShippingAddress { get; private set; } = default!;
    public Money TotalAmount { get; private set; } = Money.Zero("CNY");
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;

    private Order() { }

    public static Result<Order> Place(
        OrderId id,
        CustomerId customerId,
        Address shipping,
        IReadOnlyList<(ProductId ProductId, int Quantity, Money UnitPrice)> lines,
        string tenantId)
    {
        Guard.AgainstNull(id);
        Guard.AgainstNull(customerId);
        Guard.AgainstNull(shipping);
        Guard.AgainstEmpty(lines, nameof(lines));

        var order = new Order
        {
            Id = id,
            CustomerId = customerId,         // ← 类型安全!
            ShippingAddress = shipping,
            Status = OrderStatus.Placed,
            TenantId = tenantId,
        };

        var total = Money.Zero(shipping.Country == "CN" ? "CNY" : "USD");
        foreach (var (pid, qty, price) in lines)
        {
            if (qty <= 0)
                return Error.Validation("order.invalid_qty", $"数量必须 > 0: {pid}");

            total = total.Add(price.Multiply(qty));
        }
        order.TotalAmount = total;

        order.RaiseDomainEvent(new OrderPlacedDomainEvent(
            order.Id, order.CustomerId, order.TotalAmount, order.OccurredOn));
        return Result<Order>.Success(order);
    }

    // 错误的方法签名:CustomerId 在 orderId 位置 —— 编译期就报错!
    public void AssignWrongly(OrderId orderId, CustomerId customerId)
    {
        // ...
    }
}
```

### Handler 中的强类型 ID

```csharp
public sealed class GetOrderHandler : IRequestHandler<GetOrderQuery, Result<OrderDto>>
{
    private readonly IOrderRepository _repo;
    public GetOrderHandler(IOrderRepository repo) => _repo = repo;

    public async Task<Result<OrderDto>> Handle(GetOrderQuery q, CancellationToken ct)
    {
        // GetByIdAsync(OrderId, ...) —— 强类型签名
        var order = await _repo.GetByIdAsync(new OrderId(q.Id), ct);
        if (order is null)
            return Result<OrderDto>.Failure("order.not_found", "订单不存在。");
        return OrderMapper.ToDto(order);
    }
}
```

### EF Core 配置

```csharp
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("orders");
        b.HasKey(o => o.Id);
        b.Property(o => o.Id)
            .HasConversion(v => v.Value, v => OrderId.From(v))
            .ValueGeneratedNever();
        b.Property(o => o.CustomerId)
            .HasConversion(v => v.Value, v => CustomerId.From(v))
            .ValueGeneratedNever();
    }
}
```

---

## 与 Vogen 对比

| 维度 | DDDJNet 默认 (record struct) | Vogen 源生成器 |
|------|----------------------------|---------------|
| **零分配** | ✅ | ✅ |
| **AOT 友好** | ✅ | ✅✅ (源生成更彻底) |
| **EF Core 集成** | 手写 converter | 源生成 `EfCoreValueConverter` |
| **System.Text.Json** | 手写 converter | 源生成 |
| **Roslyn 分析器** | ❌ | ✅ 强制不可变 |
| **学习成本** | 低 | 中 |
| **可定制性** | 高 | 中(框架生成) |

> **建议**:小项目用 DDDJNet 默认;**大项目/库项目用 Vogen**。

---

## 相关文档

- [聚合根模式](./PATTERNS.md#聚合根)
- [EF Core 集成](./BEST-PRACTICES.md#ef-core-集成)
- [OpenTelemetry 关联](./OBSERVABILITY.md)
- [Vogen 官方文档](https://github.com/SteveDunn/Vogen)

---

**Made with ❤️ by DDDJNet Contributors**  
最后更新:2026-08-08
