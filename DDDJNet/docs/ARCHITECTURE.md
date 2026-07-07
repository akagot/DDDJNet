<div align="center">

# 📐 DDDJNet 架构详解

读懂这篇，你就掌握了 DDDJNet 的全部设计哲学

</div>

---

## 一、分层架构：谁依赖谁？

DDDJNet 采用经典的 **洋葱架构（Onion Architecture）**，核心原则只有一条：

> **依赖方向永远向内。内层不知道外层的存在。**

```
            外层                          内层
  Api  →  Infrastructure  →  Application  →  Domain
                                              ↑
                                          Shared（共享内核）
```

| 层 | 项目 | 职责 | 能依赖谁 |
|----|------|------|----------|
| **领域层** | `DDDJNet.Domain` | 表达业务概念与规则：聚合根、值对象、领域事件、仓储接口 | 仅 `Shared` |
| **应用层** | `DDDJNet.Application` | 编排业务用例：CQRS 命令/查询、校验、映射、管道行为 | `Domain`、`Shared` |
| **基础设施层** | `DDDJNet.Infrastructure` | 实现技术细节：EF Core、仓储实现、外部服务、拦截器 | `Domain`、`Application`、`Shared` |
| **表示层** | `DDDJNet.Api` | 对外暴露：HTTP 端点、异常处理、API 文档 | `Application`、`Infrastructure`、`Shared` |
| **共享内核** | `DDDJNet.Shared` | 跨层通用原语：Result、Error、规约、时间抽象 | 无（最内层） |

**为什么这样分？** 这样领域层（业务核心）完全不依赖任何框架和数据库，
你可以随时替换 EF Core 换成 Dapper、换 PostgreSQL 换 MongoDB，业务代码一行都不用改。

---

## 二、DDD 积木深度解读

### 1. 实体（Entity）

> 有唯一标识的对象。标识相同就是同一个对象，不管字段值怎么变。

```csharp
public abstract class Entity<TId> : IEquatable<Entity<TId>>
{
    public TId Id { get; protected set; }
    // 相等性只看 Id，不看字段值 —— 这是实体与值对象的本质区别
}
```

源码：[Entity.cs](../src/DDDJNet.Domain/SeedWork/Entity.cs)

### 2. 值对象（Value Object）

> 没有标识，靠"所有字段值"判定相等，且应当不可变。

典型例子：`Money`、`Email`、`Address`、`Sku`。

```csharp
public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;     // 这两个字段都相等
        yield return Currency;   // Money 才算相等
    }
}
```

**值对象的超能力**：让非法状态不可表达。一个 `Email` 对象一旦创建成功，就一定是合法邮箱——
你不可能在系统里找到一个"格式错误的 Email 实例"。

源码：[Money.cs](../src/DDDJNet.Domain/Ordering/Shared/Money.cs) · [Email.cs](../src/DDDJNet.Domain/Ordering/Customers/Email.cs)

### 3. 聚合根（Aggregate Root）

> 一组紧密相关对象的"门面"，外部只能通过它操作聚合内部，从而守护业务不变量。

DDDJNet 中所有聚合根继承 `AggregateRoot<TId>`，它还自动承载领域事件收集箱：

```csharp
public class Order : AggregateRoot<OrderId>, IAuditableEntity
{
    private readonly List<OrderItem> _items = [];   // 内部实体，外部只读
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    // 所有状态变更都走"表达意图"的方法，而不是暴露 setter
    public Result MarkAsPaid()
    {
        if (!Status.CanTransitionTo(OrderStatus.Paid))
            return Error.Conflict("order.invalid_transition", "状态不能这么转");
        Status = OrderStatus.Paid;
        RaiseDomainEvent(new OrderStatusChangedEvent(...));
        return Result.Success();
    }
}
```

**纪律**：不要绕过聚合根直接改 `OrderItem`。否则订单总价、状态等不变量就没人守了。

源码：[AggregateRoot.cs](../src/DDDJNet.Domain/SeedWork/AggregateRoot.cs) · [Order.cs](../src/DDDJNet.Domain/Ordering/Orders/Order.cs)

### 4. 领域事件（Domain Event）

> 表示"领域中已经发生的重要事情"。聚合根产生事件，基础设施负责发布，订阅方各干各的。

```
Order.RaiseDomainEvent(...)  →  仓储保存  →  拦截器用 MediatR 发布  →  EventHandler 订阅
   (领域层)                      (基础设施)      (基础设施)              (应用/表示层)
```

领域层只管"喊一声发生了什么"，至于发邮件、扣库存、写统计——那些副作用完全不耦合在领域里。

源码：[IDomainEvent.cs](../src/DDDJNet.Domain/SeedWork/IDomainEvent.cs) · [拦截器](../src/DDDJNet.Infrastructure/Persistence/Interceptors/DomainEventDispatchInterceptor.cs)

### 5. 仓储（Repository）

> 聚合根的"集合"抽象。领域层定义接口（我要什么能力），基础设施层实现（用 EF Core 怎么做）。

这是**依赖倒置**的典型应用：领域层不依赖 EF Core，而是基础设施层依赖领域层的接口。

源码：[IRepository.cs](../src/DDDJNet.Domain/SeedWork/IRepository.cs) · [Repository 实现](../src/DDDJNet.Infrastructure/Persistence/Repositories/Repository.cs)

### 6. 规约模式（Specification）

> 把"业务规则"封装成可组合、可复用的对象，领域层和仓储层通用同一套规则。

```csharp
var activeAndInStock = Specification.For<Product>(p => p.IsActive)
    .And(Specification.For<Product>(p => p.Stock > 0));

var products = await _repo.FindAsync(activeAndInStock);
```

源码：[Specification.cs](../src/DDDJNet.Shared/Specifications/Specification.cs)

### 7. 智能枚举（Enumeration）

> 比原生 `enum` 强大：可以携带行为和属性。状态机首选。

```csharp
public sealed class OrderStatus : Enumeration<OrderStatus>
{
    public static readonly OrderStatus Pending = new("Pending", 1, canBeCancelled: true);
    // ...
    public bool CanBeCancelled { get; }  // 原生 enum 做不到：携带业务规则
    public bool CanTransitionTo(OrderStatus target) { ... }  // 状态机逻辑收口在这里
}
```

源码：[Enumeration.cs](../src/DDDJNet.Domain/SeedWork/Enumeration.cs) · [OrderStatus.cs](../src/DDDJNet.Domain/Ordering/Orders/OrderStatus.cs)

### 8. 强类型 Id

> 用 `OrderId`、`ProductId` 替代裸 `Guid`，编译期就防住"把 customerId 当 orderId 传"的低级错误。

```csharp
public readonly record struct OrderId
{
    public Guid Value { get; }
    public static OrderId New() => new(Guid.NewGuid());
}
```

源码：[OrderId.cs](../src/DDDJNet.Domain/Ordering/Orders/OrderId.cs)

---

## 三、应用层：CQRS + 管道

### CQRS（命令查询职责分离）

- **Command**（命令）：改变状态，如 `CreateOrderCommand`，通过 `IRequestHandler` 处理。
- **Query**（查询）：只读，如 `GetOrderByIdQuery`，同样走 MediatR 管道。

好处：读写职责清晰分离，未来要做读写分离、缓存、事件溯源都有地基。

### 管道行为（Pipeline Behaviors）

MediatR 的管道像洋葱皮，每个请求依次穿过：

```
请求 → [异常兜底] → [日志] → [校验] → Handler → [校验] → [日志] → [异常兜底] → 响应
```

- `UnhandledExceptionBehavior`：兜住未知异常，记日志后重新抛出
- `LoggingBehavior`：自动记录请求/耗时
- `ValidationBehavior`：自动用 FluentValidation 校验请求

源码：[Behaviors/](../src/DDDJNet.Application/Common/Behaviors/)

---

## 四、错误处理：Result 模式

DDDJNet 不用异常表达"业务失败"，而是用 `Result<T>` + `Error`：

```csharp
// 领域层
public Result DeductStock(int quantity)
{
    if (Stock < quantity)
        return Error.Conflict("product.insufficient_stock", "库存不足");
    Stock -= quantity;
    return Result.Success();
}

// 应用层
var result = product.DeductStock(qty);
if (result.IsFailure)
    return result.Error;  // 顺着 Result 链路返回

// API 层：Error.Type 自动映射成 HTTP 状态码
NotFound → 404 · Conflict → 409 · Validation → 400 · Unauthorized → 401
```

源码：[Result.cs](../src/DDDJNet.Shared/Common/Result.cs) · [Error.cs](../src/DDDJNet.Shared/Common/Error.cs)

---

## 五、基础设施层亮点

### 领域事件自动分发

`DomainEventDispatchInterceptor` 在 `SaveChangesAsync` 时自动扫描所有聚合根的领域事件，
通过 MediatR 发布后清空——领域层零感知。

### 值对象持久化

- `Money` → EF Core **复杂属性**（ComplexProperty），存为 amount + currency 两列
- `Email`/`Sku` → **值转换器**（HasConversion），存为字符串
- `Address` → **拥有类型**（OwnsOne）
- 强类型 Id → **值转换器**，存为 Guid

### 仓储自动注册

用 Scrutor 扫描程序集，所有 `IRepository<,>` 实现自动配对接口，零手写注册。

源码：[DependencyInjection.cs](../src/DDDJNet.Infrastructure/DependencyInjection.cs)

---

## 六、想加一个新业务模块？

以"加一个优惠券模块"为例：

1. **领域层** `Domain/Ordering/Coupons/`：定义 `Coupon` 聚合根、`CouponCode` 值对象、`ICouponRepository` 接口
2. **应用层** `Application/Ordering/Coupons/`：写 `CreateCouponCommand` + Handler + Validator + DTO
3. **基础设施层** `Infrastructure/Persistence/Configurations/`：加 `CouponConfiguration`；`Repositories/` 加 `CouponRepository`
4. **API 层** `Api/Endpoints/CouponEndpoints.cs`：加端点，在 `Program.cs` 调 `app.MapCouponEndpoints()`

每层各司其职，新增模块不影响已有代码——这就是 DDD 分层带来的可维护性红利。

---

<div align="center">

⬅️ [返回 README](../README.md) · 🏃 [快速上手](./GETTING-STARTED.md)

</div>
