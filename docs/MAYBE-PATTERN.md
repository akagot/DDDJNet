# ❓ DDDJNet Maybe 模式指南

> **用类型表达"可能为空",消灭 99% 的 `NullReferenceException`!**

---

## 📑 目录

- [为什么需要 Maybe 模式?](#为什么需要-maybe-模式)
- [null 引发的问题](#null-引发的问题)
- [Maybe 类型的设计哲学](#maybe-类型的设计哲学)
- [DDDJNet 的 Maybe 实现](#dddjnet-的-maybe-实现)
- [基础用法](#基础用法)
- [链式操作 (Map / Bind)](#链式操作-map--bind)
- [与 Result 模式协作](#与-result-模式协作)
- [仓储中的 Maybe](#仓储中的-maybe)
- [最佳实践清单](#最佳实践清单)
- [完整示例](#完整示例)

---

## 为什么需要 Maybe 模式?

```csharp
// ❌ 一个 NPE 经典路径
public Customer GetCustomer(Guid id)
{
    var c = _repo.Find(id);  // 可能返回 null
    return c.Name;            // ← NPE if c is null
}

// 调用方
var c = GetCustomer(id);
Console.WriteLine(c.Name);  // ← 这里又 NPE 一次
```

`null` 是 .NET 的"十亿美元错误"(Tony Hoare 之名言)。它的问题:

- ❌ **类型不表达意图** —— `Customer?` 还是 `Customer` 一眼难分
- ❌ **运行时才发现** —— 编译期无任何提示
- ❌ **静默传播** —— 一个 null 能穿透 10 层调用栈
- ❌ **无统一处理** —— 每个调用方都"自由发挥"判空

**Maybe 模式** 用类型系统解决这一切:

```csharp
// ✅ 类型即文档
public Maybe<Customer> FindCustomer(Guid id) { ... }

// 调用方必须处理
var maybe = FindCustomer(id);
maybe.Match(
    onSome: c => Console.WriteLine(c.Name),
    onNone: () => Console.WriteLine("客户不存在"));
```

> 🎯 把"可能为空"提升到**类型系统**层面 —— 编译器强制你处理。

---

## null 引发的问题

### 1. 静默传播

```csharp
var order = _repo.GetById(id);     // null
var customer = order.Customer;     // NPE here
var address = customer.Address;    // 永远到不了
```

### 2. 多种"空"含义

`null` 可能表达:
- 字段没设置
- 数据库没找到
- 业务规则不允许
- 数据损坏

**Maybe** 显式表达"无值"。

### 3. 测试困难

```csharp
Assert.NotNull(order.Customer.Address.City);
//        ↑ 中间任何一个为 null,测试都失败但原因不明确
```

---

## Maybe 类型的设计哲学

| 概念 | null 表达 | Maybe 表达 |
|------|----------|-----------|
| **存在** | `obj` | `Maybe.Some(obj)` |
| **不存在** | `null` | `Maybe.None` |
| **类型签名** | `T?` | `Maybe<T>` |
| **强制处理** | ❌(编译器不强制) | ✅(`Match` 强制) |
| **链式** | 不可能 | ✅(`Map` / `Bind`) |

---

## DDDJNet 的 Maybe 实现

`src/DDDJNet.Shared/Common/Maybe.cs`:

```csharp
namespace DDDJNet.Shared.Common;

/// <summary>
/// Maybe 单子 —— 用类型表达"可能有值,可能没有"。
/// <para>
/// 设计目标:
/// <list type="bullet">
///   <item>零分配(用 readonly record struct)</item>
///   <item>类型安全(没有 null 引用)</item>
///   <item>链式组合(Map / Bind)</item>
///   <item>与 Result 无缝互转</item>
/// </list>
/// </para>
/// </summary>
public readonly record struct Maybe<T>
{
    private readonly T? _value;
    public bool HasValue { get; }
    public bool IsNone => !HasValue;

    private Maybe(T value)
    {
        _value = value;
        HasValue = true;
    }

    /// <summary>构造一个含值的 Maybe(null 会被规范化为 None)。</summary>
    public static Maybe<T> Some(T value) => value is null ? None : new(value);

    /// <summary>空 Maybe。</summary>
    public static Maybe<T> None => default;

    /// <summary>安全取值 —— 抛 InvalidOperationException if None。</summary>
    public T Value => HasValue
        ? _value!
        : throw new InvalidOperationException("Maybe 是 None,不能 Value。");

    /// <summary>无值时取 fallback,有值时返回值。</summary>
    public T Or(T fallback) => HasValue ? _value! : fallback;

    /// <summary>无值时调 factory 取 fallback。</summary>
    public T Or(Func<T> factory) => HasValue ? _value! : factory();

    /// <summary>无值时抛指定异常。</summary>
    public T OrThrow(Func<Exception> factory)
        => HasValue ? _value! : throw factory();

    /// <summary>从可空构造 —— null → None,有值 → Some。</summary>
    public static Maybe<T> From(T? value) => value is null ? None : Some(value);

    /// <summary>模式匹配,强制两个分支都处理。</summary>
    public void Match(Action<T> onSome, Action onNone)
    {
        if (HasValue) onSome(_value!);
        else onNone();
    }

    /// <summary>模式匹配,返回 TResult。</summary>
    public TResult Match<TResult>(Func<T, TResult> onSome, Func<TResult> onNone)
        => HasValue ? onSome(_value!) : onNone();

    /// <summary>如果 Some 调 selector,None 直接返回 None。</summary>
    public Maybe<TResult> Map<TResult>(Func<T, TResult> selector)
        => HasValue ? Maybe<TResult>.Some(selector(_value!)) : Maybe<TResult>.None;

    /// <summary>链式:Some 调 selector(返回 Maybe),None 直接返回 None。</summary>
    public Maybe<TResult> Bind<TResult>(Func<T, Maybe<TResult>> selector)
        => HasValue ? selector(_value!) : Maybe<TResult>.None;

    /// <summary>Some 时执行 action(用于日志/副作用)。</summary>
    public Maybe<T> Tap(Action<T> action)
    {
        if (HasValue) action(_value!);
        return this;
    }

    /// <summary>None 时执行 action(用于日志/埋点)。</summary>
    public Maybe<T> TapNone(Action action)
    {
        if (IsNone) action();
        return this;
    }

    /// <summary>Some → Result.Success,None → Result.Failure(NotFound)。</summary>
    public Result<T> ToResult(Error errorIfNone)
        => HasValue ? Result<T>.Success(_value!) : Result<T>.Failure(errorIfNone);

    public override string ToString() => HasValue ? $"Some({_value})" : "None";
}

/// <summary>静态工厂便利方法。</summary>
public static class Maybe
{
    public static Maybe<T> Some<T>(T value) => Maybe<T>.Some(value);
    public static Maybe<T> None<T>() => Maybe<T>.None;
    public static Maybe<T> From<T>(T? value) => Maybe<T>.From(value);
}
```

---

## 基础用法

### 创建

```csharp
// 1. 用静态工厂
var some = Maybe.Some(customer);          // 显式 Some
var none = Maybe.None<Customer>();        // 显式 None

// 2. 从可空
var maybe = Maybe.From(nullableCustomer); // null → None,非 null → Some

// 3. 默认值
var empty = default(Maybe<Customer>);     // = None
```

### 判断 / 取值

```csharp
// HasValue / IsNone
if (maybe.HasValue) { ... }
if (maybe.IsNone)   { ... }

// 强制取值
var value = maybe.Value;  // ← 抛异常 if None

// 安全取值
var value = maybe.Or(defaultValue);
var value = maybe.Or(() => CreateDefault());

// 抛自定义异常
var value = maybe.OrThrow(() => new NotFoundException("用户不存在"));
```

### 模式匹配

```csharp
// 1. 副作用
maybe.Match(
    onSome: c => Console.WriteLine(c.Name),
    onNone: () => Console.WriteLine("无客户"));

// 2. 返回值
var display = maybe.Match(
    onSome: c => c.Name,
    onNone: () => "匿名");

// 3. 无返回
maybe.Match(
    onSome: c => SendWelcomeEmail(c),
    onNone: () => LogAnonymousVisit());
```

---

## 链式操作 (Map / Bind)

### Map:值 → 值

```csharp
Maybe<Customer> customerMaybe = ...;
Maybe<string> nameMaybe = customerMaybe.Map(c => c.Name);
//                   ↑ null 透传:customerMaybe.IsNone → nameMaybe.IsNone
```

### Bind:Maybe → Maybe (扁平化)

```csharp
Maybe<Order> orderMaybe = ...;
Maybe<Address> addressMaybe = orderMaybe
    .Bind(o => Maybe.From(o.ShippingAddress));
//    ↑ 如果 Order 没有 ShippingAddress,返回 None 而非嵌套 Maybe<Maybe<Address>>
```

### 多步链

```csharp
Maybe<OrderDetails> details = orderMaybe
    .Bind(o => Maybe.From(o.Customer))            // Order → Maybe<Customer>
    .Bind(c => Maybe.From(c.DefaultAddress))      // Customer → Maybe<Address>
    .Map(a => new OrderDetails(orderMaybe.Value, a)); // 终结为值

// 任一环为 None,整体为 None
```

### Tap:副作用(不改变 Maybe)

```csharp
orderMaybe
    .Tap(o => _logger.LogInformation("处理订单 {Id}", o.Id))
    .TapNone(() => _metrics.Increment("order_not_found"))
    .Map(o => o.CalculateTotal());
```

---

## 与 Result 模式协作

`Maybe.ToResult()` 让两种模式无缝转换:

```csharp
// 仓储返回 Maybe
public Maybe<Order> FindById(OrderId id)
{
    var o = _db.Orders.FirstOrDefault(o => o.Id == id);
    return Maybe.From(o);
}

// Handler 转 Result
public async Task<Result<OrderDto>> Handle(GetOrderQuery q, CancellationToken ct)
{
    return _repo.FindById(new OrderId(q.Id))
        .ToResult(new Error(ErrorType.NotFound, "order.not_found", "订单不存在。"))
        .Map(OrderMapper.ToDto);
}
```

### Result → Maybe

```csharp
// Result → Maybe(Result.IsSuccess → Some,否则 None)
Maybe<T> AsMaybe<T>(this Result<T> result) =>
    result.IsSuccess ? Maybe.Some(result.Value) : Maybe.None<T>();
```

---

## 仓储中的 Maybe

### 标准模式

```csharp
public interface IRepository<TEntity, TId> where TEntity : AggregateRoot<TId>
{
    Maybe<TEntity> FindById(TId id, CancellationToken ct = default);
    Task<Maybe<TEntity>> FindByIdAsync(TId id, CancellationToken ct = default);
}
```

### 实现

```csharp
public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _db;
    public OrderRepository(ApplicationDbContext db) => _db = db;

    public async Task<Maybe<Order>> FindByIdAsync(OrderId id, CancellationToken ct = default)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, ct);
        return Maybe.From(order);
    }
}
```

### 单值规约

```csharp
public interface ISingleResultSpecification<T>
{
    bool IsSatisfiedBy(T entity);
}

public async Task<Maybe<Order>> FirstOrDefaultAsync(ISpecification<Order> spec, CancellationToken ct)
{
    var query = SpecificationEvaluator.GetQuery(_db.Orders.AsQueryable(), spec);
    var order = await query.FirstOrDefaultAsync(ct);
    return Maybe.From(order);
}
```

---

## 最佳实践清单

### ✅ DO

1. **仓储 `GetById` 返回 `Maybe<T>`,不要返回 `T?`**
2. **查询方法返回 `Maybe<T>`,显式表达"可能找不到"**
3. **用 `Match` 强制两个分支处理**(编译期提示)
4. **链式操作用 `Map` / `Bind`**,而不是嵌套 `if`
5. **副作用用 `Tap`**,不改变 Maybe
6. **与 `Result` 互转**(`ToResult` / `AsMaybe`)
7. **领域层大量使用**(零依赖,纯值类型)
8. **测试用 `Should().BeOfType<Some<T>>()`** 或 `Match`

### ❌ DON'T

1. **不要在 Maybe 上加业务方法**(`OrderMaybe.Cancel()`)
2. **不要在 Maybe 中存 null** —— `Some(null)` 会被规范化为 `None`
3. **不要把 Maybe 序列化为 JSON**(目前不支持,DTO 用 DTO 字段)
4. **不要用 `default(Maybe<T>)` 显式构造** —— 用 `Maybe.None<T>()`
5. **不要忘记 `Bind` 链尾** —— 否则返回 `Maybe<Maybe<T>>` 编译错误
6. **不要在 Domain Event payload 中用 Maybe**(用 nullable 字段)

---

## 完整示例

### 场景:订单查询链

```csharp
// 1. 仓储返回 Maybe
public class OrderRepository : IOrderRepository
{
    public async Task<Maybe<Order>> FindByIdAsync(OrderId id, CancellationToken ct)
    {
        var o = await _db.Orders
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.Id == id, ct);
        return Maybe.From(o);
    }
}

// 2. Handler 链式处理
public sealed class GetOrderDetailsHandler : IRequestHandler<GetOrderDetailsQuery, Result<OrderDetailsDto>>
{
    private readonly IOrderRepository _orderRepo;
    private readonly ICustomerRepository _customerRepo;
    private readonly IMapper _mapper;

    public async Task<Result<OrderDetailsDto>> Handle(GetOrderDetailsQuery q, CancellationToken ct)
    {
        // 链式:Order → Customer → Address → DTO
        return await _orderRepo.FindByIdAsync(new OrderId(q.OrderId), ct)
            .ToResult(new Error(ErrorType.NotFound, "order.not_found", "订单不存在。"))
            .Bind(order => _customerRepo.FindByIdAsync(order.CustomerId, ct)
                .ToResult(new Error(ErrorType.NotFound, "customer.not_found", "客户不存在。")))
            .Bind(customer => Maybe.From(customer.DefaultAddress)
                .ToResult(new Error(ErrorType.NotFound, "address.not_found", "客户无默认地址。")))
            .Tap(addr => _logger.LogDebug("找到地址 {City}", addr.City))
            .Map(order => BuildDetails(order, customer, address));
    }
}

// 3. 调用方
var result = await _sender.Send(new GetOrderDetailsQuery(orderId));
result.Match(
    onSuccess: dto => Render(dto),
    onFailure: err => ShowError(err.Code));
```

### Maybe + 测试

```csharp
[Fact]
public void Maybe_Some_Should_HaveValue_True()
{
    var maybe = Maybe.Some(42);
    maybe.HasValue.Should().BeTrue();
    maybe.Value.Should().Be(42);
}

[Fact]
public void Maybe_None_Should_HaveValue_False()
{
    var maybe = Maybe.None<int>();
    maybe.HasValue.Should().BeFalse();
    maybe.Or(0).Should().Be(0);
}

[Fact]
public async Task FindByIdAsync_When_Not_Exists_Should_Return_None()
{
    var repo = new OrderRepository(_db);
    var result = await repo.FindByIdAsync(OrderId.New(), default);
    result.IsNone.Should().BeTrue();
}
```

---

## 与其他语言对比

| 语言 | 等价物 |
|------|--------|
| **F#** | `Option<'T>` |
| **Haskell** | `Maybe a` |
| **Rust** | `Option<T>` |
| **Swift** | `Optional<T>` |
| **Kotlin** | `T?` (但有强制处理) |
| **TypeScript** | `T \| undefined` + `strictNullChecks` |
| **Scala** | `Option[T]` |

> Maybe / Option 是**函数式编程的标配**,DDDJNet 把它引入 C#。

---

## 相关文档

- [Result 模式](./PATTERNS.md#result-模式)
- [仓储模式](./PATTERNS.md#仓储模式)
- [Specification 模式](./PATTERNS.md#规约模式)
- [单元测试](./TESTING.md)

---

**Made with ❤️ by DDDJNet Contributors**  
最后更新:2026-08-08
