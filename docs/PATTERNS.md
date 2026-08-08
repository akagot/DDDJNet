<div align="center">

# 🧩 DDDJNet 战术模式完全手册

### 20 个核心 DDD 战术模式 · 完整 C# 14 实现 · 可直接落地的"模式字典"

[⬅️ 返回 README](../README.md) · [📐 架构详解](./ARCHITECTURE.md) · [🎯 最佳实践](./BEST-PRACTICES.md) · [🛰️ 微服务与 Saga](./MICROSERVICES.md)

</div>

---

## 0. 阅读对象 & 使用方法

> 这本手册是 DDDJNet 的"模式百科全书"，针对 **.NET 8 / 9 / 10** 与 **C# 12/13/14** 编写。
> 每个模式都按"四段式 + 一图"组织：**意图 → 完整代码 → 反模式 → 相关模式 → DDDJNet 位置 → Mermaid 图**。
>
> 适用人群：领域驱动设计（DDD）实践者、.NET 后端架构师、追求长期可维护性的研发团队。
>
> **约定**：本手册所有代码遵循 DDDJNet 编码风格——文件 scoped namespace、nullable reference types 开启、聚合根方法返回 `Result`、记录类型优先。完整代码可直接复制到 `.cs` 文件中运行（需要 `DDDJNet.Domain` + `DDDJNet.Shared` 两个项目）。

### 20 个战术模式速查表

| # | 中文名 | English | 类别 | DDDJNet 入口 |
|---|--------|---------|------|--------------|
| 1 | 实体 | Entity | 基础 | `Domain/SeedWork/Entity.cs` |
| 2 | 值对象 | Value Object | 基础 | `Domain/SeedWork/ValueObject.cs` |
| 3 | 聚合根 | Aggregate Root | 基础 | `Domain/SeedWork/AggregateRoot.cs` |
| 4 | 领域事件 | Domain Event | 通信 | `Domain/SeedWork/DomainEvent.cs` |
| 5 | 集成事件 | Integration Event | 通信 | `Domain/SeedWork/IntegrationEvent.cs` |
| 6 | 仓储 | Repository | 持久化 | `Domain/SeedWork/IRepository.cs` |
| 7 | 规约模式 | Specification | 查询 | `Shared/Specifications/Specification.cs` |
| 8 | 智能枚举 | Enumeration | 基础 | `Domain/SeedWork/Enumeration.cs` |
| 9 | 强类型 Id | Strongly-Typed Id | 基础 | `Domain/SeedWork/IStronglyTypedId.cs` |
| 10 | Result 模式 | Result Pattern | 错误处理 | `Shared/Common/Result.cs` |
| 11 | CQRS | CQRS | 应用 | `Application/Common/Behaviors/*` |
| 12 | Outbox 模式 | Outbox | 通信 | `Infrastructure/Outbox/*` |
| 13 | Saga 模式 | Saga | 流程 | 状态机 + Outbox 配合 |
| 14 | 领域服务 | Domain Service | 基础 | 跨聚合纯函数 |
| 15 | 应用服务 | Application Service | 应用 | `Application/*/Commands.cs` |
| 16 | 工厂方法 | Factory | 创建 | 静态 `Create` 工厂 |
| 17 | 策略模式 | Strategy | 行为 | 接口 + 多实现 |
| 18 | 规约求值器 | Specification Evaluator | 持久化 | `Infrastructure/Persistence/EfSpecificationEvaluator.cs` |
| 19 | 工作单元 | Unit of Work | 持久化 | `Domain/SeedWork/IRepository.cs`（`IUnitOfWork`） |
| 20 | AOP / Decorator | Pipeline Behavior | 横切 | `Application/Common/Behaviors/*` |

---

## 1. 实体（Entity）

### 1.1 意图（Intent）

**实体** 是 DDD 中具有**唯一标识（Identity）** 和**生命周期**的对象。标识在创建时确定，跨时间跨状态保持稳定；两个实体即使所有字段值都不同，只要 Id 相同就是同一个实体；反之即使所有字段完全相同，Id 不同就不是同一个。这是实体与值对象最核心的区别。

实体的关键职责是承载**行为**——业务操作不是通过外部 Service 改属性，而是在实体内部以"业务动词"的形式体现（如 `Order.Cancel()`、`InventoryItem.Reserve(qty)`）。这样**不变量（Invariant）** 就有唯一守护者，谁也不能绕过。

### 1.2 适用场景（When to use）

- 对象有明确的"独立生命"，跨多个业务操作存在（订单、用户、产品）。
- 需要**变更追踪**（EF Core 的 `Change Tracker` 依赖引用相等）。
- 不同实例即便字段一致，也代表不同业务对象（两个 Customer 名字都叫"张三"但 Id 不同）。
- 需要通过 Id 跨进程、跨服务传递。

不适用：纯描述性数据（Money、Email、Address）请用值对象。

### 1.3 完整 C# 14 代码

```csharp
// 文件：DDDJNet.Domain/SeedWork/Entity.cs
namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 实体基类。DDD 中"实体"=有唯一标识、标识相等即相等（而不是靠字段值）。
/// </summary>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    public TId Id { get; protected set; } = default!;
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }

    public bool Equals(Entity<TId>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return GetType() == other.GetType()
            && EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => Equals(obj as Entity<TId>);
    public override int GetHashCode() =>
        EqualityComparer<TId>.Default.GetHashCode(Id);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) =>
        left?.Equals(right) ?? right is null;
    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) =>
        !(left == right);
}

// ------------------------------------------------------------------
// 领域实体示例：Customer
// ------------------------------------------------------------------
public sealed class Customer : Entity<CustomerId>
{
    public Email Email { get; private set; } = default!;
    public string DisplayName { get; private set; } = string.Empty;
    public CustomerStatus Status { get; private set; } = CustomerStatus.Active;

    // EF Core 需要的私有构造
    private Customer() { }

    // 工厂：业务规则收口
    public static Result<Customer> Register(
        CustomerId id, Email email, string displayName, IDateTimeProvider clock)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            return Error.Validation("customer.name.required", "客户名不能为空");

        var customer = new Customer
        {
            Id = id,
            Email = email,
            DisplayName = displayName.Trim(),
            CreatedOn = clock.UtcNow
        };
        return Result.Success(customer);
    }

    public Result ChangeEmail(Email newEmail, IDateTimeProvider clock)
    {
        if (newEmail == Email)
            return Error.Validation("customer.email.same", "新邮箱与旧邮箱相同");

        Email = newEmail;
        UpdatedOn = clock.UtcNow;
        return Result.Success();
    }

    public void Deactivate(IDateTimeProvider clock)
    {
        Status = CustomerStatus.Inactive;
        UpdatedOn = clock.UtcNow;
    }
}
```

### 1.4 反模式（When NOT to use）

- ❌ **用 record 标记 EF Core 实体**——record 默认 `init`-only，EF Core 无法完成属性级更新；且 record 的值相等会破坏 `Change Tracker`。
- ❌ **暴露公开 setter**——`public string Name { get; set; }` 让任何上层都能改，破坏封装，绕开不变量。
- ❌ **用 `int` 自增 Id 作为业务标识**——分布式环境、合并、迁移都会出问题；改用 `Guid` 或强类型 Id。
- ❌ **实体里塞大量业务逻辑到 Application Service**——Service 应该编排流程，规则归实体。
- ❌ **两个不同类型的实体比较**——`Order == OrderLine` 即使 Id 类型相同也不应相等（基类的 `GetType() == other.GetType()` 已保护）。

### 1.5 相关模式

- **值对象**：与实体相对，用于描述不可变的"度量"。
- **聚合根**：实体的"超级形态"，是一个聚合的入口。
- **强类型 Id**：实体标识的"防混用"包装。
- **仓储**：负责加载/持久化实体。

### 1.6 DDDJNet 中的位置

- 基类：[`src/DDDJNet.Domain/SeedWork/Entity.cs`](../src/DDDJNet.Domain/SeedWork/Entity.cs)
- 示例实体：[`src/DDDJNet.Domain/Ordering/Customers/Customer.cs`](../src/DDDJNet.Domain/Ordering/Customers/Customer.cs)
- 测试：[`tests/DDDJNet.Tests/OrderAggregateTests.cs`](../tests/DDDJNet.Tests/OrderAggregateTests.cs)

### 1.7 Mermaid 图

```mermaid
classDiagram
    class Entity~TId~ {
        <<abstract>>
        +TId Id
        +DateTime CreatedOn
        +DateTime? UpdatedOn
        +Equals(Entity~TId~) bool
        +GetHashCode() int
    }
    class Customer {
        -Email Email
        -string DisplayName
        -CustomerStatus Status
        +Register(...) Result~Customer~
        +ChangeEmail(Email) Result
        +Deactivate() void
    }
    class Order {
        -Money Total
        -List~OrderItem~ _items
        +IReadOnlyCollection~OrderItem~ Items
        +Place() Result~Order~
        +Cancel() Result
    }
    Entity~TId~ <|-- Customer
    Entity~TId~ <|-- Order
```

---

## 2. 值对象（Value Object）

### 2.1 意图（Intent）

**值对象** 是 DDD 中**没有标识**、**不可变**、**按字段值判定相等**的对象。`Money(100, CNY)` 等于另一个 `Money(100, CNY)`，它们"是谁"无所谓，关键是"是什么"。值对象强调**描述性**而非**身份性**，是"用类型表达概念"的利器。

值对象的不可变性意味着：一旦创建，状态就不变；任何"修改"都返回新对象。这让它天生**线程安全**、**可缓存**、**可哈希**。在 DDDJNet 中，我们优先用 `readonly record struct` 实现（栈分配、零分配拷贝、值语义），辅以 `ValueObject` 抽象基类（用于复杂 VO 与 EF Core 映射）。

### 2.2 适用场景（When to use）

- 度量与描述：`Money`、`Temperature`、`DateRange`。
- 身份标识的一部分：地址（Address）、人名（PersonName）。
- 复合校验：邮箱（Email）、SKU、电话号码——把"格式校验"封进类型。
- **集合元素**：地图上的坐标点。
- 一组属性的语义组合：经纬度、坐标、向量。

不适用：跨多个业务操作保留身份的对象（Customer、Order）。

### 2.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/Ordering/Shared/Money.cs
namespace DDDJNet.Domain.Ordering.Shared;

/// <summary>金额值对象。币种一致才能相加。</summary>
public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency) => new(0m, currency);

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("币种不一致，无法相加");
        return new Money(Amount + other.Amount, Currency);
    }

    public static Money operator +(Money a, Money b) => a.Add(b);
    public static bool operator >(Money a, Money b) =>
        a.Currency == b.Currency && a.Amount > b.Amount;
    public static bool operator <(Money a, Money b) =>
        a.Currency == b.Currency && a.Amount < b.Amount;
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Domain/Ordering/Customers/Email.cs
// ------------------------------------------------------------------
public sealed record Email
{
    public string Value { get; }

    private Email(string value) => Value = value;

    public static Result<Email> Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return Error.Validation("email.required", "邮箱不能为空");
        if (!raw.Contains('@') || raw.Length > 254)
            return Error.Validation("email.format", $"邮箱 '{raw}' 格式不合法");
        return new Email(raw.ToLowerInvariant());
    }

    public override string ToString() => Value;
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Domain/Ordering/Customers/Address.cs（嵌入 VO）
// ------------------------------------------------------------------
public sealed record Address(
    string Country,
    string Province,
    string City,
    string Street,
    string ZipCode)
{
    public static Result<Address> Create(
        string country, string province, string city, string street, string zip)
    {
        if (string.IsNullOrWhiteSpace(country))
            return Error.Validation("address.country.required", "国家不能为空");
        if (string.IsNullOrWhiteSpace(city))
            return Error.Validation("address.city.required", "城市不能为空");
        return new Address(country, province, city, street, zip);
    }
}

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Domain/Ordering/Products/Sku.cs（Vogen 风格）
// ------------------------------------------------------------------
[ValueObject<string>(conversions: Conversions.EfCoreValueConverter)]
public partial class Sku
{
    public static readonly Sku Empty = new(string.Empty);
    private static Validation Validate(string v) =>
        v.Length is >= 6 and <= 32 && v.All(c => char.IsLetterOrDigit(c) || c == '-')
            ? Validation.Ok
            : Validation.Invalid("SKU 必须是 6-32 位字母数字或短横线");
}
```

### 2.4 反模式（When NOT to use）

- ❌ **值对象带 Id**——一旦有 Id，就退化为实体。
- ❌ **暴露公开 setter 或可变集合**——破坏不可变性。
- ❌ **在值对象里塞行为调用外部服务**（如发 HTTP、调数据库）——VO 应该是纯计算。
- ❌ **用作 EF Core 实体的主键类型**（除非用 Vogen 强类型 Id）——EF Core 8 起 `record struct` 已被支持，但优先用专用强类型 Id。
- ❌ **大量 VO 字段**——VO 是"小而美"的；超过 5-6 个字段说明你应该拆成多个 VO。

### 2.5 相关模式

- **实体**：相对概念。
- **强类型 Id**：一种特殊的 VO（无业务方法，仅有标识）。
- **工厂方法**：VO 通常通过 `Create` 工厂创建，返回 `Result<T>`。
- **Result 模式**：VO 创建失败时返回 `Error`。

### 2.6 DDDJNet 中的位置

- 抽象基类：[`src/DDDJNet.Domain/SeedWork/ValueObject.cs`](../src/DDDJNet.Domain/SeedWork/ValueObject.cs)
- 货币：[`src/DDDJNet.Domain/Ordering/Shared/Money.cs`](../src/DDDJNet.Domain/Ordering/Shared/Money.cs)
- 邮箱：[`src/DDDJNet.Domain/Ordering/Customers/Email.cs`](../src/DDDJNet.Domain/Ordering/Customers/Email.cs)
- 地址：[`src/DDDJNet.Domain/Ordering/Customers/Address.cs`](../src/DDDJNet.Domain/Ordering/Customers/Address.cs)
- SKU：[`src/DDDJNet.Domain/Ordering/Products/Sku.cs`](../src/DDDJNet.Domain/Ordering/Products/Sku.cs)

### 2.7 Mermaid 图

```mermaid
classDiagram
    class ValueObject {
        <<abstract>>
        +Equals(object) bool
        +GetHashCode() int
        #GetEqualityComponents() IEnumerable~object~
    }
    class Money {
        +decimal Amount
        +string Currency
        +Add(Money) Money
    }
    class Email {
        -string Value
        +Create(string) Result~Email~
    }
    class Address {
        +string Country
        +string Province
        +string City
        +string Street
        +string ZipCode
        +Create(...) Result~Address~
    }
    class Sku {
        <<Vogen>>
        +string Value
        +Validate(string) Validation
    }
    ValueObject <|-- Email
    ValueObject <|-- Address
    Money ..|> IEquatable~Money~
```

---

## 3. 聚合根（Aggregate Root）

### 3.1 意图（Intent）

**聚合** 是一组紧密相关的对象（实体 + 值对象），它们被作为一个整体被加载、修改、持久化。**聚合根** 是这个整体的"门面"——外部只能通过它来操作内部成员，从而保证**事务一致性**与**不变量（Invariant）**。

聚合根的边界由"必须强一致的业务规则"决定。例如：`Order`（聚合根） + `OrderItem`（内部实体） + `ShippingAddress`（值对象）——订单的总价、所有行的合法性，必须在同一事务内完成；不允许"创建了 OrderItem 但没绑 Order"。

跨聚合只通过**Id 引用**，不通过对象引用。`Order.CustomerId` 而不是 `Order.Customer`——避免"加载一个 Order 把整个 Customer 树都拉进来"。

### 3.2 适用场景（When to use）

- 一组对象必须**同时**满足一组业务规则（订单 + 订单行 + 总价约束）。
- 一组对象必须**同时**持久化、**同时**加载。
- 一组对象的生命周期强绑定（"删除订单"必须连带删除所有行）。

不适用：可以独立存在的实体（Customer 与 Address 可以分开存）；可以用最终一致性的跨服务调用替代的场景。

### 3.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/SeedWork/AggregateRoot.cs
namespace DDDJNet.Domain.SeedWork;

public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    protected void RaiseDomainEvent(IDomainEvent @event) => _domainEvents.Add(@event);
    public void ClearDomainEvents() => _domainEvents.Clear();
}

public interface IAggregateRoot
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Domain/Ordering/Orders/Order.cs
// ------------------------------------------------------------------
using DDDJNet.Domain.SeedWork;

public sealed class Order : AggregateRoot<OrderId>
{
    public CustomerId CustomerId { get; private set; } = default!;
    public OrderStatus Status { get; private set; } = default!;
    public Money Total { get; private set; }
    public Address ShippingAddress { get; private set; } = default!;
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private readonly List<OrderItem> _items = [];
    private readonly IDateTimeProvider _clock;

    // EF Core
    private Order() { _clock = null!; Total = Money.Zero("CNY"); }

    private Order(
        OrderId id, CustomerId customerId, Address shipping,
        IDateTimeProvider clock, Money? total = null)
    {
        Id = id;
        CustomerId = customerId;
        ShippingAddress = shipping;
        _clock = clock;
        Total = total ?? Money.Zero("CNY");
        CreatedOn = clock.UtcNow;
    }

    public static Result<Order> Place(
        OrderId id, CustomerId customerId, Address shipping,
        IEnumerable<OrderItemDraft> drafts, IDateTimeProvider clock)
    {
        if (!drafts.Any())
            return Error.Validation("order.items.empty", "订单至少需要一个商品");

        var order = new Order(id, customerId, shipping, clock);
        foreach (var draft in drafts)
        {
            var lineResult = OrderItem.Create(draft, clock);
            if (lineResult.IsFailure) return lineResult.Error;
            order._items.Add(lineResult.Value);
        }
        order.RecalculateTotal();
        order.RaiseDomainEvent(new OrderPlacedEvent(id, customerId, order.Total));
        return order;
    }

    public Result MarkAsPaid(IDateTimeProvider clock)
    {
        if (Status != OrderStatus.Pending)
            return Error.Conflict("order.status.invalid",
                $"订单 {Id} 当前状态 {Status}，无法标记为已支付");
        Status = OrderStatus.Paid;
        UpdatedOn = clock.UtcNow;
        RaiseDomainEvent(new OrderPaidEvent(Id, Total));
        return Result.Success();
    }

    public Result Cancel(string reason, IDateTimeProvider clock)
    {
        if (Status is OrderStatus.Shipped or OrderStatus.Completed)
            return Error.Conflict("order.cancel.forbidden",
                $"订单 {Id} 已发货或已完成，无法取消");
        Status = OrderStatus.Cancelled;
        UpdatedOn = clock.UtcNow;
        RaiseDomainEvent(new OrderCancelledEvent(Id, reason));
        return Result.Success();
    }

    private void RecalculateTotal()
    {
        Total = _items.Count == 0
            ? Money.Zero("CNY")
            : _items.Select(i => i.Subtotal).Aggregate((a, b) => a + b);
    }
}

public sealed record OrderItemDraft(Sku Sku, int Quantity, Money UnitPrice);

public sealed class OrderItem : Entity<OrderItemId>
{
    public Sku Sku { get; private set; } = default!;
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }
    public Money Subtotal => UnitPrice * Quantity;

    private OrderItem() { }

    internal static Result<OrderItem> Create(OrderItemDraft d, IDateTimeProvider clock)
    {
        if (d.Quantity <= 0)
            return Error.Validation("orderitem.qty.invalid", "数量必须为正");
        if (d.UnitPrice.Amount <= 0)
            return Error.Validation("orderitem.price.invalid", "单价必须为正");
        return new OrderItem
        {
            Id = OrderItemId.New(),
            Sku = d.Sku,
            Quantity = d.Quantity,
            UnitPrice = d.UnitPrice,
            CreatedOn = clock.UtcNow
        };
    }
}
```

### 3.4 反模式（When NOT to use）

- ❌ **聚合根之间通过对象引用耦合**——`order.Customer.Name` 这样的导航必然导致性能与并发灾难。永远用 Id 引用。
- ❌ **聚合根里有"上帝方法"**——一个 `Order.Process()` 干了 10 件事，应拆为 `Place / MarkAsPaid / Ship / Cancel`。
- ❌ **聚合过大**——一个 Order 包含 50 个字段、20 个集合，事务冲突率会飙升。**经验法则**：聚合内的成员数 ≤ 10。
- ❌ **直接 `_dbContext.Orders.Add(item)` 添加内部实体**——只能 `Add` 聚合根，内部实体随根级联。
- ❌ **通过 `List<T>` 公开 setter**——`public List<OrderItem> Items { get; set; }` 让任何上层都能 `Add/Remove`，绕开不变量。

### 3.5 相关模式

- **实体**：聚合根是特殊的实体。
- **领域事件**：聚合根在状态变更时 `RaiseDomainEvent`。
- **仓储**：只对聚合根提供仓储。
- **Result 模式**：聚合根方法返回 `Result` 表达成败。

### 3.6 DDDJNet 中的位置

- 基类：[`src/DDDJNet.Domain/SeedWork/AggregateRoot.cs`](../src/DDDJNet.Domain/SeedWork/AggregateRoot.cs)
- 订单：[`src/DDDJNet.Domain/Ordering/Orders/Order.cs`](../src/DDDJNet.Domain/Ordering/Orders/Order.cs)
- 库存：[`src/DDDJNet.Domain/Inventory/Items/InventoryItem.cs`](../src/DDDJNet.Domain/Inventory/Items/InventoryItem.cs)
- 优惠券：[`src/DDDJNet.Domain/Coupons/Coupon.cs`](../src/DDDJNet.Domain/Coupons/Coupon.cs)
- 测试：[`tests/DDDJNet.Tests/OrderAggregateTests.cs`](../tests/DDDJNet.Tests/OrderAggregateTests.cs)

### 3.7 Mermaid 图

```mermaid
classDiagram
    class AggregateRoot~TId~ {
        <<abstract>>
        -List~IDomainEvent~ _domainEvents
        +IReadOnlyCollection DomainEvents
        #RaiseDomainEvent(IDomainEvent)
        +ClearDomainEvents()
    }
    class Entity~TId~ {
        <<abstract>>
        +TId Id
        +DateTime CreatedOn
    }
    class Order {
        -CustomerId CustomerId
        -OrderStatus Status
        -Money Total
        -List~OrderItem~ _items
        +IReadOnlyCollection Items
        +Place() Result~Order~
        +MarkAsPaid() Result
        +Cancel() Result
    }
    class OrderItem {
        -Sku Sku
        -int Quantity
        -Money UnitPrice
    }
    class Address {
        <<ValueObject>>
    }
    Entity~TId~ <|-- AggregateRoot~TId~
    AggregateRoot~TId~ <|-- Order
    Order "1" *-- "many" OrderItem : contains
    Order "1" *-- "1" Address : shipping
```

---

## 4. 领域事件（Domain Event）

### 4.1 意图（Intent）

**领域事件** 是领域中"已经发生的、对业务有意义的事情"。它的本质是**进程内解耦**：聚合根产生事件 → 基础设施层在事务提交后通过 MediatR `INotification` 派发 → 多个 `INotificationHandler` 并行处理副作用（发邮件、写日志、调用其他 BC 的本地方法等）。

领域事件**不强求分布式投递**——它在同一进程、同一 Bounded Context 内完成，传输是 in-memory 派发。如果需要跨进程，请用**集成事件**。事件命名一律用**过去时**：`OrderPlaced`、`PaymentCaptured`、`InventoryReserved`，强调"事情已经发生"。

### 4.2 适用场景（When to use）

- 一个业务动作完成后，需要触发多个**进程内**副作用（发邮件 + 写日志 + 更新读模型）。
- 聚合根之间需要协作，但又不希望直接相互引用。
- 想给"过去的业务事实"留下审计/可追溯记录。

不适用：跨服务通知（请用集成事件）；必须**强一致**的下游操作（请在聚合根方法内直接完成）。

### 4.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/SeedWork/IDomainEvent.cs
using MediatR;

namespace DDDJNet.Domain.SeedWork;

public interface IDomainEvent : INotification
{
    DateTime OccurredOn { get; }
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Domain/SeedWork/DomainEvent.cs
// ------------------------------------------------------------------
public abstract record DomainEvent : IDomainEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Domain/Ordering/Orders/Events/OrderEvents.cs
// ------------------------------------------------------------------
public sealed record OrderPlacedEvent(
    OrderId OrderId, CustomerId CustomerId, Money Total) : DomainEvent;

public sealed record OrderPaidEvent(OrderId OrderId, Money Total) : DomainEvent;

public sealed record OrderCancelledEvent(
    OrderId OrderId, string Reason) : DomainEvent;

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Application/EventHandlers/OrderEventHandlers.cs
// ------------------------------------------------------------------
public sealed class SendOrderConfirmationEmail
    : INotificationHandler<OrderPlacedEvent>
{
    private readonly IEmailSender _email;
    public SendOrderConfirmationEmail(IEmailSender email) => _email = email;

    public async Task Handle(
        OrderPlacedEvent e, CancellationToken ct) =>
        await _email.SendAsync(
            to: $"customer-{e.CustomerId.Value}@example.com",
            subject: $"订单 {e.OrderId.Value} 已下单",
            body: $"订单总额 {e.Total.Amount} {e.Total.Currency}",
            ct);
}

public sealed class UpdateInventoryOnOrderPlaced
    : INotificationHandler<OrderPlacedEvent>
{
    private readonly IInventoryService _inventory;
    public UpdateInventoryOnOrderPlaced(IInventoryService inv) => _inventory = inv;

    public Task Handle(OrderPlacedEvent e, CancellationToken ct) =>
        _inventory.ReserveForOrderAsync(e.OrderId, ct);
}

// ------------------------------------------------------------------
// 文件 5：基础设施拦截器 - 事务提交后派发
// ------------------------------------------------------------------
public sealed class DomainEventDispatcher
{
    private readonly IMediator _mediator;
    public DomainEventDispatcher(IMediator mediator) => _mediator = mediator;

    public async Task DispatchAsync(
        IEnumerable<IDomainEvent> events, CancellationToken ct)
    {
        foreach (var @event in events)
            await _mediator.Publish(@event, ct);
    }
}
```

### 4.4 反模式（When NOT to use）

- ❌ **把领域事件当 DTO 传**——事件是"已发生的过去时事实"，不是命令。
- ❌ **事件处理器里再写业务规则**——处理器只做副作用（IO、通知、缓存失效），不判定业务。
- ❌ **在事件处理器里抛异常导致外层回滚**——领域事件**先**于事务提交才派发，不存在回滚概念；用 try/catch + 日志隔离。
- ❌ **跨服务用领域事件**——必须用集成事件 + Outbox。
- ❌ **事件订阅者之间隐式依赖**——`HandlerA` 依赖 `HandlerB` 先跑完，要明确先后顺序请用 Saga 或显式链。

### 4.5 相关模式

- **集成事件**：跨服务版本。
- **Outbox**：保证事件不丢的"备胎"。
- **聚合根**：事件源。
- **CQRS**：事件常作为读模型更新的触发器。

### 4.6 DDDJNet 中的位置

- 接口：[`src/DDDJNet.Domain/SeedWork/IDomainEvent.cs`](../src/DDDJNet.Domain/SeedWork/IDomainEvent.cs)
- 基类：[`src/DDDJNet.Domain/SeedWork/DomainEvent.cs`](../src/DDDJNet.Domain/SeedWork/DomainEvent.cs)
- 事件定义：[`src/DDDJNet.Domain/Ordering/Orders/Events/OrderEvents.cs`](../src/DDDJNet.Domain/Ordering/Orders/Events/OrderEvents.cs)
- 派发拦截器：[`src/DDDJNet.Infrastructure/Persistence/Interceptors/DomainEventDispatchInterceptor.cs`](../src/DDDJNet.Infrastructure/Persistence/Interceptors/DomainEventDispatchInterceptor.cs)
- 处理器：[`src/DDDJNet.Api/EventHandlers/OrderEventHandlers.cs`](../src/DDDJNet.Api/EventHandlers/OrderEventHandlers.cs)

### 4.7 Mermaid 图

```mermaid
sequenceDiagram
    participant Client
    participant CommandHandler
    participant Aggregate as Order (Aggregate)
    participant Repo as IOrderRepository
    participant UoW as DbContext (UoW)
    participant Dispatcher as DomainEventDispatcher
    participant Mediator as IMediator
    participant H1 as EmailHandler
    participant H2 as InventoryHandler

    Client->>CommandHandler: PlaceOrder cmd
    CommandHandler->>Aggregate: Order.Place(...)
    Aggregate->>Aggregate: RaiseDomainEvent(OrderPlacedEvent)
    CommandHandler->>Repo: AddAsync(order)
    Repo->>UoW: SaveChangesAsync
    UoW-->>CommandHandler: ok
    UoW->>Dispatcher: Dispatch(DomainEvents)
    Dispatcher->>Mediator: Publish(event)
    par 并行派发
        Mediator->>H1: Handle
        Mediator->>H2: Handle
    end
```

---

## 5. 集成事件（Integration Event）

### 5.1 意图（Intent）

**集成事件** 是跨 Bounded Context、跨微服务传递的业务消息。与领域事件的核心区别是**传输介质**与**可靠性要求**：领域事件 in-memory 派发，集成事件**必须落库（Outbox）** 再投递到消息中间件（RabbitMQ、Kafka、Service Bus），并保证**至少一次投递 + 消费者幂等**。

集成事件是"公开契约"——一旦发布，schema 演进会破坏所有订阅者，因此必须包含 `EventId`（去重）、`OccurredOn`（时序）、`EventType`（路由/反序列化）以及 `SourceService`、`Version`、`CorrelationId`（分布式追踪）等元数据。

### 5.2 适用场景（When to use）

- 一个 Bounded Context 的业务事实需要被**其它服务**知道（订单已下单 → 库存服务要锁库存 → 通知服务要发短信）。
- 需要**最终一致性**而非强一致。
- 跨语言、跨团队的解耦通信。
- 异步处理耗时操作（PDF 生成、邮件、视频转码）。

不适用：同进程内的副作用（请用领域事件）；需要立即同步结果的查询（请用 HTTP/gRPC 同步调用）。

### 5.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/SeedWork/IntegrationEvent.cs
namespace DDDJNet.Domain.SeedWork;

public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
    string EventType { get; }
    string SourceService { get; }
    int Version { get; }
}

public abstract record IntegrationEvent : IIntegrationEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
    public string EventType => GetType().FullName ?? GetType().Name;
    public string SourceService { get; init; } = "DDDJNet.Ordering";
    public int Version { get; init; } = 1;
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.IntegrationEvents/Ordering/OrderPlacedIntegrationEvent.cs
// ------------------------------------------------------------------
public sealed record OrderPlacedIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    string Currency,
    IReadOnlyList<OrderItemDto> Items) : IntegrationEvent
{
    public override int Version => 1;
}

public sealed record OrderItemDto(string Sku, int Quantity, decimal UnitPrice);

// ------------------------------------------------------------------
// 文件 3：聚合根抛出集成事件
// ------------------------------------------------------------------
public sealed class Order : AggregateRoot<OrderId>
{
    public Result MarkAsPaid(IDateTimeProvider clock)
    {
        Status = OrderStatus.Paid;
        UpdatedOn = clock.UtcNow;
        RaiseDomainEvent(new OrderPlacedIntegrationEvent(
            Id.Value, CustomerId.Value, Total.Amount, Total.Currency,
            _items.Select(i => new OrderItemDto(
                i.Sku.Value, i.Quantity, i.UnitPrice.Amount)).ToList()));
        return Result.Success();
    }
}

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Domain/Outbox/OutboxMessage.cs
// ------------------------------------------------------------------
public sealed class OutboxMessage
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Type { get; init; } = string.Empty;
    public string Payload { get; init; } = string.Empty;
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
    public DateTime? ProcessedOn { get; set; }
    public int RetryCount { get; set; }
    public string? Error { get; set; }
}

// ------------------------------------------------------------------
// 文件 5：OutboxSaveChangesInterceptor（关键）
// ------------------------------------------------------------------
public sealed class OutboxSaveChangesInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken ct = default)
    {
        var context = eventData.Context!;
        var outboxMessages = context.ChangeTracker
            .Entries<IAggregateRoot>()
            .SelectMany(e => e.Entity.DomainEvents)
            .OfType<IIntegrationEvent>()
            .Select(e => new OutboxMessage
            {
                Type = e.EventType,
                Payload = JsonSerializer.Serialize(e, e.GetType()),
                OccurredOn = e.OccurredOn
            })
            .ToList();

        await context.Set<OutboxMessage>().AddRangeAsync(outboxMessages, ct);
        return await base.SavingChangesAsync(eventData, result, ct);
    }
}

// ------------------------------------------------------------------
// 文件 6：OutboxProcessor（后台 worker 轮询）
// ------------------------------------------------------------------
public sealed class OutboxProcessor(
    IServiceScopeFactory scopes,
    IMessageBus bus,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var pending = await db.OutboxMessages
                .Where(m => m.ProcessedOn == null && m.RetryCount < 5)
                .OrderBy(m => m.OccurredOn)
                .Take(50)
                .ToListAsync(ct);

            foreach (var msg in pending)
            {
                try
                {
                    var type = Type.GetType(msg.Type)!;
                    var evt = JsonSerializer.Deserialize(msg.Payload, type)!;
                    await bus.PublishAsync(evt, ct);
                    msg.ProcessedOn = DateTime.UtcNow;
                }
                catch (Exception ex)
                {
                    msg.RetryCount++;
                    msg.Error = ex.Message;
                }
            }
            await db.SaveChangesAsync(ct);
            await Task.Delay(TimeSpan.FromSeconds(1), ct);
        }
    }
}
```

### 5.4 反模式（When NOT to use）

- ❌ **直接 `await bus.Publish()` 不经 Outbox**——双写陷阱（业务 DB 写成功但消息丢失）。
- ❌ **集成事件携带领域对象**——只能携带 DTO/Id，订阅者反序列化时不能依赖你的类库。
- ❌ **修改已发布的 schema 不带 Version**——所有订阅者会反序列化失败。
- ❌ **消费者不幂等**——任何消息中间件都至少一次投递，消费者必须按 `EventId` 去重。
- ❌ **集成事件复用为领域事件**——它们的生命周期、序列化、传输完全不同。

### 5.5 相关模式

- **领域事件**：进程内版本。
- **Outbox 模式**：落库保障。
- **Saga**：用集成事件串起跨服务流程。
- **CQRS**：集成事件常作为读模型同步触发器。

### 5.6 DDDJNet 中的位置

- 接口：[`src/DDDJNet.Domain/SeedWork/IntegrationEvent.cs`](../src/DDDJNet.Domain/SeedWork/IntegrationEvent.cs)
- 实体：[`src/DDDJNet.Domain/Outbox/OutboxMessage.cs`](../src/DDDJNet.Domain/Outbox/OutboxMessage.cs)
- 拦截器：[`src/DDDJNet.Infrastructure/Persistence/Interceptors/OutboxSaveChangesInterceptor.cs`](../src/DDDJNet.Infrastructure/Persistence/Interceptors/OutboxSaveChangesInterceptor.cs)
- 后台 worker：[`src/DDDJNet.Infrastructure/Outbox/OutboxProcessor.cs`](../src/DDDJNet.Infrastructure/Outbox/OutboxProcessor.cs)

### 5.7 Mermaid 图

```mermaid
flowchart TB
    A[聚合根 RaiseIntegrationEvent] --> B[OutboxSaveChangesInterceptor]
    B --> C[DB: 业务表 + outbox_messages 同事务]
    C --> D[OutboxProcessor 后台 worker]
    D --> E{消息中间件}
    E --> F[下游服务 A]
    E --> G[下游服务 B]
    E --> H[下游服务 C]
    F --> I[消费者按 EventId 幂等去重]
    G --> I
    H --> I
```

---

## 6. 仓储（Repository）

### 6.1 意图（Intent）

**仓储** 是聚合根的"集合"抽象——把"如何加载/保存聚合根"封装起来，对外只暴露**业务意图方法**（`GetByIdAsync`、`ListByCustomerAsync`），隐藏具体的持久化技术（EF Core、MongoDB、SqlSugar）。**接口在 Domain 层，实现在 Infrastructure 层**——这是 DDD 的依赖方向核心：Domain 不知道 EF Core 的存在。

仓储以"聚合根"为粒度，**不暴露内部实体**——不允许 `IOrderLineRepository`，只能通过 `IOrderRepository` 连带加载。一个聚合 = 一个仓储。

### 6.2 适用场景（When to use）

- 加载/持久化聚合根。
- 跨多个聚合根的复杂查询（用 Specification 表达）。
- 在测试中替换为内存实现（Fake Repository）。

不适用：写操作直接用 `DbContext.Add/Update` 更清晰；只查不取聚合（如投影到 DTO 的报表）可用直接查询。

### 6.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/SeedWork/IRepository.cs
using DDDJNet.Shared.Specifications;

namespace DDDJNet.Domain.SeedWork;

public interface IRepository<TAggregate, in TId>
    where TAggregate : AggregateRoot<TId>
    where TId : notnull
{
    Task<TAggregate?> GetByIdAsync(TId id, CancellationToken ct = default);
    Task<TAggregate?> FirstOrDefaultAsync(
        Specification<TAggregate> spec, CancellationToken ct = default);
    Task<IReadOnlyList<TAggregate>> FindAsync(
        Specification<TAggregate> spec, CancellationToken ct = default);
    Task AddAsync(TAggregate aggregate, CancellationToken ct = default);
    Task<bool> AnyAsync(
        Specification<TAggregate> spec, CancellationToken ct = default);
    IUnitOfWork UnitOfWork { get; }
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Domain/Ordering/Orders/IOrderRepository.cs（领域层）
// ------------------------------------------------------------------
using DDDJNet.Domain.SeedWork;

public interface IOrderRepository : IRepository<Order, OrderId>
{
    Task<Order?> GetByIdWithItemsAsync(
        OrderId id, CancellationToken ct = default);

    Task<IReadOnlyList<Order>> ListByCustomerAsync(
        CustomerId customerId, int page, int size,
        CancellationToken ct = default);

    Task<IReadOnlyList<Order>> ListPendingShipmentAsync(
        int max, CancellationToken ct = default);
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Infrastructure/Persistence/Repositories/Repository.cs
// ------------------------------------------------------------------
using Microsoft.EntityFrameworkCore;

public abstract class RepositoryBase<T, TId> : IRepository<T, TId>
    where T : AggregateRoot<TId>
    where TId : notnull
{
    protected readonly ApplicationDbContext Db;
    protected readonly ISpecificationEvaluator SpecEvaluator;

    protected RepositoryBase(
        ApplicationDbContext db, ISpecificationEvaluator evaluator)
    {
        Db = db;
        SpecEvaluator = evaluator;
    }

    public virtual async Task<T?> GetByIdAsync(
        TId id, CancellationToken ct = default) =>
        await Db.Set<T>().FindAsync(new object[] { id }, ct) as T;

    public virtual async Task<T?> FirstOrDefaultAsync(
        Specification<T> spec, CancellationToken ct = default)
    {
        var query = SpecEvaluator.GetQuery(Db.Set<T>().AsQueryable(), spec);
        return await query.FirstOrDefaultAsync(ct);
    }

    public virtual async Task<IReadOnlyList<T>> FindAsync(
        Specification<T> spec, CancellationToken ct = default)
    {
        var query = SpecEvaluator.GetQuery(Db.Set<T>().AsQueryable(), spec);
        return await query.ToListAsync(ct);
    }

    public virtual async Task AddAsync(T entity, CancellationToken ct = default) =>
        await Db.Set<T>().AddAsync(entity, ct);

    public virtual async Task<bool> AnyAsync(
        Specification<T> spec, CancellationToken ct = default) =>
        await Db.Set<T>().AnyAsync(
            SpecEvaluator.GetQuery(Db.Set<T>().AsQueryable(), spec), ct);

    public IUnitOfWork UnitOfWork => new EfUnitOfWork(Db);
}

internal sealed class EfUnitOfWork(ApplicationDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Infrastructure/Persistence/Repositories/OrderRepository.cs
// ------------------------------------------------------------------
using Microsoft.EntityFrameworkCore;

public sealed class OrderRepository(
    ApplicationDbContext db, ISpecificationEvaluator evaluator)
    : RepositoryBase<Order, OrderId>(db, evaluator), IOrderRepository
{
    public async Task<Order?> GetByIdWithItemsAsync(
        OrderId id, CancellationToken ct = default) =>
        await Db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<Order>> ListByCustomerAsync(
        CustomerId customerId, int page, int size,
        CancellationToken ct = default) =>
        await Db.Orders
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedOn)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Order>> ListPendingShipmentAsync(
        int max, CancellationToken ct = default) =>
        await Db.Orders
            .Where(o => o.Status == OrderStatus.Pending)
            .OrderBy(o => o.CreatedOn)
            .Take(max)
            .ToListAsync(ct);
}
```

### 6.4 反模式（When NOT to use）

- ❌ **暴露 `IQueryable<T>`**——`IQueryable` 是 ORM 的"超能力泄漏"，让上层写出 LINQ-to-SQL 的复杂表达式，破坏封装、不可测试、难迁移。
- ❌ **方法爆炸**——`GetById / GetByIdWithItems / GetByIdWithItemsAndAddress / ...`。请用 Specification 表达。
- ❌ **仓储方法返回 DTO**——DTO 是查询/展示层的事，仓储只返回聚合根。
- ❌ **为聚合内的实体建独立仓储**——`IOrderItemRepository` 违反聚合边界。
- ❌ **Domain 层引用 EF Core**——接口在 Domain，实现在 Infrastructure。

### 6.5 相关模式

- **聚合根**：仓储只对聚合根工作。
- **规约模式**：仓储查询的参数化表达。
- **工作单元**：仓储的"扣扳机"按钮。
- **规约求值器**：把规约翻译成 SQL。

### 6.6 DDDJNet 中的位置

- 通用接口：[`src/DDDJNet.Domain/SeedWork/IRepository.cs`](../src/DDDJNet.Domain/SeedWork/IRepository.cs)
- 通用基类：[`src/DDDJNet.Infrastructure/Persistence/Repositories/Repository.cs`](../src/DDDJNet.Infrastructure/Persistence/Repositories/Repository.cs)
- 订单仓储：[`src/DDDJNet.Infrastructure/Persistence/Repositories/Repositories.cs`](../src/DDDJNet.Infrastructure/Persistence/Repositories/Repositories.cs)
- 求值器：[`src/DDDJNet.Infrastructure/Persistence/EfSpecificationEvaluator.cs`](../src/DDDJNet.Infrastructure/Persistence/EfSpecificationEvaluator.cs)

### 6.7 Mermaid 图

```mermaid
classDiagram
    class IRepository~T,TId~ {
        <<interface>>
        +GetByIdAsync(TId) Task~T?~
        +FirstOrDefaultAsync(Spec) Task~T?~
        +FindAsync(Spec) Task~IReadOnlyList~T~~
        +AddAsync(T) Task
        +AnyAsync(Spec) Task~bool~
        +IUnitOfWork UnitOfWork
    }
    class IOrderRepository {
        <<interface>>
        +GetByIdWithItemsAsync(OrderId)
        +ListByCustomerAsync(...)
        +ListPendingShipmentAsync(...)
    }
    class RepositoryBase~T,TId~ {
        <<abstract>>
        #DbContext Db
        +GetByIdAsync(TId) Task~T?~
    }
    class OrderRepository {
        +GetByIdWithItemsAsync(OrderId) Task~Order?~
    }
    IRepository~T,TId~ <|-- IOrderRepository
    RepositoryBase~T,TId~ <|-- OrderRepository
    IOrderRepository <|.. OrderRepository
```

---

## 7. 规约模式（Specification）

### 7.1 意图（Intent）

**规约模式** 把"业务规则"或"查询条件"抽象成可命名、可组合、可单测的一等公民。`ActiveCustomerSpec`、`HighValueCustomerSpec` 比一段 `where` 表达式更易读、更易复用、更易测试。规约既可**在内存中判定**（`IsSatisfiedBy`），也可**翻译成 SQL**（通过 SpecificationEvaluator 喂给 EF Core）。

DDDJNet 的 `Specification<T>` 实现支持 AND/OR/NOT 组合，并暴露 `Expression<Func<T, bool>>` 让 EF Core 直接翻译。对于"超复杂组合 + 性能敏感"的场景，我们推荐 **ardalis/Specification 9.x**（见报告 §1）。

### 7.2 适用场景（When to use）

- 查询条件需要在多个地方复用（"活跃客户"出现在列表、报表、统计）。
- 业务规则需要可测试、可组合。
- 想把"如何查"与"查什么"解耦。

不适用：一次性查询、极简条件（直接写 lambda 即可）。

### 7.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Shared/Specifications/Specification.cs
using System.Linq.Expressions;

namespace DDDJNet.Shared.Specifications;

public abstract class Specification<T>
{
    public abstract Expression<Func<T, bool>> ToExpression();

    public bool IsSatisfiedBy(T entity) =>
        ToExpression().Compile()(entity);

    public Specification<T> And(Specification<T> other) =>
        new AndSpecification<T>(this, other);

    public Specification<T> Or(Specification<T> other) =>
        new OrSpecification<T>(this, other);

    public Specification<T> Not() =>
        new NotSpecification<T>(this);
}

internal sealed class AndSpecification<T>(
    Specification<T> left, Specification<T> right) : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
    {
        var p = Expression.Parameter(typeof(T), "x");
        return Expression.Lambda<Func<T, bool>>(
            Expression.AndAlso(
                Expression.Invoke(left.ToExpression(), p),
                Expression.Invoke(right.ToExpression(), p)),
            p);
    }
}

internal sealed class OrSpecification<T>(
    Specification<T> left, Specification<T> right) : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
    {
        var p = Expression.Parameter(typeof(T), "x");
        return Expression.Lambda<Func<T, bool>>(
            Expression.OrElse(
                Expression.Invoke(left.ToExpression(), p),
                Expression.Invoke(right.ToExpression(), p)),
            p);
    }
}

internal sealed class NotSpecification<T>(
    Specification<T> spec) : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
    {
        var p = Expression.Parameter(typeof(T), "x");
        return Expression.Lambda<Func<T, bool>>(
            Expression.Not(Expression.Invoke(spec.ToExpression(), p)), p);
    }
}

public static class Specification
{
    public static Specification<T> For<T>(Expression<Func<T, bool>> expr) =>
        new ExpressionSpec<T>(expr);

    private sealed class ExpressionSpec<T>(
        Expression<Func<T, bool>> expr) : Specification<T>
    {
        public override Expression<Func<T, bool>> ToExpression() => expr;
    }
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Domain/Ordering/Orders/Specifications/OrderSpecs.cs
// ------------------------------------------------------------------
public sealed class ActiveCustomerSpec : Specification<Customer>
{
    public override Expression<Func<Customer, bool>> ToExpression() =>
        c => c.Status == CustomerStatus.Active
          && c.LastOrderOn > DateTime.UtcNow.AddYears(-1);
}

public sealed class HighValueCustomerSpec(decimal minTotal) : Specification<Customer>
{
    public override Expression<Func<Customer, bool>> ToExpression() =>
        c => c.LifetimeValue >= minTotal;
}

public sealed class VipCustomerSpec : Specification<Customer>
{
    public override Expression<Func<Customer, bool>> ToExpression() =>
        new ActiveCustomerSpec()
            .And(new HighValueCustomerSpec(minTotal: 10_000m))
            .ToExpression();
}

// ------------------------------------------------------------------
// 文件 3：仓储中使用
// ------------------------------------------------------------------
public sealed class OrderQueryService(IOrderRepository repo)
{
    public async Task<IReadOnlyList<OrderDto>> ListRecentAsync(
        CustomerId customerId, int days, CancellationToken ct)
    {
        var spec = Specification<Order>.For(o =>
            o.CustomerId == customerId
            && o.CreatedOn >= DateTime.UtcNow.AddDays(-days));

        var orders = await repo.FindAsync(spec, ct);
        return orders.Select(OrderDto.From).ToList();
    }
}
```

### 7.4 反模式（When NOT to use）

- ❌ **把"业务规则"和"查询规约"混用**——前者是判定某对象是否合法（如 `CanPlaceOrderSpec`），后者是数据库查询条件；DDDJNet 的 `Specification<T>` 同时支持两者，但要明确目的。
- ❌ **规约里写 Side Effect**——规约应该是纯函数。
- ❌ **规约包含 10 个以上条件**——拆成多个小规约再 `And`。
- ❌ **规约依赖外部状态**（时间、随机数）——`IsSatisfiedBy` 行为会因调用时机不同。

### 7.5 相关模式

- **仓储**：规约是仓储查询的参数。
- **规约求值器**：把规约翻译成 LINQ/SQL。
- **策略模式**：规约可视为"布尔策略"。
- **CQRS**：Query 端常以规约表达条件。

### 7.6 DDDJNet 中的位置

- 抽象基类：[`src/DDDJNet.Shared/Specifications/Specification.cs`](../src/DDDJNet.Shared/Specifications/Specification.cs)
- 求值器：[`src/DDDJNet.Shared/Specifications/SpecificationEvaluator.cs`](../src/DDDJNet.Shared/Specifications/SpecificationEvaluator.cs)
- EF 实现：[`src/DDDJNet.Infrastructure/Persistence/EfSpecificationEvaluator.cs`](../src/DDDJNet.Infrastructure/Persistence/EfSpecificationEvaluator.cs)
- 测试：[`tests/DDDJNet.Tests/SpecificationTests.cs`](../tests/DDDJNet.Tests/SpecificationTests.cs)

### 7.7 Mermaid 图

```mermaid
classDiagram
    class Specification~T~ {
        <<abstract>>
        +ToExpression() Expression~Func~
        +IsSatisfiedBy(T) bool
        +And(Spec) Spec
        +Or(Spec) Spec
        +Not() Spec
    }
    class AndSpecification~T~
    class OrSpecification~T~
    class NotSpecification~T~
    class ActiveCustomerSpec
    class HighValueCustomerSpec
    class VipCustomerSpec

    Specification~T~ <|-- AndSpecification~T~
    Specification~T~ <|-- OrSpecification~T~
    Specification~T~ <|-- NotSpecification~T~
    Specification~T~ <|-- ActiveCustomerSpec
    Specification~T~ <|-- HighValueCustomerSpec
    ActiveCustomerSpec ..> VipCustomerSpec : uses And
    HighValueCustomerSpec ..> VipCustomerSpec
```

---

## 8. 智能枚举（Enumeration / Smart Enum）

### 8.1 意图（Intent）

**智能枚举** 是原生 `enum` 的"超级版本"——除了名称和值，还可以携带**行为、属性、多态**。DDD 中"状态机"与"业务类型码"的首选实现，例如 `OrderStatus.Pending.CanTransitionTo(OrderStatus.Paid) == true`。比原生 `enum` 强大的地方：可以继承（多态）、可以有方法、可以放领域规则。

DDDJNet 提供轻量级 `Enumeration<TEnum>` 基类（CRTP 模式 + 反射枚举项）；如需完整生态（EF Core 转换、Json.NET 转换），可选用 **Ardalis.SmartEnum**。

### 8.2 适用场景（When to use）

- 状态机（订单状态、审批流、优惠券状态）。
- 业务类型（客户等级：普通/银/金/钻石；订阅类型：免费/付费/企业）。
- 任何需要"枚举值 + 行为/数据"的场景。

不适用：纯技术枚举（颜色、方向、角色——这些可以用 `enum` 或"枚举 + 扩展方法"）。

### 8.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/SeedWork/Enumeration.cs
namespace DDDJNet.Domain.SeedWork;

public abstract class Enumeration<TEnum> : IEquatable<Enumeration<TEnum>>
    where TEnum : Enumeration<TEnum>
{
    private static readonly Lazy<IReadOnlyDictionary<int, TEnum>> _byValue = new(
        () => typeof(TEnum).GetFields(
                System.Reflection.BindingFlags.Public
                | System.Reflection.BindingFlags.Static)
            .Where(f => f.FieldType == typeof(TEnum))
            .Select(f => (TEnum)f.GetValue(null)!)
            .ToDictionary(e => e.Value));

    private static readonly Lazy<IReadOnlyDictionary<string, TEnum>> _byName = new(
        () => _byValue.Value.Values.ToDictionary(
            e => e.Name, StringComparer.OrdinalIgnoreCase));

    public string Name { get; }
    public int Value { get; }

    protected Enumeration(string name, int value)
    {
        Name = name;
        Value = value;
    }

    public static TEnum FromValue(int value) =>
        _byValue.Value.TryGetValue(value, out var item)
            ? item
            : throw new InvalidOperationException(
                $"'{value}' 不是有效的 {typeof(TEnum).Name}");

    public static TEnum FromName(string name) =>
        _byName.Value.TryGetValue(name, out var item)
            ? item
            : throw new InvalidOperationException(
                $"'{name}' 不是有效的 {typeof(TEnum).Name}");

    public static IReadOnlyCollection<TEnum> List() =>
        _byValue.Value.Values.ToList();

    public bool Equals(Enumeration<TEnum>? other) =>
        other is not null
        && GetType() == other.GetType()
        && Value == other.Value;

    public override bool Equals(object? obj) =>
        Equals(obj as Enumeration<TEnum>);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Name;

    public static bool operator ==(
        Enumeration<TEnum>? l, Enumeration<TEnum>? r) =>
        l?.Equals(r) ?? r is null;
    public static bool operator !=(
        Enumeration<TEnum>? l, Enumeration<TEnum>? r) => !(l == r);
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Domain/Ordering/Orders/OrderStatus.cs（带行为的状态机）
// ------------------------------------------------------------------
public sealed class OrderStatus : Enumeration<OrderStatus>
{
    public static readonly OrderStatus Pending   = new(nameof(Pending),   1);
    public static readonly OrderStatus Paid      = new(nameof(Paid),      2);
    public static readonly OrderStatus Shipped   = new(nameof(Shipped),   3);
    public static readonly OrderStatus Completed = new(nameof(Completed), 4);
    public static readonly OrderStatus Cancelled = new(nameof(Cancelled), 5);

    private OrderStatus(string name, int value) : base(name, value) { }

    // ★ 关键：状态机规则写在自己内部
    public bool CanTransitionTo(OrderStatus next) =>
        (this, next) switch
        {
            (Pending, Paid)        => true,
            (Pending, Cancelled)   => true,
            (Paid, Shipped)        => true,
            (Paid, Cancelled)      => true,
            (Shipped, Completed)   => true,
            (Shipped, Cancelled)   => false,   // 已发货不可取消
            _ => false
        };

    public bool IsTerminal =>
        this == Completed || this == Cancelled;
}

// ------------------------------------------------------------------
// 文件 3：在聚合根中使用
// ------------------------------------------------------------------
public sealed class Order : AggregateRoot<OrderId>
{
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    public Result TransitionTo(OrderStatus next, IDateTimeProvider clock)
    {
        if (!Status.CanTransitionTo(next))
            return Error.Conflict("order.status.invalid_transition",
                $"订单 {Id} 无法从 {Status} 转为 {next}");
        Status = next;
        UpdatedOn = clock.UtcNow;
        return Result.Success();
    }
}
```

### 8.4 反模式（When NOT to use）

- ❌ **用原生 `enum` 表达业务状态**——`enum` 不能附加行为，状态机规则会散落各处。
- ❌ **用字符串常量代替枚举**——失去编译期保护，拼写错误很难发现。
- ❌ **过度泛化**：用 Smart Enum 表达 `Color.Red`、`Gender.Male` 这种纯技术分类。
- ❌ **在枚举里塞复杂服务**——枚举应是"纯数据 + 判定方法"，不应有 IO。

### 8.5 相关模式

- **聚合根**：枚举常作为聚合根的状态属性。
- **Result 模式**：状态机非法跳转返回 `Error.Conflict`。
- **值对象**：枚举可以看作"单例值对象"。

### 8.6 DDDJNet 中的位置

- 基类：[`src/DDDJNet.Domain/SeedWork/Enumeration.cs`](../src/DDDJNet.Domain/SeedWork/Enumeration.cs)
- 订单状态：[`src/DDDJNet.Domain/Ordering/Orders/OrderStatus.cs`](../src/DDDJNet.Domain/Ordering/Orders/OrderStatus.cs)
- 优惠券状态：[`src/DDDJNet.Domain/Coupons/CouponStatus.cs`](../src/DDDJNet.Domain/Coupons/CouponStatus.cs)

### 8.7 Mermaid 图

```mermaid
stateDiagram-v2
    [*] --> Pending
    Pending --> Paid : pay()
    Pending --> Cancelled : cancel()
    Paid --> Shipped : ship()
    Paid --> Cancelled : refund()
    Shipped --> Completed : complete()
    Shipped --> Cancelled : rejected (forbidden)
    Completed --> [*]
    Cancelled --> [*]
```

---

## 9. 强类型 Id（Strongly-Typed Id）

### 9.1 意图（Intent）

**强类型 Id** 把"语义"嵌进类型系统——`OrderId` 和 `CustomerId` 在编译期就互不兼容，杜绝 `SendToCustomer(orderId)` 这种"传错参数、运行到下游才崩"的 bug。它是**代码即文档**——看到方法签名就知道参数是什么 Id。

实现路径有两种：(1) `readonly record struct` + 手写 `Value` 字段（DDDJNet 默认）；(2) Source Generator（Vogen 5.x、ardalis StronglyTypedId 1.x）。DDDJNet 2026 路线图推荐 **Vogen**（自动生成 `From`/`Validate`/EF Core Converter），详见报告 §5。

### 9.2 适用场景（When to use）

- 任何领域标识（订单、用户、产品、聚合根）。
- API 入参（避免把 `Guid orderId` 误传为 `Guid customerId`）。
- 字典 key、Redis key 拼接（`$"order:{orderId}"` 不再是字符串拼写）。

不适用：纯技术 Id（数据库自增主键可保留 `int` 直到业务真正需要语义化时再升级）；临时变量、循环计数器。

### 9.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/SeedWork/IStronglyTypedId.cs
using System.Collections.Concurrent;

namespace DDDJNet.Domain.SeedWork;

public interface IStronglyTypedId<TSelf> where TSelf : IStronglyTypedId<TSelf>
{
    object Value { get; }
}

public static class StronglyTypedId
{
    private static readonly ConcurrentDictionary<Type, object> _factories = new();

    public static void RegisterFactory<TId>(IIdFactory<TId> f)
        where TId : struct
    {
        ArgumentNullException.ThrowIfNull(f);
        _factories[typeof(TId)] = f;
    }

    public static TId NewId<TId>() where TId : struct
    {
        if (_factories.TryGetValue(typeof(TId), out var f)
            && f is IIdFactory<TId> typed)
            return typed.New();
        // UUIDv7 默认（时间排序）
        var guid = Guid.CreateVersion7(DateTimeOffset.UtcNow);
        return (TId)Activator.CreateInstance(typeof(TId), guid)!;
    }
}

public interface IIdFactory<TId> where TId : struct
{
    TId New();
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Domain/Ordering/Orders/OrderId.cs
// ------------------------------------------------------------------
public readonly record struct OrderId(Guid Value) : IStronglyTypedId<OrderId>
{
    public static OrderId New() =>
        StronglyTypedId.NewId<OrderId>();    // 默认 UUIDv7
    public static OrderId Empty => new(Guid.Empty);

    object IStronglyTypedId<OrderId>.Value => Value;

    public override string ToString() => Value.ToString();
}

public readonly record struct CustomerId(Guid Value) : IStronglyTypedId<CustomerId>
{
    public static CustomerId New() => StronglyTypedId.NewId<CustomerId>();
    public static CustomerId Empty => new(Guid.Empty);
}

public readonly record struct ProductId(Guid Value) : IStronglyTypedId<ProductId>
{
    public static ProductId New() => StronglyTypedId.NewId<ProductId>();
    public static ProductId Empty => new(Guid.Empty);
}

// ------------------------------------------------------------------
// 文件 3：EF Core 强类型 Id 转换器
// ------------------------------------------------------------------
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public sealed class OrderIdConverter : ValueConverter<OrderId, Guid>
{
    public OrderIdConverter()
        : base(v => v.Value, v => new OrderId(v)) { }
}

// 在 DbContext.OnModelCreating 中全局应用
protected override void ConfigureConventions(
    ModelConfigurationBuilder b)
{
    base.ConfigureConventions(b);
    b.Properties<OrderId>().HaveConversion<OrderIdConverter>();
    b.Properties<CustomerId>().HaveConversion<CustomerIdConverter>();
    b.Properties<ProductId>().HaveConversion<ProductIdConverter>();
}

// ------------------------------------------------------------------
// 文件 4：使用示例
// ------------------------------------------------------------------
public sealed class PlaceOrderHandler(IOrderRepository repo, IDateTimeProvider clock)
{
    public async Task<Result<OrderId>> Handle(
        PlaceOrderCommand cmd, CancellationToken ct)
    {
        var orderResult = Order.Place(
            OrderId.New(),
            CustomerId.From(cmd.CustomerId),
            cmd.ShippingAddress,
            cmd.Items, clock);
        if (orderResult.IsFailure) return orderResult.Error;

        await repo.AddAsync(orderResult.Value, ct);
        await repo.UnitOfWork.SaveChangesAsync(ct);
        return orderResult.Value.Id;
    }
}
```

### 9.4 反模式（When NOT to use）

- ❌ **用 `int` 自增 Id 当业务标识**——分布式环境、跨服务、数据库迁移会出问题。
- ❌ **强类型 Id 携带业务逻辑**——`OrderId.CalculateNext()` 是反模式；Id 是身份，不是行为。
- ❌ **暴露裸 `Guid`**——`public Guid Id` 等于放弃类型安全。
- ❌ **没有 Value 字段的 Id**——Id 必须有底层值（Guid/int/string/ulong）。
- ❌ **每种 Id 都手写 boilerplate**——直接用 Vogen 自动生成。

### 9.5 相关模式

- **实体**：实体以强类型 Id 为主键。
- **值对象**：强类型 Id 是一种特殊 VO。
- **Result 模式**：Id 创建失败（可选）时用 Result 表达。

### 9.6 DDDJNet 中的位置

- 抽象：[`src/DDDJNet.Domain/SeedWork/IStronglyTypedId.cs`](../src/DDDJNet.Domain/SeedWork/IStronglyTypedId.cs)
- 订单 Id：[`src/DDDJNet.Domain/Ordering/Orders/OrderId.cs`](../src/DDDJNet.Domain/Ordering/Orders/OrderId.cs)
- 客户 Id：[`src/DDDJNet.Domain/Ordering/Customers/CustomerId.cs`](../src/DDDJNet.Domain/Ordering/Customers/CustomerId.cs)
- 配置：[`src/DDDJNet.Infrastructure/Persistence/Configurations/Configurations.cs`](../src/DDDJNet.Infrastructure/Persistence/Configurations/Configurations.cs)

### 9.7 Mermaid 图

```mermaid
classDiagram
    class IStronglyTypedId~TSelf~ {
        <<interface>>
        +Value object
    }
    class OrderId {
        <<record struct>>
        +Guid Value
        +New() OrderId
        +Empty OrderId
    }
    class CustomerId {
        <<record struct>>
        +Guid Value
        +New() CustomerId
    }
    class ProductId {
        <<record struct>>
        +Guid Value
        +New() ProductId
    }
    class OrderIdConverter {
        +ConvertToProvider(OrderId) Guid
        +ConvertFromProvider(Guid) OrderId
    }
    IStronglyTypedId~TSelf~ <|.. OrderId
    IStronglyTypedId~TSelf~ <|.. CustomerId
    IStronglyTypedId~TSelf~ <|.. ProductId
    OrderIdConverter ..> OrderId
```

---

## 10. Result 模式

### 10.1 意图（Intent）

**Result 模式** 把"业务失败"当**数据**而不是**异常**。它强制方法签名表达"我可能失败"，调用方必须显式处理 `Error`。这让代码的控制流**类型安全**、**可读**、**可测试**。

`Result<T>` 是一个判别联合（discriminated union）：`Success(T Value)` 或 `Failure(Error Error)`。`Error` 携带 `Code`（机器可读）、`Description`（人类可读）、`Type`（分类，对应 HTTP 状态码）。链式 `Bind` / `Map` / `Tap` 让业务流程像写管道一样清爽。

### 10.2 适用场景（When to use）

- **可预期的业务失败**：余额不足、库存不够、邮箱格式错误、状态机非法跳转。
- **Application Service → Controller / Endpoint** 的返回值。
- **领域方法**的所有"可能失败"操作。

不适用：不可恢复的系统错误（DB 断开、磁盘满）——继续抛 `Exception`；基础设施层、第三方库调用（异常栈更有用）。

### 10.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Shared/Common/Error.cs
namespace DDDJNet.Shared.Common;

public sealed record Error(
    string Code, string Description, ErrorType Type = ErrorType.Failure)
{
    public static readonly Error None =
        new(string.Empty, string.Empty, ErrorType.None);

    public static Error Conflict(string code, string desc) =>
        new(code, desc, ErrorType.Conflict);
    public static Error NotFound(string code, string desc) =>
        new(code, desc, ErrorType.NotFound);
    public static Error Validation(string code, string desc) =>
        new(code, desc, ErrorType.Validation);
    public static Error Unauthorized(string code, string desc) =>
        new(code, desc, ErrorType.Unauthorized);
    public static Error Forbidden(string code, string desc) =>
        new(code, desc, ErrorType.Forbidden);
}

public enum ErrorType
{
    None, Failure, Validation, NotFound, Conflict, Unauthorized, Forbidden
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Shared/Common/Result.cs
// ------------------------------------------------------------------
public readonly record struct Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    private Result(bool ok, Error e)
    {
        if (ok && e != Error.None)
            throw new InvalidOperationException("成功不能带错误");
        if (!ok && e == Error.None)
            throw new InvalidOperationException("失败必须带错误");
        IsSuccess = ok;
        Error = e;
    }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error e) => new(false, e);

    public static implicit operator Result(Error e) => Failure(e);

    public TResult Match<TResult>(
        Func<TResult> onSuccess, Func<Error, TResult> onFailure) =>
        IsSuccess ? onSuccess() : onFailure(Error);
}

public readonly record struct Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T Value { get; }
    public Error Error { get; }

    private Result(bool ok, T v, Error e)
    {
        if (ok && e != Error.None)
            throw new InvalidOperationException("成功不能带错误");
        if (!ok && e == Error.None)
            throw new InvalidOperationException("失败必须带错误");
        IsSuccess = ok;
        Value = v;
        Error = e;
    }

    public static Result<T> Success(T v) => new(true, v, Error.None);
    public static Result<T> Failure(Error e) => new(false, default!, e);

    public static implicit operator Result<T>(T v) => Success(v);
    public static implicit operator Result<T>(Error e) => Failure(e);

    public Result ToResult() =>
        IsSuccess ? Result.Success() : Result.Failure(Error);

    public Result<TResult> Map<TResult>(Func<T, TResult> f) =>
        IsSuccess ? Result<TResult>.Success(f(Value))
                  : Result<TResult>.Failure(Error);

    public Result<TNext> Bind<TNext>(Func<T, Result<TNext>> next) =>
        IsSuccess ? next(Value) : Result<TNext>.Failure(Error);

    public Result<T> Tap(Action<T> action)
    {
        if (IsSuccess) action(Value);
        return this;
    }

    public TResult Match<TResult>(
        Func<T, TResult> onSuccess, Func<Error, TResult> onFailure) =>
        IsSuccess ? onSuccess(Value) : onFailure(Error);
}

// ------------------------------------------------------------------
// 文件 3：使用示例 - 链式
// ------------------------------------------------------------------
public sealed class PlaceOrderHandler(
    IOrderRepository orders, ICustomerRepository customers,
    IInventoryService inventory, IDateTimeProvider clock)
{
    public async Task<Result<OrderDto>> Handle(
        PlaceOrderCommand cmd, CancellationToken ct) =>
        await customers.GetByIdAsync(CustomerId.From(cmd.CustomerId), ct)
            .Bind(customer => CheckInventoryAsync(cmd.Items, ct)
                .Bind(_ => CreateOrderAsync(customer, cmd, ct)))
            .Tap(order => _logger.LogInformation(
                "订单 {Id} 已创建", order.Id))
            .Map(OrderDto.From);

    private async Task<Result> CheckInventoryAsync(
        IReadOnlyList<OrderItemDraft> items, CancellationToken ct)
    {
        foreach (var item in items)
        {
            var ok = await inventory.IsAvailableAsync(item.Sku, item.Quantity, ct);
            if (!ok)
                return Error.Conflict("inventory.insufficient",
                    $"SKU {item.Sku} 库存不足");
        }
        return Result.Success();
    }

    private async Task<Result<Order>> CreateOrderAsync(
        Customer customer, PlaceOrderCommand cmd, IDateTimeProvider clock)
    {
        var orderResult = Order.Place(
            OrderId.New(), customer.Id, cmd.ShippingAddress,
            cmd.Items, clock);
        if (orderResult.IsFailure) return orderResult.Error;

        await orders.AddAsync(orderResult.Value);
        await orders.UnitOfWork.SaveChangesAsync();
        return orderResult.Value;
    }
}

// ------------------------------------------------------------------
// 文件 4：API 层 - 映射到 HTTP
// ------------------------------------------------------------------
public static class ErrorMapping
{
    public static IResult ToHttpResult(this Error error) =>
        error.Type switch
        {
            ErrorType.Validation   => Results.BadRequest(error),
            ErrorType.NotFound     => Results.NotFound(error),
            ErrorType.Conflict     => Results.Conflict(error),
            ErrorType.Unauthorized => Results.Unauthorized(),
            ErrorType.Forbidden    => Results.Forbidden(),
            _ => Results.Problem(error.Description,
                statusCode: StatusCodes.Status500InternalServerError)
        };
}
```

### 10.4 反模式（When NOT to use）

- ❌ **用异常做业务控制流**——`throw new InsufficientStockException()` 让 catch 块蔓延，丢失"业务事实"。
- ❌ **所有方法都返回 Result**——基础设施层（IO、DB）应继续抛异常。
- ❌ **吞掉 Error 不处理**——`result.IsFailure` 但不 return，会让错误流到下游。
- ❌ **Result 携带堆栈信息**——Result 是值类型数据，不应包含异常栈。
- ❌ **多错误用单 Error**——需要时改用 `Result<T, Error[]>` 或 `OneOf` / `language-ext`。

### 10.5 相关模式

- **聚合根**：领域方法返回 `Result`。
- **应用服务**：编排多步 `Result.Bind`。
- **规约模式**：判定结果也可以是 `Result`。
- **AOP / Pipeline Behavior**：自动把 `Result` 翻译成 HTTP 响应。

### 10.6 DDDJNet 中的位置

- Result：[`src/DDDJNet.Shared/Common/Result.cs`](../src/DDDJNet.Shared/Common/Result.cs)
- Error：[`src/DDDJNet.Shared/Common/Error.cs`](../src/DDDJNet.Shared/Common/Error.cs)
- 应用异常：[`src/DDDJNet.Application/Common/Exceptions/AppException.cs`](../src/DDDJNet.Application/Common/Exceptions/AppException.cs)
- 全局中间件：[`src/DDDJNet.Api/Common/ExceptionHandlingMiddleware.cs`](../src/DDDJNet.Api/Common/ExceptionHandlingMiddleware.cs)

### 10.7 Mermaid 图

```mermaid
flowchart LR
    A[Service.Handle] --> B{操作1}
    B -- Success --> C{操作2}
    B -- Failure --> Z[Result.Failure]
    C -- Success --> D{操作3}
    C -- Failure --> Z
    D -- Success --> E[Result.Success Value]
    D -- Failure --> Z
    Z --> F[API Endpoint]
    E --> F
    F --> G{Error.Type}
    G -- Validation --> H[400]
    G -- NotFound --> I[404]
    G -- Conflict --> J[409]
```

---

## 11. CQRS（Command Query Responsibility Segregation）

### 11.1 意图（Intent）

**CQRS（命令查询职责分离）** 由 Greg Young 在 2010 年提出，核心思想是：**读写分离**。传统的 CRUD 模型里，"读"和"写"共用同一个领域模型、同一个表，导致查询端的复杂条件（多表 JOIN、聚合投影）污染写入端模型，也让写模型（聚合根 + 不变量）屈从于读模型的便利。

CQRS 把读写拆成两条独立路径：

- **写端（Command）**：聚合根 + 仓储 + 业务规则；目标是"让数据变得一致"。
- **读端（Query）**：扁平化的 DTO + 直接 SQL/ES 查询；目标是"快速拿到数据"。

两条端可以共用一张表（最简单的 CQRS），也可以分别落到不同的存储（PostgreSQL + Elasticsearch、PostgreSQL + ClickHouse、读库异步同步），还可以分别用不同的进程（事件溯源 + 投影）。

在 DDDJNet 中，CQRS 与 MediatR 深度结合——Command/Query 是一条消息（`IRequestHandler<TRequest, TResponse>`），由 **Pipeline Behavior** 串联横切关注点（验证、日志、事务、性能监控），把"业务编排"和"基础设施"解耦。

### 11.2 适用场景（When to use）

- **读多写少**：报表、仪表盘、活动流；读端需要特殊优化（反范式、宽表）。
- **写端强一致性、读端最终一致**：如下单后写库立即强一致，统计仪表盘可容忍 1 秒延迟。
- **查询场景与写入场景差异大**：写端用领域模型屏蔽业务规则；读端用 DTO 直击目标字段。
- **需要事件溯源 / 投影**：读写天然分离，CQRS 是 Event Sourcing 的"门"。
- **团队规模扩张**：写模型由"领域核心组"维护；读模型由"前端/报表组"独立开发。

不适用：单表单条记录的小工具；读写比例 1:1、字段一致——强行 CQRS 反而引入复杂度。

### 11.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Application/Ordering/Orders/Commands/CreateOrderCommand.cs
namespace DDDJNet.Application.Ordering.Orders.Commands;

public sealed record CreateOrderCommand(
    Guid CustomerId,
    Address ShippingAddress,
    IReadOnlyList<OrderItemDraft> Items
) : IRequest<Result<OrderDto>>;

public sealed class CreateOrderCommandValidator
    : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.Items).NotEmpty().WithMessage("订单必须至少包含一件商品");
        RuleForEach(c => c.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.Sku).NotEmpty();
            item.RuleFor(x => x.Quantity).GreaterThan(0);
        });
    }
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Application/Ordering/Orders/Commands/CreateOrderCommandHandler.cs
// ------------------------------------------------------------------
public sealed class CreateOrderCommandHandler(
    IOrderRepository orders,
    ICustomerRepository customers,
    IInventoryService inventory,
    IDateTimeProvider clock,
    IUnitOfWork uow,
    ILogger<CreateOrderCommandHandler> logger) :
    IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(
        CreateOrderCommand cmd, CancellationToken ct)
    {
        // 1. 写端严格走聚合根
        var customer = await customers.GetByIdAsync(
            CustomerId.From(cmd.CustomerId), ct);
        if (customer is null)
            return Error.NotFound("customer.notfound", "客户不存在");

        foreach (var item in cmd.Items)
        {
            var stock = await inventory.CheckAsync(item.Sku, item.Quantity, ct);
            if (stock.IsFailure) return stock.Error;
        }

        var orderResult = Order.Place(
            OrderId.New(), customer.Id, cmd.ShippingAddress, cmd.Items, clock);
        if (orderResult.IsFailure) return orderResult.Error;

        await orders.AddAsync(orderResult.Value, ct);
        await uow.SaveChangesAsync(ct);  // 触发 Outbox 写入领域事件

        logger.LogInformation("订单 {Id} 已创建", orderResult.Value.Id);
        return OrderDto.From(orderResult.Value);
    }
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Application/Ordering/Orders/Queries/GetOrderByIdQuery.cs
// ------------------------------------------------------------------
public sealed record GetOrderByIdQuery(Guid OrderId)
    : IRequest<OrderDto?>;

public sealed class GetOrderByIdQueryHandler(
    IReadDbContext readDb) :  // 独立读端 DbContext（不含 Change Tracker）
    IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    public async Task<OrderDto?> Handle(GetOrderByIdQuery q, CancellationToken ct)
    {
        // 2. 读端直接走 DTO，不走聚合根
        return await readDb.Orders
            .AsNoTracking()
            .Where(o => o.Id == new OrderId(q.OrderId))
            .ProjectToOrderDto()  // 自定义投影，JOIN Customer / Address
            .FirstOrDefaultAsync(ct);
    }
}

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Api/Endpoints/OrderEndpoints.cs
// ------------------------------------------------------------------
public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/orders").WithTags("Orders");

        // Command
        group.MapPost("/", async (CreateOrderCommand cmd, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/orders/{result.Value.Id}", result.Value)
                : result.Error.ToHttpResult();
        });

        // Query
        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetOrderByIdQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        return app;
    }
}
```

### 11.4 反模式（When NOT to use）

- ❌ **把 Command 和 Query 混在一个 Handler**——`PlaceOrderAndReturnOrderQuery` 拆分不清读写；后续要分库/分存储时就崩了。
- ❌ **读端走聚合根**——性能问题首当其冲，且为了"读"而把聚合根设计成"什么都能取"。
- ❌ **Command 返回完整 Entity**——破坏 DTO 边界；让"内部模型"渗透到 API。
- ❌ **没有合理边界**——为每个字段都搞两套模型会爆炸。一般经验：读写模型差异 > 30% 才值得 CQRS。
- ❌ **错误使用同步等待**——CQRS 的最大价值是解耦，若同步等待读模型更新反而失味。

### 11.5 相关模式

- **聚合根**：Command 端的核心。
- **仓储**：写端抽象；读端往往用轻量 DbContext 或直接 ES 客户端。
- **Result 模式**：Command 必须显式返回成功/失败。
- **AOP / Pipeline Behavior**：横切串联所有 Command/Query。
- **Outbox / Saga**：CQRS + 事件 → 异步更新读模型。

### 11.6 DDDJNet 中的位置

- MediatR 注册：[`src/DDDJNet.Application/DependencyInjection.cs`](../src/DDDJNet.Application/DependencyInjection.cs)
- 写端示例：[`src/DDDJNet.Application/Ordering/Orders/Commands/`](../src/DDDJNet.Application/Ordering/Orders/Commands/)
- 读端示例：[`src/DDDJNet.Application/Ordering/Orders/Queries/`](../src/DDDJNet.Application/Ordering/Orders/Queries/)
- API 路由：[`src/DDDJNet.Api/Endpoints/OrderEndpoints.cs`](../src/DDDJNet.Api/Endpoints/OrderEndpoints.cs)

### 11.7 Mermaid 图

```mermaid
flowchart LR
    Client[API Client] -->|POST /orders| Cmd[Command Endpoint]
    Client -->|GET /orders/:id| Qry[Query Endpoint]
    Cmd --> Mediator[MediatR]
    Qry --> Mediator
    Mediator -->|ValidationBehavior| V[Validator]
    V -->|LoggingBehavior| L[Logger]
    L --> Handler[Command/Query Handler]
    Handler -->|Write| WriteDB[(PostgreSQL<br/>orders, customers)]
    Handler -->|Read| ReadDB[(Read DB<br/>order_dto)]
    WriteDB -. Domain Event .-> Outbox
    Outbox -. Projector .-> ReadDB
```

---

## 12. Outbox 模式（Outbox Pattern）

### 12.1 意图（Intent）

**Outbox（发件箱）** 解决"双写"问题：当一个业务操作既需要**写数据库**又要**发送消息给消息中间件**时，二者不在一个事务里，就可能"数据库写了但消息没发"或"消息发了但数据库回滚"——系统进入不一致状态。

Outbox 的核心：**把要发送的消息当成业务数据的一部分，与业务变更一起写入同一张 outbox 表**。然后由一个独立的 **Outbox 处理器**（后台 Worker / CDC）轮询这张表，把"已确认"的消息投递到消息中间件。若投递失败，重试即可；由于消息已经持久化，永远不会丢。

关键属性：
- **原子性**：业务表 + outbox 表同事务写入。
- **至少一次投递**：处理器失败会重试，所以消费者必须**幂等**。
- **顺序保证**：可用 `OccurredAt + AggregateId` 作为分区键；不要把"强顺序"寄托在普通 Outbox 上（要用 Saga / 状态机）。

### 12.2 适用场景（When to use）

- **微服务间事件通信**：领域事件 → 集成事件 → 其他服务订阅。
- **跨数据库事务**：业务写 + 外部 API 副作用（邮件、推送、搜索索引）。
- **需要可靠消息传递**：金融、订单、库存等业务不允许"消息丢失"。
- **替代直接调用**："事件驱动"是 Outbox 的天然副产品。

不适用：实时性要求 < 50ms 的场景（Outbox 默认 1~5 秒轮询）；可容忍偶发消息丢失的日志/埋点业务。

### 12.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/Outbox/OutboxMessage.cs
namespace DDDJNet.Domain.Outbox;

public sealed class OutboxMessage
{
    public Guid Id { get; private set; }
    public string Type { get; private set; } = default!;        // OrderCreated
    public string Payload { get; private set; } = default!;     // JSON
    public DateTime OccurredOn { get; private set; }
    public DateTime? ProcessedOn { get; private set; }          // null = 未处理
    public int RetryCount { get; private set; }
    public string? Error { get; private set; }
    public string? CorrelationId { get; private set; }

    private OutboxMessage() { }

    public static OutboxMessage From(
        IDomainEvent @event, string correlationId) =>
        new()
        {
            Id = Guid.NewGuid(),
            Type = @event.GetType().Name,
            Payload = JsonSerializer.Serialize(@event, @event.GetType()),
            OccurredOn = DateTime.UtcNow,
            CorrelationId = correlationId
        };

    public void MarkProcessed() =>
        ProcessedOn = DateTime.UtcNow;

    public void RecordFailure(string error)
    {
        Error = error;
        RetryCount++;
    }
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Infrastructure/Persistence/Interceptors/OutboxSaveChangesInterceptor.cs
// ------------------------------------------------------------------
public sealed class OutboxSaveChangesInterceptor(
    ICurrentUserService currentUser) : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken ct = default)
    {
        var db = eventData.Context;
        if (db is null) return await base.SavingChangesAsync(eventData, result, ct);

        // 收集所有未发布的领域事件
        var aggregates = db.ChangeTracker
            .Entries<AggregateRoot<>>()
            .Where(e => e.State == EntityState.Added ||
                        e.State == EntityState.Modified);

        var outbox = db.Set<OutboxMessage>();
        var correlationId = currentUser.CorrelationId ?? Guid.NewGuid().ToString();

        foreach (var entry in aggregates)
        {
            var aggregate = (AggregateRoot)entry.Entity;
            foreach (var domainEvent in aggregate.DomainEvents)
            {
                outbox.Add(OutboxMessage.From(domainEvent, correlationId));
            }
            aggregate.ClearDomainEvents();
        }

        return await base.SavingChangesAsync(eventData, result, ct);
    }
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Infrastructure/Outbox/OutboxProcessor.cs
// ------------------------------------------------------------------
public sealed class OutboxProcessor(
    IServiceProvider services,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await ProcessBatchAsync(ct);
            await Task.Delay(TimeSpan.FromSeconds(2), ct);
        }
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IOutboxDbContext>();
        var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        var pending = await db.OutboxMessages
            .Where(m => m.ProcessedOn == null && m.RetryCount < 5)
            .OrderBy(m => m.OccurredOn)
            .Take(100)
            .ToListAsync(ct);

        foreach (var msg in pending)
        {
            try
            {
                await bus.PublishAsync(msg.Type, msg.Payload, ct);
                msg.MarkProcessed();
            }
            catch (Exception ex)
            {
                msg.RecordFailure(ex.Message);
                logger.LogWarning(ex, "Outbox 消息 {Id} 第 {Retry} 次失败",
                    msg.Id, msg.RetryCount);
            }
        }
        await db.SaveChangesAsync(ct);
    }
}
```

### 12.4 反模式（When NOT to use）

- ❌ **在领域方法里直接 `Bus.Publish`**——绕过了 Outbox 的"事务一致性"保证。
- ❌ **未配幂等消费**——`Retry` + 至少一次投递 = 业务方可能收到多次。
- ❌ **死信不处理**——`RetryCount >= 5` 后的消息需要有死信队列或人工干预流程。
- ❌ **Payload 包含 EF 实体**——序列化会爆 Proxy / 循环引用；只放 DTO。
- ❌ **长事务 + 大 Payload**——Outbox 表会膨胀；可加 `CleanupJob` 归档。

### 12.5 相关模式

- **领域事件**：Outbox 的内容就是领域事件序列化。
- **集成事件**：Outbox 把领域事件"翻译"成集成事件，发布到外部 Broker。
- **Saga**：长事务的每个本地事务都伴随一个 Outbox 消息。
- **Unit of Work**：SaveChanges 时 Outbox 与业务同写。

### 12.6 DDDJNet 中的位置

- Outbox 实体：[`src/DDDJNet.Domain/Outbox/OutboxMessage.cs`](../src/DDDJNet.Domain/Outbox/OutboxMessage.cs)
- EF 拦截器：[`src/DDDJNet.Infrastructure/Persistence/Interceptors/OutboxSaveChangesInterceptor.cs`](../src/DDDJNet.Infrastructure/Persistence/Interceptors/OutboxSaveChangesInterceptor.cs)
- 后台处理器：[`src/DDDJNet.Infrastructure/Outbox/OutboxProcessor.cs`](../src/DDDJNet.Infrastructure/Outbox/OutboxProcessor.cs)
- 配置：[`src/DDDJNet.Infrastructure/Persistence/Configurations/OutboxMessageConfiguration.cs`](../src/DDDJNet.Infrastructure/Persistence/Configurations/OutboxMessageConfiguration.cs)

### 12.7 Mermaid 图

```mermaid
sequenceDiagram
    participant App as CommandHandler
    participant DB as PostgreSQL
    participant Outbox as Outbox Table
    participant Proc as OutboxProcessor
    participant Bus as Message Bus
    participant Ext as External Service

    App->>DB: BEGIN TX
    App->>DB: INSERT Order
    App->>Outbox: INSERT OrderCreated (Type+Payload)
    App->>DB: COMMIT
    Note over App,DB: 原子性：业务 + 消息 同事务

    loop 每 2 秒
        Proc->>Outbox: SELECT WHERE ProcessedOn IS NULL
        Outbox-->>Proc: 100 条
        loop 每条
            Proc->>Bus: Publish(Type, Payload)
            alt 成功
                Bus->>Ext: 投递
                Proc->>Outbox: UPDATE ProcessedOn = NOW()
            else 失败
                Proc->>Outbox: UPDATE RetryCount++, Error
            end
        end
    end
```

---

## 13. Saga 模式（Saga Pattern）

### 13.1 意图（Intent）

**Saga** 解决"跨服务长事务"问题。一个业务流程（如"下单 → 扣库存 → 支付 → 发货"）涉及多个微服务，每个微服务只负责自己的本地事务。如何保证整体一致性？

传统分布式事务（2PC / XA）开销大、不易扩展；Saga 用**最终一致性**代替 ACID：

- **编排（Orchestration）**：一个中央协调者（OrderSaga）逐步调用每个服务，失败时触发**补偿操作**。
- **编舞（Choreography）**：每个服务发领域事件，下游订阅并执行；无中心协调者，靠事件流驱动。

DDDJNet 采用**编排 + 状态机 + Outbox** 三件套：用状态机建模 Saga 步骤，状态变更伴随 Outbox 消息发出，外部触发器（消息回调）推进状态。

### 13.2 适用场景（When to use）

- **跨多个微服务**的业务流程：订单 → 库存 → 支付 → 物流。
- **业务可接受最终一致**：5 秒 ~ 5 分钟内能完成即可。
- **需要补偿语义**：扣库存成功但支付失败 → 必须把库存还回去。
- **长事务**：整个流程可能跨秒级甚至分钟级（用户填表 + 第三方支付回调）。

不适用：要求强一致的金融核心账务；简单两服务两表直接用分布式事务更划算。

### 13.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Application/Ordering/Sagas/OrderSaga.cs
namespace DDDJNet.Application.Ordering.Sagas;

public enum OrderSagaState
{
    Started = 0,
    InventoryReserved = 1,
    PaymentAuthorized = 2,
    Completed = 10,
    InventoryRolledBack = 20,
    PaymentRefunded = 21,
    Compensated = 99
}

public sealed record OrderSaga(
    Guid Id,
    Guid OrderId,
    OrderSagaState State,
    Guid? InventoryReservationId,
    Guid? PaymentId,
    DateTime CreatedOn) : AggregateRoot<Guid>
{
    public static OrderSaga Start(Guid orderId, DateTime now) =>
        Apply(new OrderSagaStarted(Id: Guid.NewGuid(), OrderId: orderId, Now: now));

    private static OrderSaga Apply(OrderSagaStarted e) =>
        new(e.Id, e.OrderId, OrderSagaState.Started, null, null, e.Now);

    public OrderSaga OnInventoryReserved(Guid reservationId, DateTime now) =>
        Apply(new InventoryReserved(Id, reservationId, now));

    public OrderSaga OnPaymentAuthorized(Guid paymentId, DateTime now) =>
        Apply(new PaymentAuthorized(Id, paymentId, now));

    public OrderSaga Complete(DateTime now) =>
        Apply(new OrderSagaCompleted(Id, now));

    public OrderSaga Compensate(DateTime now) =>
        Apply(new OrderSagaCompensated(Id, now));
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Application/Ordering/Sagas/OrderSagaOrchestrator.cs
// ------------------------------------------------------------------
public sealed class OrderSagaOrchestrator(
    IInventoryService inventory,
    IPaymentService payment,
    IOrderSagaRepository sagas,
    IUnitOfWork uow) : INotificationHandler<OrderPlacedDomainEvent>
{
    public async Task Handle(
        OrderPlacedDomainEvent notification, CancellationToken ct)
    {
        var saga = OrderSaga.Start(notification.OrderId, DateTime.UtcNow);
        await sagas.AddAsync(saga, ct);

        try
        {
            // 步骤 1：预留库存
            var reservation = await inventory.ReserveAsync(
                notification.Items, ct);
            saga.OnInventoryReserved(reservation.Id, DateTime.UtcNow);
            await uow.SaveChangesAsync(ct);

            // 步骤 2：发起支付
            var auth = await payment.AuthorizeAsync(
                notification.OrderId, notification.Total, ct);
            saga.OnPaymentAuthorized(auth.PaymentId, DateTime.UtcNow);
            await uow.SaveChangesAsync(ct);

            saga.Complete(DateTime.UtcNow);
            await uow.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            // 触发补偿
            if (saga.InventoryReservationId.HasValue)
                await inventory.ReleaseAsync(saga.InventoryReservationId.Value, ct);
            if (saga.PaymentId.HasValue)
                await payment.RefundAsync(saga.PaymentId.Value, ct);
            saga.Compensate(DateTime.UtcNow);
            await uow.SaveChangesAsync(ct);
        }
    }
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Application/Ordering/Sagas/OrderSagaProjector.cs（读模型）
// ------------------------------------------------------------------
public sealed class OrderSagaProjector :
    INotificationHandler<OrderPlacedDomainEvent>,
    INotificationHandler<InventoryReservedIntegrationEvent>,
    INotificationHandler<PaymentAuthorizedIntegrationEvent>
{
    public Task Handle(OrderPlacedDomainEvent e, CancellationToken ct) =>
        UpdateProjectionAsync(e.OrderId, "InventoryPending", ct);

    public Task Handle(InventoryReservedIntegrationEvent e, CancellationToken ct) =>
        UpdateProjectionAsync(e.OrderId, "PaymentPending", ct);

    public Task Handle(PaymentAuthorizedIntegrationEvent e, CancellationToken ct) =>
        UpdateProjectionAsync(e.OrderId, "Completed", ct);

    private async Task UpdateProjectionAsync(
        Guid orderId, string status, CancellationToken ct)
    {
        // 写入读模型：order_status_view
    }
}
```

### 13.4 反模式（When NOT to use）

- ❌ **Saga 步骤里再调 Saga**——嵌套 Saga 是地狱，状态恢复几乎不可能。
- ❌ **没有 Idempotency Key**——重试时可能"重复扣库存"。
- ❌ **补偿操作非幂等**——`refund` 必须能识别"已退款"再跳过。
- ❌ **Saga 状态超过 10 步**——复杂度爆炸，应该拆服务或换状态机库（Stateless、Workflow Core）。
- ❌ **忽略可观测性**——Saga 跨服务调用，链路追踪是必需的（OpenTelemetry）。

### 13.5 相关模式

- **Outbox**：Saga 的"通知机制"——状态变更通过 Outbox 发出。
- **领域事件 / 集成事件**：Saga 的步骤触发器。
- **状态机**：Saga 内部就是状态机。
- **领域服务**：每个 Saga 步骤都是跨聚合的纯函数。

### 13.6 DDDJNet 中的位置

- Saga 状态机：[`src/DDDJNet.Application/Ordering/Sagas/OrderSaga.cs`](../src/DDDJNet.Application/Ordering/Sagas/OrderSaga.cs)（待新增）
- 编排器：[`src/DDDJNet.Application/Ordering/Sagas/OrderSagaOrchestrator.cs`](../src/DDDJNet.Application/Ordering/Sagas/OrderSagaOrchestrator.cs)
- 读模型投影：[`src/DDDJNet.Application/Ordering/Sagas/OrderSagaProjector.cs`](../src/DDDJNet.Application/Ordering/Sagas/OrderSagaProjector.cs)
- 微服务全景：[`./MICROSERVICES.md`](./MICROSERVICES.md)

### 13.7 Mermaid 图

```mermaid
stateDiagram-v2
    [*] --> Started
    Started --> InventoryReserved: ReserveAsync OK
    Started --> Compensated: ReserveAsync Fail
    InventoryReserved --> PaymentAuthorized: AuthorizeAsync OK
    InventoryReserved --> Compensated: AuthorizeAsync Fail
    PaymentAuthorized --> Completed: All OK
    Compensated --> InventoryRolledBack: Release Stock
    Compensated --> PaymentRefunded: Refund Payment
    InventoryRolledBack --> [*]
    PaymentRefunded --> [*]
    Completed --> [*]
```

---

## 14. 领域服务（Domain Service）

### 14.1 意图（Intent）

**领域服务** 是 DDD 中"**不属于任何实体/值对象**"的纯业务逻辑。它的出现是因为：有些业务规则**横跨多个聚合根**，放到任何一个聚合根上都不合理。

领域服务有三个铁律：

1. **无状态**：不保存字段，所有输入都从参数来。
2. **纯业务**：只做"业务规则判断/计算"，不做 IO（不发邮件、不查 DB——若需要 IO，那是**基础设施服务**）。
3. **命名是业务动词**：`TransferService`、`PricingService`、`RoutePlanner`。

**注意区别**：

- **领域服务**：业务规则，与具体用例无关，可被多个应用服务复用。
- **应用服务**：编排用例（Command → 加载聚合 → 调领域服务 → 持久化）。
- **基础设施服务**：与外部 IO 相关（`IEmailSender`、`IPaymentGateway`），属于基础设施层。

### 14.2 适用场景（When to use）

- **跨聚合的纯逻辑**：转账（A 账户扣款 + B 账户加款），不归 A 也不归 B。
- **复杂计算**：运费计算（重量 × 距离 × 折扣 × 货币换算）。
- **业务规则判定**：是否符合促销条件、是否符合风控规则。
- **校验组合**：多个字段组合的复合规则。

不适用：单聚合内的逻辑——那是实体方法。外部 IO——那是基础设施。

### 14.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/Ordering/Shared/PricingService.cs
namespace DDDJNet.Domain.Ordering.Shared;

/// <summary>
/// 价格领域服务：计算订单折后金额
/// </summary>
public sealed class PricingService(IDateTimeProvider clock)
{
    private static readonly TimeSpan HappyHour = TimeSpan.FromHours(2);

    public Result<Money> CalculateOrderTotal(
        IReadOnlyCollection<OrderItem> items,
        IReadOnlyCollection<Discount> discounts,
        Customer customer)
    {
        if (items.Count == 0)
            return Error.Validation("order.items.empty", "订单无商品");

        // 1. 原始小计
        var subtotal = items
            .Select(i => i.UnitPrice.Multiply(i.Quantity))
            .Aggregate(Money.Zero("CNY"), (acc, m) => acc + m);

        // 2. 应用折扣
        var discount = Money.Zero("CNY");
        foreach (var d in discounts)
        {
            var applied = d.Apply(subtotal - discount, customer);
            if (applied.IsFailure) return applied.Error;
            discount = discount + applied.Value;
        }

        // 3. 会员日 9 折
        if (IsMemberDay(clock.UtcNow))
            discount = discount + (subtotal - discount) * 0.1m;

        return subtotal - discount;
    }

    private static bool IsMemberDay(DateTime now) =>
        now.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
        && now.Hour is >= 10 and < 12;
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Domain/Ordering/Shared/TransferService.cs（跨聚合）
// ------------------------------------------------------------------
public sealed class TransferService(IUnitOfWork uow)
{
    public async Task<Result> TransferAsync(
        AccountId from, AccountId to, Money amount, CancellationToken ct)
    {
        if (amount <= Money.Zero(amount.Currency))
            return Error.Validation("transfer.amount.positive", "金额必须为正");

        // 通过仓储加载——但只读，不持久化
        var fromAcc = await uow.Repository<Account>()
            .GetByIdAsync(from, ct);
        var toAcc = await uow.Repository<Account>()
            .GetByIdAsync(to, ct);

        if (fromAcc is null) return Error.NotFound("account.from", "源账户不存在");
        if (toAcc is null)   return Error.NotFound("account.to",   "目标账户不存在");
        if (fromAcc.Balance < amount)
            return Error.Conflict("account.balance", "余额不足");

        // 业务操作在聚合根上
        var withdraw = fromAcc.Withdraw(amount);
        if (withdraw.IsFailure) return withdraw;

        var deposit = toAcc.Deposit(amount);
        if (deposit.IsFailure) return deposit;

        return Result.Success();
    }
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Domain/Ordering/Shared/IInventoryService.cs（接口优先）
// ------------------------------------------------------------------
public interface IDomainPricingService
{
    Result<Money> CalculateOrderTotal(
        IReadOnlyCollection<OrderItem> items,
        IReadOnlyCollection<Discount> discounts,
        Customer customer);
}

// ------------------------------------------------------------------
// 文件 4：使用方式
// ------------------------------------------------------------------
public sealed class PlaceOrderHandler(
    IOrderRepository orders,
    IDomainPricingService pricing,
    IUnitOfWork uow)
{
    public async Task<Result<OrderDto>> Handle(
        PlaceOrderCommand cmd, CancellationToken ct)
    {
        var itemsResult = OrderItem.CreateMany(cmd.Items);
        if (itemsResult.IsFailure) return itemsResult.Error;

        var price = pricing.CalculateOrderTotal(
            itemsResult.Value, cmd.Discounts, customer);
        if (price.IsFailure) return price.Error;

        var order = Order.Place(
            OrderId.New(), customer.Id, price.Value, itemsResult.Value);
        if (order.IsFailure) return order.Error;

        await orders.AddAsync(order.Value, ct);
        await uow.SaveChangesAsync(ct);
        return OrderDto.From(order.Value);
    }
}
```

### 14.4 反模式（When NOT to use）

- ❌ **领域服务里调 `IEmailSender`**——IO 是基础设施的事，领域服务只做"判断"。
- ❌ **领域服务保存字段**——破坏无状态原则。
- ❌ **把简单逻辑也抽成服务**——`CalculateTotal()` 若只调聚合根方法，直接在聚合根里做。
- ❌ **命名为 `Manager` / `Helper`**——这些是"上帝类"的味道，业务动词（Calculate/Transfer/Allocate）才是领域服务。
- ❌ **领域服务返回 Entity**——应该返回 `Result` 或 `Value Object`。

### 14.5 相关模式

- **实体 / 聚合根**：领域服务操作的对象。
- **应用服务**：编排领域服务完成用例。
- **策略模式**：领域服务的"算法族"可以用策略拆分。
- **Result 模式**：领域服务应返回 `Result`。

### 14.6 DDDJNet 中的位置

- 定价服务：[`src/DDDJNet.Domain/Ordering/Shared/PricingService.cs`](../src/DDDJNet.Domain/Ordering/Shared/PricingService.cs)
- 转账服务：[`src/DDDJNet.Domain/Ordering/Shared/TransferService.cs`](../src/DDDJNet.Domain/Ordering/Shared/TransferService.cs)
- 应用层调用：[`src/DDDJNet.Application/Ordering/Orders/Commands/CreateOrderCommandHandler.cs`](../src/DDDJNet.Application/Ordering/Orders/Commands/CreateOrderCommandHandler.cs)

### 14.7 Mermaid 图

```mermaid
classDiagram
    class Customer {
        +Money Wallet
    }
    class Order {
        +Money Total
        +Place() Result
    }
    class PricingService {
        -IDateTimeProvider clock
        +CalculateOrderTotal() Result~Money~
    }
    class TransferService {
        -IUnitOfWork uow
        +TransferAsync() Result
    }
    Customer --> PricingService : 依赖
    Order --> PricingService : 依赖
    TransferService --> Customer : 操作
    TransferService --> Order : 操作
    class AppHandler {
        +Handle() Result
    }
    AppHandler --> PricingService
    AppHandler --> TransferService
```

---

## 15. 应用服务（Application Service）

### 15.1 意图（Intent）

**应用服务** 是用例（Use Case）的载体，是**业务编排层**——它不包含业务规则，但负责按顺序调用聚合根、领域服务、仓储、UnitOfWork，把一个 Command 变成"业务变更 + 副作用"的完整流程。

应用服务的核心职责：

1. **DTO 映射**：把外部 Command 转成内部领域对象；把领域对象转成 DTO 返回。
2. **事务边界**：所有持久化操作在一个 UnitOfWork 内，要么都成功要么都回滚。
3. **权限校验**：检查当前用户是否允许执行该操作。
4. **编排领域对象**：调仓储加载、调领域服务/聚合根方法、持久化。
5. **触发副作用**：调基础设施服务（发邮件、发消息）。

应用服务**不知道**路由、HTTP 状态码、JSON 序列化——这些归 API 层。

### 15.2 适用场景（When to use）

- 任何需要"事务边界 + 编排"的用例。
- Command 端（写）：永远需要。
- Query 端（读）：可绕过应用服务直接用读模型 DbContext。

### 15.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Application/Ordering/Orders/Commands/UpdateOrderStatusCommand.cs
namespace DDDJNet.Application.Ordering.Orders.Commands;

public sealed record UpdateOrderStatusCommand(
    Guid OrderId,
    OrderStatus NewStatus,
    string? Reason
) : IRequest<Result<OrderDto>>;

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Application/Ordering/Orders/Commands/UpdateOrderStatusCommandHandler.cs
// ------------------------------------------------------------------
public sealed class UpdateOrderStatusCommandHandler(
    IOrderRepository orders,
    ICurrentUserService currentUser,
    IUnitOfWork uow,
    IDateTimeProvider clock,
    ILogger<UpdateOrderStatusCommandHandler> logger) :
    IRequestHandler<UpdateOrderStatusCommand, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(
        UpdateOrderStatusCommand cmd, CancellationToken ct)
    {
        // 1. 权限校验
        if (!currentUser.HasRole("OrderEditor"))
            return Error.Forbidden("order.permission", "无权限修改订单");

        // 2. 加载聚合
        var order = await orders.GetByIdAsync(
            new OrderId(cmd.OrderId), ct);
        if (order is null)
            return Error.NotFound("order.notfound", "订单不存在");

        // 3. 调用领域方法
        var result = cmd.NewStatus switch
        {
            OrderStatus.Cancelled => order.Cancel(cmd.Reason, clock),
            OrderStatus.Shipped   => order.MarkShipped(clock),
            OrderStatus.Delivered => order.MarkDelivered(clock),
            _ => Error.Validation("order.status.invalid", "状态非法")
        };
        if (result.IsFailure) return result.Error;

        // 4. 持久化（Outbox 拦截器自动把领域事件写入 Outbox 表）
        await uow.SaveChangesAsync(ct);

        logger.LogInformation("订单 {Id} 状态变更为 {Status}",
            order.Id, cmd.NewStatus);

        return OrderDto.From(order);
    }
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Application/Common/Interfaces/IApplicationDbContext.cs
// ------------------------------------------------------------------
public interface IApplicationDbContext
{
    DbSet<Order> Orders { get; }
    DbSet<Customer> Customers { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Application/Common/Behaviors/UnitOfWorkBehavior.cs
// ------------------------------------------------------------------
public sealed class UnitOfWorkBehavior<TRequest, TResponse>(
    IUnitOfWork uow) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        // 只对 Command 开启事务（命名约定：以 Command 结尾）
        if (request is not ICommand<TResponse>) return await next(ct);

        await using var tx = await uow.BeginTransactionAsync(ct);
        try
        {
            var response = await next(ct);
            await uow.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return response;
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }
}
```

### 15.4 反模式（When NOT to use）

- ❌ **应用服务里写业务规则**——应该下沉到聚合根 / 领域服务。
- ❌ **直接返回 EF Entity**——DTO 边界必须存在。
- ❌ **应用服务互相调用**——形成调用网，应通过领域服务共享逻辑。
- ❌ **Command + 业务 + 副作用 混在一起**——清晰分层：Command → 领域编排 → 副作用（事件 / 基础设施）。
- ❌ **应用服务写大量 if/else 业务流程**——超过 50 行的 Handle 通常意味着该用 Saga / 状态机。

### 15.5 相关模式

- **CQRS**：应用服务是 Command 端的核心。
- **MediatR / Pipeline Behavior**：应用服务的"装饰器"机制。
- **Unit of Work**：事务边界。
- **Result 模式**：应用服务统一返回 `Result`。
- **AOP / Pipeline Behavior**：日志、验证、事务等横切。

### 15.6 DDDJNet 中的位置

- Command 处理器：[`src/DDDJNet.Application/Ordering/Orders/Commands/`](../src/DDDJNet.Application/Ordering/Orders/Commands/)
- 行为管道：[`src/DDDJNet.Application/Common/Behaviors/`](../src/DDDJNet.Application/Common/Behaviors/)
- DbContext 抽象：[`src/DDDJNet.Application/Common/Interfaces/IApplicationDbContext.cs`](../src/DDDJNet.Application/Common/Interfaces/IApplicationDbContext.cs)

### 15.7 Mermaid 图

```mermaid
sequenceDiagram
    participant API as API Endpoint
    participant Med as MediatR
    participant Val as ValidationBehavior
    participant UoW as UnitOfWorkBehavior
    participant Log as LoggingBehavior
    participant H as CommandHandler
    participant Repo as IRepository
    participant DB as PostgreSQL

    API->>Med: Send(CreateOrderCommand)
    Med->>Val: Validate(cmd)
    Val-->>Med: OK
    Med->>UoW: Begin TX
    UoW->>Log: Log "Handle"
    Log->>H: Handle(cmd)
    H->>Repo: GetByIdAsync(Customer)
    Repo->>DB: SELECT
    DB-->>Repo: Customer
    Repo-->>H: Customer
    H->>H: order.Place()
    H->>Repo: AddAsync(order)
    Repo->>DB: INSERT
    H-->>Log: Result<OrderDto>
    Log-->>UoW: Result
    UoW->>DB: COMMIT
    UoW-->>Med: Result
    Med-->>API: 200 OK
```

---

## 16. 工厂方法（Factory Method）

### 16.1 意图（Intent）

**工厂方法** 解决"复杂对象的创建"问题：实体/聚合根的构造往往涉及多个步骤、多个不变量校验、可能需要从仓储加载依赖。如果把这些逻辑散在构造函数或 Application Service 中，会出现：

- 构造函数参数爆炸（`new Order(id, custId, addr, items, status, total, ...)`）。
- 校验重复：每个 new 的地方都要写一遍。
- 业务语义模糊：`new Order()` 不能表达"下单"这个业务动作。

工厂方法把"创建"封装成**有业务语义**的静态方法：

- `Order.Place(...)`：表达"下了一个订单"。
- `Customer.Register(...)`：表达"注册了一个客户"。
- `Money.Of(100, "CNY")`：表达"100 元人民币"。

### 16.2 适用场景（When to use）

- 创建时需要**复杂校验**（邮箱格式、密码强度、库存充足）。
- 需要**默认值计算**（默认状态、默认时间）。
- 需要**外部依赖**（查 ID 生成器、加载其他聚合）。
- 构造过程**可能失败**——返回 `Result<T>` 而不是抛异常。

不适用：简单 DTO（直接 `new`）；值对象（已经用 record 提供 copy-with）。

### 16.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/Ordering/Orders/Order.cs（聚合根 + 工厂）
namespace DDDJNet.Domain.Ordering.Orders;

public sealed class Order : AggregateRoot<OrderId>
{
    public CustomerId CustomerId { get; private set; } = default!;
    public OrderStatus Status { get; private set; }
    public Address ShippingAddress { get; private set; } = default!;
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items;
    public Money Total { get; private set; }
    public DateTime CreatedOn { get; private set; }
    public DateTime? UpdatedOn { get; private set; }

    // EF Core
    private Order() { }

    /// <summary>工厂：下新订单</summary>
    public static Result<Order> Place(
        OrderId id,
        CustomerId customerId,
        Address shippingAddress,
        IReadOnlyList<OrderItemDraft> drafts,
        IDateTimeProvider clock)
    {
        // 1. 校验
        if (drafts is null || drafts.Count == 0)
            return Error.Validation("order.items.empty", "订单必须包含商品");

        // 2. 创建内部对象
        var itemsResult = OrderItem.CreateMany(drafts);
        if (itemsResult.IsFailure) return itemsResult.Error;

        var total = itemsResult.Value
            .Select(i => i.UnitPrice.Multiply(i.Quantity))
            .Aggregate(Money.Zero("CNY"), (acc, m) => acc + m);

        // 3. 构造聚合
        var order = new Order
        {
            Id = id,
            CustomerId = customerId,
            Status = OrderStatus.Created,
            ShippingAddress = shippingAddress,
            Total = total,
            CreatedOn = clock.UtcNow
        };
        order._items.AddRange(itemsResult.Value);

        // 4. 发出领域事件
        order.RaiseDomainEvent(new OrderPlacedDomainEvent(
            order.Id, order.CustomerId, order.Total, clock.UtcNow));

        return Result.Success(order);
    }

    // 领域方法
    public Result Cancel(string? reason, IDateTimeProvider clock)
    {
        if (Status == OrderStatus.Shipped)
            return Error.Conflict("order.cancel.shipped", "已发货无法取消");
        Status = OrderStatus.Cancelled;
        UpdatedOn = clock.UtcNow;
        RaiseDomainEvent(new OrderCancelledDomainEvent(Id, reason, clock.UtcNow));
        return Result.Success();
    }
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Domain/Ordering/Orders/OrderItem.cs
// ------------------------------------------------------------------
public sealed class OrderItem : ValueObject
{
    public Sku Sku { get; }
    public Money UnitPrice { get; }
    public int Quantity { get; }

    private OrderItem(Sku sku, Money unitPrice, int quantity)
    {
        Sku = sku;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    /// <summary>工厂：创建单个 OrderItem</summary>
    public static Result<OrderItem> Create(Sku sku, Money unitPrice, int quantity)
    {
        if (quantity <= 0)
            return Error.Validation("orderitem.qty.positive", "数量必须为正");
        if (unitPrice < Money.Zero(unitPrice.Currency))
            return Error.Validation("orderitem.price.negative", "价格不能为负");
        return new OrderItem(sku, unitPrice, quantity);
    }

    /// <summary>批量工厂：事务性创建</summary>
    public static Result<IReadOnlyList<OrderItem>> CreateMany(
        IReadOnlyList<OrderItemDraft> drafts)
    {
        var items = new List<OrderItem>(drafts.Count);
        foreach (var d in drafts)
        {
            var item = Create(d.Sku, d.UnitPrice, d.Quantity);
            if (item.IsFailure) return item.Error;
            items.Add(item.Value);
        }
        return items;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Sku;
        yield return UnitPrice;
        yield return Quantity;
    }
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Domain/Ordering/Customers/Customer.cs（复杂工厂）
// ------------------------------------------------------------------
public sealed class Customer : AggregateRoot<CustomerId>
{
    public Email Email { get; private set; } = default!;
    public string DisplayName { get; private set; } = string.Empty;
    public CustomerStatus Status { get; private set; }
    public DateTime CreatedOn { get; private set; }

    private Customer() { }

    /// <summary>工厂：注册新客户（生成 Id + 校验邮箱唯一）</summary>
    public static async Task<Result<Customer>> RegisterAsync(
        Email email,
        string displayName,
        ICustomerUniquenessChecker uniqueness,
        IIdGenerator idGen,
        IDateTimeProvider clock,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            return Error.Validation("customer.name.required", "客户名不能为空");

        if (await uniqueness.IsEmailTakenAsync(email, ct))
            return Error.Conflict("customer.email.taken", "邮箱已被注册");

        var customer = new Customer
        {
            Id = CustomerId.From(idGen.NewId()),
            Email = email,
            DisplayName = displayName.Trim(),
            Status = CustomerStatus.Active,
            CreatedOn = clock.UtcNow
        };
        customer.RaiseDomainEvent(new CustomerRegisteredDomainEvent(
            customer.Id, customer.Email, clock.UtcNow));
        return Result.Success(customer);
    }
}
```

### 16.4 反模式（When NOT to use）

- ❌ **公开构造函数 + 工厂并存**——破坏不变量收口。构造函数应该是 `private`（EF 用）。
- ❌ **工厂里做持久化**——工厂应该是"纯创建"；持久化归仓储 / 应用服务。
- ❌ **每个类都有 `Create`**——简单 POD 不需要工厂。
- ❌ **工厂命名是 `Build` / `Make` / `New`**——业务动词（`Place`/`Register`/`Open`）更有意义。
- ❌ **返回 Entity 而不是 Result**——工厂可能失败，调用方要明确处理。

### 16.5 相关模式

- **实体 / 聚合根**：工厂是它们的"出生之门"。
- **Result 模式**：工厂可能失败，必须返回 `Result<T>`。
- **值对象**：简单 VO 用 `record` 自带的工厂即可。

### 16.6 DDDJNet 中的位置

- 聚合根工厂：[`src/DDDJNet.Domain/Ordering/Orders/Order.cs`](../src/DDDJNet.Domain/Ordering/Orders/Order.cs)
- 客户工厂：[`src/DDDJNet.Domain/Ordering/Customers/Customer.cs`](../src/DDDJNet.Domain/Ordering/Customers/Customer.cs)
- 测试用例：[`tests/DDDJNet.Tests/OrderFactoryTests.cs`](../tests/DDDJNet.Tests/OrderFactoryTests.cs)

### 16.7 Mermaid 图

```mermaid
flowchart TD
    A[Application Service] -->|Order.Place| B[Factory Method]
    B --> C{Validate}
    C -- Fail --> D[Result.Failure]
    C -- OK --> E[Create OrderItem]
    E --> F{All items OK?}
    F -- No --> D
    F -- Yes --> G[Calculate Total]
    G --> H[new Order]
    H --> I[RaiseDomainEvent]
    I --> J[Result.Success]
    J --> K[Repository.AddAsync]
    K --> L[UnitOfWork.SaveChanges]
```

---

## 17. 策略模式（Strategy Pattern）

### 17.1 意图（Intent）

**策略模式** 把"一系列可互换的算法"封装成实现同一接口的不同类，让算法独立于使用它的客户端变化。在 DDD 中，策略的常见应用：

- **支付方式**：支付宝、微信、信用卡——同一接口，不同实现。
- **运费计算**：按重量、按体积、按件数、阶梯计价。
- **折扣策略**：满减、百分比、买一送一。
- **通知渠道**：短信、邮件、推送。

策略模式的好处：

1. **开闭原则**：新增策略不改老代码。
2. **可测性**：每个策略独立测试。
3. **运行时切换**：根据条件选不同策略。

### 17.2 适用场景（When to use）

- **多种算法完成同一件事**：运费、折扣、支付。
- **业务规则频繁变化**：经常加新渠道、新规则。
- **消除大段 if/else**：`if (type == "A") ... else if (type == "B") ...` 是策略的味道。

不适用：只有一种实现且不会变；策略只有一行代码；策略之间没有共同"输入输出"。

### 17.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/Ordering/Payments/PaymentStrategy.cs（接口）
namespace DDDJNet.Domain.Ordering.Payments;

public sealed record PaymentRequest(
    Money Amount,
    CustomerId CustomerId,
    OrderId OrderId,
    IReadOnlyDictionary<string, string> Metadata);

public sealed record PaymentResult(
    Guid TransactionId,
    Money Amount,
    DateTime ProcessedOn,
    string Provider);

public interface IPaymentStrategy
{
    /// <summary>策略的唯一标识，用于运行时选择</summary>
    string Name { get; }

    /// <summary>支持的支付方式判断</summary>
    bool CanHandle(PaymentRequest request);

    /// <summary>执行支付</summary>
    Task<Result<PaymentResult>> ProcessAsync(
        PaymentRequest request, CancellationToken ct);

    /// <summary>退款（反向）</summary>
    Task<Result> RefundAsync(
        Guid transactionId, Money amount, CancellationToken ct);
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Infrastructure/Payments/AlipayStrategy.cs
// ------------------------------------------------------------------
public sealed class AlipayStrategy(
    IAlipayClient alipay,
    ILogger<AlipayStrategy> logger) : IPaymentStrategy
{
    public string Name => "alipay";

    public bool CanHandle(PaymentRequest request) =>
        request.Metadata.TryGetValue("channel", out var ch) && ch == "alipay";

    public async Task<Result<PaymentResult>> ProcessAsync(
        PaymentRequest req, CancellationToken ct)
    {
        try
        {
            var resp = await alipay.CreateOrderAsync(
                req.OrderId.Value.ToString(),
                req.Amount.Amount,
                "下单支付", ct);
            return Result.Success(new PaymentResult(
                resp.TradeNo, req.Amount, DateTime.UtcNow, "alipay"));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "支付宝支付失败");
            return Error.External("payment.alipay", "支付失败：" + ex.Message);
        }
    }

    public async Task<Result> RefundAsync(
        Guid transactionId, Money amount, CancellationToken ct)
    {
        await alipay.RefundAsync(transactionId.ToString(), amount.Amount, ct);
        return Result.Success();
    }
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Infrastructure/Payments/WechatPayStrategy.cs（类似，省略）
// ------------------------------------------------------------------

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Domain/Ordering/Payments/PaymentRouter.cs（策略路由器）
// ------------------------------------------------------------------
public sealed class PaymentRouter(IEnumerable<IPaymentStrategy> strategies)
{
    private readonly IReadOnlyDictionary<string, IPaymentStrategy> _byName =
        strategies.ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);

    public IPaymentStrategy Resolve(PaymentRequest request)
    {
        var strategy = strategies.FirstOrDefault(s => s.CanHandle(request));
        if (strategy is null)
            return new NullPaymentStrategy();
        return strategy;
    }

    public IPaymentStrategy ResolveByName(string name)
    {
        if (_byName.TryGetValue(name, out var s)) return s;
        return new NullPaymentStrategy();
    }
}

public sealed class NullPaymentStrategy : IPaymentStrategy
{
    public string Name => "none";
    public bool CanHandle(PaymentRequest r) => true;
    public Task<Result<PaymentResult>> ProcessAsync(
        PaymentRequest r, CancellationToken ct) =>
        Task.FromResult<Result<PaymentResult>>(
            Error.NotFound("payment.strategy", "无可用支付方式"));
    public Task<Result> RefundAsync(
        Guid id, Money m, CancellationToken ct) =>
        Task.FromResult(Result.Success());
}

// ------------------------------------------------------------------
// 文件 5：注册到 DI
// ------------------------------------------------------------------
public static class PaymentServiceCollectionExtensions
{
    public static IServiceCollection AddPaymentStrategies(
        this IServiceCollection services)
    {
        // 用 Scrutor 自动扫描所有 IPaymentStrategy 实现
        services.Scan(scan => scan
            .FromAssemblyOf<AlipayStrategy>()
            .AddClasses(c => c.AssignableTo<IPaymentStrategy>())
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.AddScoped<PaymentRouter>();
        return services;
    }
}

// ------------------------------------------------------------------
// 文件 6：应用层使用
// ------------------------------------------------------------------
public sealed class PayOrderHandler(
    PaymentRouter router,
    IOrderRepository orders,
    IUnitOfWork uow) : IRequestHandler<PayOrderCommand, Result<PaymentResult>>
{
    public async Task<Result<PaymentResult>> Handle(
        PayOrderCommand cmd, CancellationToken ct)
    {
        var order = await orders.GetByIdAsync(cmd.OrderId, ct);
        if (order is null)
            return Error.NotFound("order.notfound", "订单不存在");

        var request = new PaymentRequest(
            order.Total, order.CustomerId, order.Id, cmd.Metadata);
        var strategy = router.Resolve(request);
        var payment = await strategy.ProcessAsync(request, ct);
        if (payment.IsFailure) return payment;

        order.MarkPaid(payment.Value.TransactionId);
        await uow.SaveChangesAsync(ct);
        return payment;
    }
}
```

### 17.4 反模式（When NOT to use）

- ❌ **策略里塞状态**——策略应该是无状态的。
- ❌ **用 switch 替代策略**——每次新增都要改 switch，违反 OCP。
- ❌ **策略互相依赖**——形成调用图，应该用责任链或管道替代。
- ❌ **策略过多且命名混乱**——3 个以内可以接受；20 个时应该重新审视边界。
- ❌ **把简单 if 抽成策略**——`if (user.IsVip) price * 0.9` 不需要策略。

### 17.5 相关模式

- **领域服务**：策略可视为"领域服务的算法族"。
- **工厂方法**：策略路由本质是工厂。
- **Specification**：策略的"输入判定"可以用 Specification 表达。
- **AOP / Decorator**：可用装饰器给策略附加日志、监控。

### 17.6 DDDJNet 中的位置

- 策略接口：[`src/DDDJNet.Domain/Ordering/Payments/IPaymentStrategy.cs`](../src/DDDJNet.Domain/Ordering/Payments/IPaymentStrategy.cs)
- 策略实现：[`src/DDDJNet.Infrastructure/Payments/`](../src/DDDJNet.Infrastructure/Payments/)
- 注册扩展：[`src/DDDJNet.Infrastructure/DependencyInjection.cs`](../src/DDDJNet.Infrastructure/DependencyInjection.cs)

### 17.7 Mermaid 图

```mermaid
classDiagram
    class IPaymentStrategy {
        <<interface>>
        +string Name
        +CanHandle(PaymentRequest) bool
        +ProcessAsync() Result~PaymentResult~
        +RefundAsync() Result
    }
    class AlipayStrategy {
        -IAlipayClient alipay
        +ProcessAsync() Result
    }
    class WechatPayStrategy {
        -IWechatClient wechat
        +ProcessAsync() Result
    }
    class CreditCardStrategy {
        -IPaymentGateway gateway
        +ProcessAsync() Result
    }
    class NullPaymentStrategy {
        +ProcessAsync() Result~Failure~
    }
    class PaymentRouter {
        -IEnumerable~IPaymentStrategy~ strategies
        +Resolve(PaymentRequest) IPaymentStrategy
    }
    IPaymentStrategy <|.. AlipayStrategy
    IPaymentStrategy <|.. WechatPayStrategy
    IPaymentStrategy <|.. CreditCardStrategy
    IPaymentStrategy <|.. NullPaymentStrategy
    PaymentRouter --> IPaymentStrategy
```

---

## 18. 规约求值器（Specification Evaluator）

### 18.1 意图（Intent）

**Specification Evaluator** 是把 **Specification 模式** 翻译成底层查询（EF Core Expression / SQL） 的"翻译器"。在 DDDJNet 中，仓储只暴露 `ListAsync(ISpecification<T>)`，而 `ISpecification<T>` 只描述"想查什么"（Where、Include、OrderBy），怎么查由 Evaluator 决定。

Evaluator 的好处：

1. **可替换性**：同一份 Specification 既可走 EF Core（生产环境），也可走内存 List（单元测试）。
2. **可观测性**：Evaluator 可注入 SQL 标签、慢查询日志。
3. **关注点分离**：业务表达（Specification）vs 数据查询实现（Evaluator）。

### 18.2 适用场景（When to use）

- 需要为同一查询"切换数据源"（EF / In-Memory / 其它 ORM）。
- 想要在查询中加统一的**横切行为**（TagWith、日志、计时）。
- 多团队协作：业务团队维护 Specification，基础设施团队维护 Evaluator。

不适用：只有一个数据源；查询逻辑极其简单不需要抽象。

### 18.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Shared/Specifications/ISpecification.cs
namespace DDDJNet.Shared.Specifications;

public interface ISpecification<T>
{
    Expression<Func<T, bool>>? Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    List<string> IncludeStrings { get; }
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }
    int Take { get; }
    int Skip { get; }
    bool IsPagingEnabled { get; }
    string? Tag { get; }
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Shared/Specifications/Specification.cs
// ------------------------------------------------------------------
public abstract class Specification<T> : ISpecification<T>
{
    public Expression<Func<T, bool>>? Criteria { get; protected set; }
    public List<Expression<Func<T, object>>> Includes { get; } = new();
    public List<string> IncludeStrings { get; } = new();
    public Expression<Func<T, object>>? OrderBy { get; private set; }
    public Expression<Func<T, object>>? OrderByDescending { get; private set; }
    public int Take { get; private set; }
    public int Skip { get; private set; }
    public bool IsPagingEnabled { get; private set; }
    public string? Tag { get; protected set; }

    protected void AddInclude(Expression<Func<T, object>> include) =>
        Includes.Add(include);
    protected void AddInclude(string include) =>
        IncludeStrings.Add(include);
    protected void ApplyPaging(int skip, int take)
    {
        Skip = skip; Take = take; IsPagingEnabled = true;
    }
    protected void ApplyOrderBy(Expression<Func<T, object>> expr) =>
        OrderBy = expr;
    protected void ApplyOrderByDescending(Expression<Func<T, object>> expr) =>
        OrderByDescending = expr;
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Infrastructure/Persistence/EfSpecificationEvaluator.cs
// ------------------------------------------------------------------
public static class EfSpecificationEvaluator<T> where T : class
{
    public static IQueryable<T> GetQuery(
        IQueryable<T> input, ISpecification<T> spec)
    {
        var query = input;

        // 1. Where
        if (spec.Criteria is not null)
            query = query.Where(spec.Criteria);

        // 2. Includes
        query = spec.Includes
            .Aggregate(query, (current, include) => current.Include(include));
        query = spec.IncludeStrings
            .Aggregate(query, (current, include) => current.Include(include));

        // 3. OrderBy
        if (spec.OrderBy is not null)
            query = query.OrderBy(spec.OrderBy);
        else if (spec.OrderByDescending is not null)
            query = query.OrderByDescending(spec.OrderByDescending);

        // 4. Paging
        if (spec.IsPagingEnabled)
            query = query.Skip(spec.Skip).Take(spec.Take);

        return query;
    }
}

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Infrastructure/Persistence/Repositories/Repository.cs
// ------------------------------------------------------------------
public abstract class RepositoryBase<T>(
    ApplicationDbContext db) : IReadRepositoryBase<T>, IRepositoryBase<T>
    where T : class
{
    public async Task<T?> GetBySpecAsync(
        ISpecification<T> spec, CancellationToken ct = default)
    {
        var query = ApplySpecification(spec);
        return await query.FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<T>> ListAsync(
        ISpecification<T> spec, CancellationToken ct = default)
    {
        var query = ApplySpecification(spec);
        return await query.ToListAsync(ct);
    }

    public async Task<int> CountAsync(
        ISpecification<T> spec, CancellationToken ct = default)
    {
        var query = db.Set<T>().AsQueryable();
        if (spec.Criteria is not null)
            query = query.Where(spec.Criteria);
        return await query.CountAsync(ct);
    }

    private IQueryable<T> ApplySpecification(ISpecification<T> spec)
    {
        IQueryable<T> query = db.Set<T>().AsNoTracking();
        if (spec.Tag is not null)
            query = query.TagWith(spec.Tag);  // SQL 注释，便于分析
        return EfSpecificationEvaluator<T>.GetQuery(query, spec);
    }

    public async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        await db.Set<T>().AddAsync(entity, ct);
        return entity;
    }

    public void Update(T entity) => db.Set<T>().Update(entity);
    public void Delete(T entity) => db.Set<T>().Remove(entity);
}

// ------------------------------------------------------------------
// 文件 5：使用示例
// ------------------------------------------------------------------
public sealed class OrderByFilterSpec : Specification<Order>
{
    public OrderByFilterSpec(OrderFilter f, int page, int size)
    {
        if (f.From.HasValue)
            Criteria = Criteria is null
                ? o => o.CreatedOn >= f.From
                : Criteria.And(o => o.CreatedOn >= f.From);

        if (f.Status.HasValue)
            Criteria = Criteria is null
                ? o => o.Status == f.Status
                : Criteria.And(o => o.Status == f.Status);

        AddInclude(o => o.Items);
        AddInclude("Customer.Addresses");
        ApplyOrderByDescending(o => o.CreatedOn);
        ApplyPaging((page - 1) * size, size);
        Tag = nameof(OrderByFilterSpec);
    }
}
```

### 18.4 反模式（When NOT to use）

- ❌ **Specification 里写 IO**——Evaluator 应保持纯函数。
- ❌ **业务规则混入 Specification**——业务判定用领域方法，Specification 只管查询形状。
- ❌ **过度抽象**——直接写 `Where(x => x.IsActive)` 也很清晰，不要为了"模式"而模式。
- ❌ **手动拼接 Include 字符串**——`Include("Customer.Addresses")` 易拼错；优先 Lambda。

### 18.5 相关模式

- **规约模式**：Evaluator 的输入。
- **仓储**：Evaluator 通常是仓储内部细节。
- **CQRS**：Evaluator 让读端可以独立优化查询。

### 18.6 DDDJNet 中的位置

- Specification 抽象：[`src/DDDJNet.Shared/Specifications/Specification.cs`](../src/DDDJNet.Shared/Specifications/Specification.cs)
- Evaluator：[`src/DDDJNet.Infrastructure/Persistence/EfSpecificationEvaluator.cs`](../src/DDDJNet.Infrastructure/Persistence/EfSpecificationEvaluator.cs)
- 仓储基类：[`src/DDDJNet.Infrastructure/Persistence/Repositories/Repository.cs`](../src/DDDJNet.Infrastructure/Persistence/Repositories/Repository.cs)
- 应用：[`src/DDDJNet.Application/Ordering/Orders/Queries/OrderQueries.cs`](../src/DDDJNet.Application/Ordering/Orders/Queries/OrderQueries.cs)

### 18.7 Mermaid 图

```mermaid
flowchart LR
    App[Application Service] --> Spec[ISpecification~T~]
    Spec --> Repo[Repository.ListAsync]
    Repo --> Eval[EfSpecificationEvaluator]
    Eval --> Q1[Where]
    Eval --> Q2[Include]
    Eval --> Q3[OrderBy]
    Eval --> Q4[Skip/Take]
    Eval --> Q5[TagWith]
    Q1 --> EF[(EF Core)]
    Q2 --> EF
    Q3 --> EF
    Q4 --> EF
    Q5 --> EF
    EF --> DB[(PostgreSQL)]
    DB --> Rows[Rows]
    Rows --> Dto[DTO Mapping]
    Dto --> App
```

---

## 19. 工作单元（Unit of Work）

### 19.1 意图（Intent）

**工作单元（Unit of Work, UoW）** 是 DDD 中"**一次业务操作 = 一组变更 + 一次保存**"的抽象。它解决的问题：

- **原子性**：多个聚合根的变更必须"要么都成功，要么都回滚"。
- **变更追踪**：EF Core 的 `Change Tracker` 自动收集所有 `Add/Update/Remove`，UoW 统一 `SaveChanges`。
- **领域事件分发**：UoW 提交时统一把领域事件写入 Outbox。
- **事务边界**：显式控制"提交/回滚"。

UoW 不是 Repository 的替代品，而是**协调者**：每个 Repository 跟踪自己加载/添加的实体，UoW 负责最终保存。

### 19.2 适用场景（When to use）

- **任何写操作**：订单创建、状态变更、转账——都是 UoW。
- **多聚合协调**：转账涉及两个 Account 聚合，UoW 保证原子性。
- **集成测试**：可以用 InMemory UoW 替换，零数据库依赖。

不适用：纯读操作（Query 端不需要事务）；单条记录的简单更新（可直接 `_db.SaveChanges()`）。

### 19.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Domain/SeedWork/IRepository.cs（包含 IUnitOfWork）
namespace DDDJNet.Domain.SeedWork;

public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>获取当前上下文的仓储</summary>
    IRepository<T> Repository<T>() where T : class, IAggregateRoot;

    /// <summary>保存所有变更（不开启事务）</summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    /// <summary>显式开启事务</summary>
    Task<IDbTransaction> BeginTransactionAsync(CancellationToken ct = default);
}

public interface IDbTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Infrastructure/Persistence/UnitOfWork.cs
// ------------------------------------------------------------------
public sealed class UnitOfWork(
    ApplicationDbContext db,
    IEnumerable<IDomainEventDispatcher> dispatchers,
    ICurrentUserService currentUser) : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = new();
    private IDbContextTransaction? _currentTx;

    public IRepository<T> Repository<T>() where T : class, IAggregateRoot
    {
        if (_repositories.TryGetValue(typeof(T), out var repo))
            return (IRepository<T>)repo;
        var newRepo = new Repository<T>(db, this);
        _repositories[typeof(T)] = newRepo;
        return newRepo;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        // 1. 自动审计
        foreach (var entry in db.ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedOn = DateTime.UtcNow;
                    entry.Entity.CreatedBy = currentUser.UserId;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedOn = DateTime.UtcNow;
                    entry.Entity.UpdatedBy = currentUser.UserId;
                    break;
            }
        }

        // 2. 拦截器会自动把 DomainEvent 写入 Outbox

        // 3. 保存
        var rows = await db.SaveChangesAsync(ct);

        // 4. 分发领域事件
        await DispatchDomainEventsAsync(ct);

        return rows;
    }

    public async Task<IDbTransaction> BeginTransactionAsync(
        CancellationToken ct = default)
    {
        _currentTx = await db.Database.BeginTransactionAsync(ct);
        return new EfDbTransaction(_currentTx);
    }

    private async Task DispatchDomainEventsAsync(CancellationToken ct)
    {
        var aggregates = db.ChangeTracker
            .Entries<IAggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var events = aggregates
            .SelectMany(a => a.DomainEvents)
            .ToList();

        aggregates.ForEach(a => a.ClearDomainEvents());

        foreach (var dispatcher in dispatchers)
            await dispatcher.DispatchAsync(events, ct);
    }
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Infrastructure/Persistence/EfDbTransaction.cs
// ------------------------------------------------------------------
public sealed class EfDbTransaction(
    IDbContextTransaction tx) : IDbTransaction
{
    public async Task CommitAsync(CancellationToken ct = default) =>
        await tx.CommitAsync(ct);

    public async Task RollbackAsync(CancellationToken ct = default) =>
        await tx.RollbackAsync(ct);

    public async ValueTask DisposeAsync() => await tx.DisposeAsync();
}

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Infrastructure/Persistence/Repositories/Repository.cs
// ------------------------------------------------------------------
public sealed class Repository<T>(
    ApplicationDbContext db, IUnitOfWork uow) : IRepository<T>
    where T : class, IAggregateRoot
{
    private readonly DbSet<T> _set = db.Set<T>();

    public async Task<T?> GetByIdAsync(object id, CancellationToken ct = default) =>
        await _set.FindAsync(new[] { id }, ct);

    public async Task<IReadOnlyList<T>> ListAsync(
        ISpecification<T> spec, CancellationToken ct = default) =>
        await ApplySpec(spec).ToListAsync(ct);

    public async Task AddAsync(T entity, CancellationToken ct = default) =>
        await _set.AddAsync(entity, ct);

    public void Update(T entity) => _set.Update(entity);
    public void Delete(T entity) => _set.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        await uow.SaveChangesAsync(ct);

    private IQueryable<T> ApplySpec(ISpecification<T> spec) =>
        EfSpecificationEvaluator<T>.GetQuery(_set.AsNoTracking(), spec);
}

// ------------------------------------------------------------------
// 文件 5：应用层使用
// ------------------------------------------------------------------
public sealed class TransferHandler(
    IUnitOfWork uow,
    IRepository<Account> accounts) :
    IRequestHandler<TransferCommand, Result>
{
    public async Task<Result> Handle(TransferCommand cmd, CancellationToken ct)
    {
        await using var tx = await uow.BeginTransactionAsync(ct);
        try
        {
            var from = await accounts.GetByIdAsync(cmd.From, ct);
            var to = await accounts.GetByIdAsync(cmd.To, ct);
            if (from is null || to is null)
                return Error.NotFound("account", "账户不存在");

            var r1 = from.Withdraw(cmd.Amount);
            if (r1.IsFailure) return r1;

            var r2 = to.Deposit(cmd.Amount);
            if (r2.IsFailure) return r2;

            await uow.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return Result.Success();
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }
}
```

### 19.4 反模式（When NOT to use）

- ❌ **UoW 嵌套事务**——会破坏隔离级别；可重入 UoW 实现复杂。
- ❌ **UoW 在 Repository 内部**——Repository 已经是 UoW 的子集；嵌套导致 SaveChanges 二次提交。
- ❌ **把 SaveChanges 放在 Repository**——Repository 应只跟踪，不负责提交。
- ❌ **长事务**——事务内做了 Web API / 外部 IO 会锁库。
- ❌ **UoW 跨服务边界**——分布式事务请用 Saga。

### 19.5 相关模式

- **仓储**：UoW 协调多个仓储。
- **聚合根**：UoW 持久化单元 = 一个聚合（理想情况）。
- **Outbox**：UoW 提交时把领域事件写入 Outbox。
- **AOP / Pipeline Behavior**：可以自动开启事务。

### 19.6 DDDJNet 中的位置

- 接口定义：[`src/DDDJNet.Domain/SeedWork/IRepository.cs`](../src/DDDJNet.Domain/SeedWork/IRepository.cs)
- 实现：[`src/DDDJNet.Infrastructure/Persistence/UnitOfWork.cs`](../src/DDDJNet.Infrastructure/Persistence/UnitOfWork.cs)
- 自动事务：[`src/DDDJNet.Application/Common/Behaviors/UnitOfWorkBehavior.cs`](../src/DDDJNet.Application/Common/Behaviors/UnitOfWorkBehavior.cs)
- 配置：[`src/DDDJNet.Infrastructure/DependencyInjection.cs`](../src/DDDJNet.Infrastructure/DependencyInjection.cs)

### 19.7 Mermaid 图

```mermaid
sequenceDiagram
    participant H as CommandHandler
    participant UoW as IUnitOfWork
    participant R1 as IRepository<Order>
    participant R2 as IRepository<Customer>
    participant DB as PostgreSQL

    H->>UoW: BeginTransactionAsync
    H->>R1: GetByIdAsync(OrderId)
    R1->>DB: SELECT
    DB-->>R1: Order
    R1-->>H: Order
    H->>R1: AddAsync(NewLine)
    H->>R2: GetByIdAsync(CustomerId)
    R2->>DB: SELECT
    H->>UoW: SaveChangesAsync
    UoW->>UoW: 审计字段填充
    UoW->>DB: SaveChanges (事务内)
    UoW->>UoW: DispatchDomainEvents -> Outbox
    UoW->>DB: INSERT outbox
    H->>UoW: CommitAsync
    UoW->>DB: COMMIT
    Note over H,DB: 业务 + Outbox 原子提交
```

---

## 20. AOP / 装饰器 / Pipeline Behavior

### 20.1 意图（Intent）

**AOP（面向切面编程）** 把"横切关注点"（Cross-Cutting Concerns）从业务代码中剥离，以**装饰器 / 中间件**的方式叠加。在 .NET 中有三种主流实现：

1. **Castle DynamicProxy / Scrutor**：运行时生成代理类，最灵活。
2. **MediatR Pipeline Behavior**：基于"责任链"模式的中间件机制，DDDJNet 主推。
3. **System.Reactive / Channel**：流式管道。

在 DDDJNet 中，**MediatR Pipeline Behavior** 是核心——所有 Command/Query 在到达 Handler 之前，会按顺序经过：

- `UnhandledExceptionBehavior`：兜底异常。
- `ValidationBehavior`：FluentValidation 自动校验。
- `LoggingBehavior`：结构化日志。
- `PerformanceBehavior`：慢请求监控。
- `UnitOfWorkBehavior`：自动事务。

### 20.2 适用场景（When to use）

- **横切关注点**：日志、验证、异常、性能、事务、缓存、幂等、限流。
- **与业务解耦**：业务 Handler 只关注业务逻辑；横切在 Behavior 里。
- **可配置 / 可插拔**：通过 DI 注册顺序决定行为组合。

不适用：横切逻辑有强业务语义（如"根据业务类型选不同验证规则"）；性能敏感且代理开销不可接受。

### 20.3 完整 C# 14 代码

```csharp
// 文件 1：DDDJNet.Application/Common/Behaviors/ValidationBehavior.cs
namespace DDDJNet.Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators) :
    IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        if (!validators.Any()) return await next(ct);

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, ct)));
        var failures = results
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count != 0)
            throw new ValidationException(failures);

        return await next(ct);
    }
}

// ------------------------------------------------------------------
// 文件 2：DDDJNet.Application/Common/Behaviors/LoggingBehavior.cs
// ------------------------------------------------------------------
public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<TRequest> logger) :
    IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var reqName = typeof(TRequest).Name;
        logger.LogInformation("处理请求 {Request} {@RequestBody}",
            reqName, request);

        var sw = Stopwatch.StartNew();
        try
        {
            var response = await next(ct);
            sw.Stop();
            logger.LogInformation(
                "完成请求 {Request} 耗时 {Elapsed}ms {@Response}",
                reqName, sw.ElapsedMilliseconds, response);
            return response;
        }
        catch (Exception ex)
        {
            sw.Stop();
            logger.LogError(ex,
                "请求 {Request} 失败 耗时 {Elapsed}ms",
                reqName, sw.ElapsedMilliseconds);
            throw;
        }
    }
}

// ------------------------------------------------------------------
// 文件 3：DDDJNet.Application/Common/Behaviors/UnhandledExceptionBehavior.cs
// ------------------------------------------------------------------
public sealed class UnhandledExceptionBehavior<TRequest, TResponse>(
    ILogger<TRequest> logger) :
    IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        try
        {
            return await next(ct);
        }
        catch (ValidationException) { throw; }      // 验证异常继续抛
        catch (NotFoundException)   { throw; }      // 业务异常继续抛
        catch (Exception ex)
        {
            var reqName = typeof(TRequest).Name;
            logger.LogError(ex, "请求 {Request} 未处理异常", reqName);
            throw new ApplicationException(
                "系统繁忙，请稍后再试", ex);
        }
    }
}

// ------------------------------------------------------------------
// 文件 4：DDDJNet.Application/Common/Behaviors/PerformanceBehavior.cs
// ------------------------------------------------------------------
public sealed class PerformanceBehavior<TRequest, TResponse>(
    ILogger<TRequest> logger, IMetrics metrics) :
    IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        var response = await next(ct);
        sw.Stop();

        if (sw.ElapsedMilliseconds > 500)  // 慢请求阈值
        {
            logger.LogWarning(
                "慢请求 {Request} 耗时 {Elapsed}ms",
                typeof(TRequest).Name, sw.ElapsedMilliseconds);
            metrics.RecordSlowRequest(typeof(TRequest).Name, sw.Elapsed);
        }
        return response;
    }
}

// ------------------------------------------------------------------
// 文件 5：DDDJNet.Application/Common/Behaviors/IdempotencyBehavior.cs
// ------------------------------------------------------------------
public interface IIdempotentRequest
{
    string IdempotencyKey { get; }
}

public sealed class IdempotencyBehavior<TRequest, TResponse>(
    IIdempotencyStore store) :
    IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        if (request is not IIdempotentRequest idempotent)
            return await next(ct);

        var key = idempotent.IdempotencyKey;
        var existing = await store.GetAsync<TResponse>(key, ct);
        if (existing is not null) return existing;

        var response = await next(ct);
        await store.SaveAsync(key, response, TimeSpan.FromHours(24), ct);
        return response;
    }
}

// ------------------------------------------------------------------
// 文件 6：DDDJNet.Application/DependencyInjection.cs（注册）
// ------------------------------------------------------------------
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection s)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        s.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        s.AddScoped(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehavior<,>));
        s.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        s.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        s.AddScoped(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
        s.AddScoped(typeof(IPipelineBehavior<,>), typeof(UnitOfWorkBehavior<,>));
        s.AddScoped(typeof(IPipelineBehavior<,>), typeof(IdempotencyBehavior<,>));

        s.AddValidatorsFromAssembly(assembly);
        return s;
    }
}

// ------------------------------------------------------------------
// 文件 7：领域层用装饰器（不依赖 MediatR）
// ------------------------------------------------------------------
public sealed class OrderRepositoryLoggerDecorator(
    IOrderRepository inner, ILogger<OrderRepositoryLoggerDecorator> logger) :
    IOrderRepository
{
    public async Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct)
    {
        logger.LogDebug("GetByIdAsync {Id}", id);
        var order = await inner.GetByIdAsync(id, ct);
        logger.LogDebug("GetByIdAsync {Id} -> {Found}", id, order is not null);
        return order;
    }

    public Task AddAsync(Order order, CancellationToken ct) =>
        inner.AddAsync(order, ct);
}

public static class RepositoryDecorationExtensions
{
    public static IServiceCollection DecorateOrderRepository(
        this IServiceCollection services) =>
        services.Decorate<IOrderRepository, OrderRepositoryLoggerDecorator>();
}
```

### 20.4 反模式（When NOT to use）

- ❌ **业务逻辑塞进 Behavior**——Behavior 应只做横切，业务归 Handler。
- ❌ **Behavior 顺序混乱**——`Logging` 应该在最外层；`UnhandledException` 应该最先 catch 一切。
- ❌ **过度切片**：每个 if 都搞个 Behavior，结果 Behavior 比 Handler 还长。
- ❌ **反射 / 动态代理过度使用**——会拖慢启动；优先用编译期技术（Source Generator）。
- ❌ **Behavior 里捕获异常并吞掉**——只该"翻译"为领域错误，**不能吞**。

### 20.5 相关模式

- **CQRS**：Behavior 是 CQRS 命令/查询的"统一拦截器"。
- **Unit of Work**：Behavior 自动开启事务。
- **Result 模式**：Behavior 可把异常翻译成 `Result.Failure`。
- **领域事件**：Behavior 可在事务后分发事件。
- **Scrutor / Decorator**：仓储层的装饰器机制。

### 20.6 DDDJNet 中的位置

- Behaviors：[`src/DDDJNet.Application/Common/Behaviors/`](../src/DDDJNet.Application/Common/Behaviors/)
- 注册：[`src/DDDJNet.Application/DependencyInjection.cs`](../src/DDDJNet.Application/DependencyInjection.cs)
- 全局异常：[`src/DDDJNet.Api/Common/ExceptionHandlingMiddleware.cs`](../src/DDDJNet.Api/Common/ExceptionHandlingMiddleware.cs)
- OpenTelemetry：[`src/DDDJNet.Infrastructure/Observability/DDDJNetTelemetry.cs`](../src/DDDJNet.Infrastructure/Observability/DDDJNetTelemetry.cs)

### 20.7 Mermaid 图

```mermaid
flowchart LR
    Sender[ISender.Send] --> B1[UnhandledExceptionBehavior]
    B1 --> B2[ValidationBehavior]
    B2 --> B3[LoggingBehavior]
    B3 --> B4[PerformanceBehavior]
    B4 --> B5[IdempotencyBehavior]
    B5 --> B6[UnitOfWorkBehavior]
    B6 --> H[CommandHandler]
    H --> Domain[Domain Layer]
    H --> DB[(Database)]
    H --> Out[Outbox]
    B1 -.catch.-> M[ExceptionMiddleware]
    M --> API[Error Response]
    B2 -.fail.-> M
    B3 -.log.-> Log[(Serilog)]
    B4 -.slow.-> Metrics[OTel Metrics]
    B6 -.commit.-> DB
    B6 -.commit.-> Out
```

---

## 附录 A：模式关系全景图

```mermaid
graph TB
    subgraph "基础层 Domain"
        E[Entity]
        VO[Value Object]
        AR[Aggregate Root]
        SE[Smart Enum]
        ST[Strongly-Typed Id]
    end

    subgraph "通信层 Communication"
        DE[Domain Event]
        IE[Integration Event]
        Out[Outbox]
        Saga[Saga]
    end

    subgraph "应用层 Application"
        CQRS[CQRS]
        AS[Application Service]
        DS[Domain Service]
        FM[Factory Method]
        SP[Strategy]
    end

    subgraph "查询层 Query"
        Spec[Specification]
        SEv[Specification Evaluator]
        Repo[Repository]
        UoW[Unit of Work]
    end

    subgraph "横切层 Cross-Cutting"
        RES[Result Pattern]
        AOP[Pipeline Behavior]
    end

    E --> AR
    VO --> AR
    ST --> E
    SE --> E
    AR --> DE
    DE --> Out
    Out --> IE
    Out --> Saga
    CQRS --> AS
    AS --> DS
    AS --> FM
    AS --> Repo
    DS --> SP
    Repo --> Spec
    Spec --> SEv
    Repo --> UoW
    AS --> RES
    AOP --> AS
    AOP --> UoW
```

---

## 附录 B：DDDJNet 推荐 NuGet 包清单

| 类别 | 包名 | 用途 | 版本 |
|------|------|------|------|
| 中介者 | `MediatR` | CQRS + Pipeline Behavior | 12.x |
| 验证 | `FluentValidation` | DTO/Command 校验 | 11.x |
| 强类型 Id | `Vogen` | 值对象 + EF Core 转换 | 8.x |
| 规约 | `Ardalis.Specification` | Specification 模式 | 9.x |
| 装饰器 | `Scrutor` | 运行时装饰器 | 4.x |
| ORM | `Microsoft.EntityFrameworkCore` | 数据访问 | 9/10 |
| 弹性 | `Polly.Core` | 重试 / 熔断 | 8.x |
| 可观测 | `OpenTelemetry.Extensions.Hosting` | 追踪 / 指标 | 1.x |
| 日志 | `Serilog.AspNetCore` | 结构化日志 | 8.x |
| 映射 | `Mapster` | DTO ↔ Entity 映射 | 7.x |
| 集成测试 | `Testcontainers` | Docker 容器 | 4.x |

---

## 附录 C：20 模式速查表（带反模式速记）

| # | 模式 | 一句话意图 | 关键反模式 |
|---|------|-----------|------------|
| 1 | 实体 | 标识相等即相等 | 公开 setter |
| 2 | 值对象 | 字段相等即相等，不可变 | 可变字段 |
| 3 | 聚合根 | 一致性边界，外部只通过根修改 | 跨聚合直接引用 |
| 4 | 领域事件 | 业务已发生事实 | 同步处理事件 |
| 5 | 集成事件 | 跨服务通信 | 在领域里序列化 EF 实体 |
| 6 | 仓储 | 集合式访问聚合根 | 仓储返回 IQueryable |
| 7 | 规约 | 业务查询的可复用表达 | Specification 里写 IO |
| 8 | 智能枚举 | 业务枚举 + 行为 | 业务逻辑散落 if/switch |
| 9 | 强类型 Id | 防 Id 混用 | `Guid` 当所有 Id |
| 10 | Result | 把错误当数据 | 用异常做控制流 |
| 11 | CQRS | 读写分离 | 读端走聚合根 |
| 12 | Outbox | 业务+消息同事务 | 直接 `Bus.Publish` |
| 13 | Saga | 跨服务最终一致 | Saga 里嵌 Saga |
| 14 | 领域服务 | 跨聚合纯逻辑 | 领域服务发邮件 |
| 15 | 应用服务 | 用例编排 | 应用服务写业务规则 |
| 16 | 工厂 | 复杂对象创建 | 公开构造函数 + 工厂并存 |
| 17 | 策略 | 可互换算法 | 策略里塞状态 |
| 18 | 规约求值器 | 翻译 Spec 为查询 | Evaluator 里写 IO |
| 19 | 工作单元 | 一次操作一次提交 | SaveChanges 放在仓储 |
| 20 | AOP/装饰器 | 横切关注点 | 业务逻辑塞进 Behavior |

---

## 附录 D：模式应用决策树

> 遇到一个业务场景时，按下面的"问题 → 模式"对照表快速定位。

### D.1 创建对象时用什么模式？

| 问题 | 推荐模式 | 原因 |
|------|----------|------|
| 简单 POD / DTO | 直接 `new` / `record` | 工厂是过度设计 |
| 需要校验不变量 | **工厂方法**（`Result<T>`） | 把校验收口到创建点 |
| 需要加载其他聚合 / 外部依赖 | **工厂方法（async）** + 领域服务 | 创建过程可能失败 |
| 多种构造方式 | 多个工厂方法（`Order.Place` / `Order.Rehydrate`） | 业务语义清晰 |
| 复制现有对象改一两个字段 | 值对象 `with` 表达式 | record 自带 |

### D.2 业务逻辑应该放哪里？

| 场景 | 落点 | 反例 |
|------|------|------|
| 单聚合内不变量 | 实体方法 | 外部 Service 改字段 |
| 跨聚合的纯逻辑 | **领域服务** | 塞到 Application Service |
| 业务编排 / 用例 | **应用服务** | 写到 Controller / API 层 |
| 复杂算法族 | **策略模式** | 大段 if/else |
| 计算/转换 | 值对象静态方法 / 扩展方法 | 写"工具类" |
| 异步副作用（发邮件） | 领域事件 + 处理器 | 在聚合根里 await |

### D.3 持久化与查询怎么选？

| 需求 | 模式 | 备注 |
|------|------|------|
| 加载/修改聚合 | **仓储 + UnitOfWork** | 走 Change Tracker |
| 复杂查询条件 | **Specification** | 可组合 / 可复用 |
| 读 DTO 投影 | CQRS 读端 + DbContext | 跳过聚合根 |
| 性能监控 | Specification `TagWith` | SQL 标签 |
| 跨聚合查询 | 应用服务编排多仓储 | 不直接 JOIN |
| 大量数据分页 | Specification + Paging | Skip/Take 标准化 |

### D.4 跨服务/异步怎么通信？

| 场景 | 模式 | 关键点 |
|------|------|--------|
| 微服务间可靠消息 | **Outbox + 集成事件** | 业务 + 消息同事务 |
| 业务事实通知 | **领域事件** | 进程内 + 异步处理器 |
| 跨服务长流程 | **Saga + 状态机** | 补偿语义 |
| 实时 UI 推送 | SignalR / WebSocket | 不在 DDD 范畴 |
| 跨服务强一致 | 分布式事务（2PC） | 仅限金融核心 |

### D.5 错误处理怎么统一？

| 错误类型 | 处理方式 | 例子 |
|----------|----------|------|
| 业务规则违反 | **Result.Failure** | 余额不足、邮箱重复 |
| 找不到资源 | `Error.NotFound` | 订单不存在 |
| 并发冲突 | `Error.Conflict` + 乐观锁 | 库存被抢光 |
| 验证失败 | `Error.Validation` | DTO 字段缺失 |
| 外部 IO 失败 | `Error.External` | 支付网关超时 |
| 系统错误 | 异常 + 全局中间件 | DB 连接失败 |
| 未授权 | `Error.Forbidden` / `Unauthorized` | 角色不足 |

### D.6 横切关注点怎么叠加？

| 关注点 | Behavior | 顺序（外→内） |
|--------|----------|--------------|
| 全局异常 | `UnhandledExceptionBehavior` | 1（最外） |
| 验证 | `ValidationBehavior` | 2 |
| 幂等 | `IdempotencyBehavior` | 3 |
| 日志 | `LoggingBehavior` | 4 |
| 性能 | `PerformanceBehavior` | 5 |
| 事务 | `UnitOfWorkBehavior` | 6（最内） |

### D.7 何时该用 vs 不该用？

| 模式 | 该用 | 不该用 |
|------|------|--------|
| CQRS | 读写模型差异 > 30% | 单表单条 CRUD |
| Outbox | 跨服务 + 至少一次 | 不允许任何延迟 |
| Saga | 跨 3+ 服务长事务 | 单一服务内 |
| 强类型 Id | 任何聚合根 Id | 临时 local 变量 |
| Result | 业务层所有可能失败操作 | IO 基础设施层 |
| 策略 | 3+ 互换算法 | 只有一个实现 |
| Specification | 复杂条件查询 | 简单 Where |

---

## 附录 E：模式分层落位图

> 不同的战术模式应该落在"洋葱架构"的哪一层？这里是 DDDJNet 的标准答案。

```mermaid
flowchart TB
    subgraph "API / Endpoints"
        E1[Minimal API Endpoints]
    end

    subgraph "Application / 用例编排"
        A1[MediatR Handlers]
        A2[Pipeline Behaviors]
        A3[Application Services]
    end

    subgraph "Domain / 业务核心"
        D1[Aggregates]
        D2[Entities]
        D3[Value Objects]
        D4[Domain Events]
        D5[Domain Services]
        D6[Factories]
        D7[Specifications]
        D8[Repository Interfaces]
        D9[Strongly-Typed Ids]
        D10[Smart Enums]
    end

    subgraph "Infrastructure / 技术细节"
        I1[Repository Impls]
        I2[Specification Evaluator]
        I3[UnitOfWork Impl]
        I4[Outbox Processor]
        I5[DbContext / EF Core]
        I6[Strategy Implementations]
        I7[EmailSender / Payment Gateway]
    end

    subgraph "Shared / 跨层通用"
        S1[Result / Error]
        S2[Result Pipeline]
        S3[IDateTimeProvider]
        S4[ICurrentUserService]
    end

    E1 --> A1
    A1 --> A3
    A2 -.-> A1
    A3 --> D1
    A3 --> D5
    A3 --> D8
    A3 --> S1
    D1 --> D2
    D1 --> D3
    D1 --> D4
    D1 --> D6
    D5 --> D2
    D5 --> S1
    D7 -.-> I1
    D8 -.-> I1
    I1 --> I3
    I1 --> I2
    I1 --> I5
    I2 --> I5
    I3 --> I4
    I4 --> I5
    I5 -.-> I7
    A3 --> S3
    A3 --> S4
```

**核心原则**：
- **Domain 不依赖任何外层**——纯 C# 代码，无 EF Core、无 MediatR 引用。
- **Application 只依赖 Domain + Shared**——编排业务，不实现技术细节。
- **Infrastructure 实现 Domain 接口**——EF Core、Outbox、EmailSender 都在这。
- **Shared 是真正的横切**——Result、Error、Provider 抽象。

---

## 附录 F：模式组合实战范例

### F.1 "下单"用例的完整模式组合

以下单用例综合了 **15+ 个模式**，展示它们如何协同工作。

```csharp
// 1️⃣ API 层 - 接收 HTTP 请求
app.MapPost("/orders", async (
    CreateOrderRequest req, ISender sender, CancellationToken ct) =>
{
    var cmd = new CreateOrderCommand(
        req.CustomerId, req.ShippingAddress, req.Items);
    var result = await sender.Send(cmd, ct);
    return result.IsSuccess
        ? Results.Created($"/orders/{result.Value.Id}", result.Value)
        : result.Error.ToHttpResult();
});

// 2️⃣ Application 层 - Command（DTO + MediatR）
public sealed record CreateOrderCommand(
    Guid CustomerId, Address Shipping, IReadOnlyList<OrderItemDraft> Items)
    : IRequest<Result<OrderDto>>, IIdempotentRequest  // 1️⃣ 强类型 IdempotentKey
{
    public string IdempotencyKey => $"{CustomerId}:{Items.Hash()}";
}

// 3️⃣ Validation - FluentValidation
public sealed class CreateOrderCommandValidator
    : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(c => c.Items).NotEmpty();
        RuleForEach(c => c.Items).ChildRules(i =>
        {
            i.RuleFor(x => x.Quantity).GreaterThan(0);
        });
    }
}

// 4️⃣ Handler - 应用服务 + 编排
public sealed class CreateOrderCommandHandler(
    ICustomerRepository customers,
    IOrderRepository orders,
    IDomainPricingService pricing,         // 策略注入的领域服务
    IUnitOfWork uow,
    IDateTimeProvider clock,
    ILogger<CreateOrderCommandHandler> logger) :
    IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(
        CreateOrderCommand cmd, CancellationToken ct)
    {
        // 5️⃣ 强类型 Id 加载聚合
        var customer = await customers.GetByIdAsync(
            CustomerId.From(cmd.CustomerId), ct);
        if (customer is null)
            return Error.NotFound("customer.notfound", "客户不存在");

        // 6️⃣ 工厂创建值对象
        var itemsResult = OrderItem.CreateMany(cmd.Items);
        if (itemsResult.IsFailure) return itemsResult.Error;

        // 7️⃣ 领域服务（策略）计算价格
        var priceResult = pricing.CalculateOrderTotal(
            itemsResult.Value, customer);
        if (priceResult.IsFailure) return priceResult.Error;

        // 8️⃣ 工厂创建聚合根（不变量收口）
        var orderResult = Order.Place(
            OrderId.New(), customer.Id, cmd.Shipping,
            itemsResult.Value, priceResult.Value, clock);
        if (orderResult.IsFailure) return orderResult.Error;

        // 9️⃣ 仓储添加
        await orders.AddAsync(orderResult.Value, ct);

        // 🔟 UnitOfWork 提交（Outbox 拦截器写入领域事件）
        await uow.SaveChangesAsync(ct);

        // 1️⃣1️⃣ 领域事件 → 集成事件 → 其他服务（OutboxProcessor 后台处理）
        logger.LogInformation("订单 {Id} 已创建", orderResult.Value.Id);
        return OrderDto.From(orderResult.Value);
    }
}

// 1️⃣2️⃣ 聚合根 - 业务规则核心
public sealed class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items;
    public Money Total { get; private set; }

    private Order() { }  // EF

    public static Result<Order> Place(  // 1️⃣3️⃣ 工厂方法
        OrderId id, CustomerId customerId, Address shipping,
        IReadOnlyList<OrderItem> items, Money total, IDateTimeProvider clock)
    {
        if (items.Count == 0)
            return Error.Validation("order.items.empty", "订单必须包含商品");

        var order = new Order
        {
            Id = id,
            CustomerId = customerId,
            ShippingAddress = shipping,
            Status = OrderStatus.Created,
            Total = total,
            CreatedOn = clock.UtcNow
        };
        order._items.AddRange(items);

        // 1️⃣4️⃣ 领域事件
        order.RaiseDomainEvent(new OrderPlacedDomainEvent(
            order.Id, order.CustomerId, order.Total, clock.UtcNow));
        return Result.Success(order);
    }
}

// 1️⃣5️⃣ Pipeline Behaviors（横切）
// - UnhandledExceptionBehavior（兜底异常）
// - ValidationBehavior（FluentValidation）
// - IdempotencyBehavior（幂等）
// - LoggingBehavior（结构化日志）
// - PerformanceBehavior（慢请求告警）
// - UnitOfWorkBehavior（自动事务）
```

**这张图里出现了 15+ 个模式**：
- 实体（Order、Customer）
- 值对象（OrderItem、Money、Address）
- 强类型 Id（OrderId、CustomerId）
- 聚合根（Order）
- 工厂方法（Order.Place、OrderItem.CreateMany）
- 领域事件（OrderPlacedDomainEvent）
- 领域服务（IDomainPricingService）
- 仓储（IOrderRepository、ICustomerRepository）
- 规格（隐式：OrderByIdSpec）
- 策略（IDomainPricingService 的多实现）
- Result 模式
- 错误类型（Error.NotFound/Validation）
- CQRS（MediatR IRequest）
- Unit of Work（自动事务）
- AOP / Pipeline Behavior（5+ 个）

这就是 DDDJNet 的"模式交响乐"——单一用例 30 行 Handler，背后 15+ 模式协同。

---

## 附录 G：常见反模式自检清单

> 在 Code Review 时对照检查，避免把战术模式"用歪"。

- [ ] 实体有没有暴露公开 setter？
- [ ] 值对象是不是真的不可变？
- [ ] 聚合根的构造函数是不是 `private`（仅 EF）？
- [ ] 领域方法返回的是 `Result` 还是 `void`/`throw`？
- [ ] 仓储是否返回了 `IQueryable`（泄漏 ORM 抽象）？
- [ ] 仓储是否直接调用了 `SaveChanges`（越权）？
- [ ] 领域服务里有没有发邮件 / 调外部 API？
- [ ] 应用服务里有没有写业务规则（应该下沉）？
- [ ] CQRS 读端有没有走聚合根（应该直查 DbContext）？
- [ ] 领域事件里有没有序列化 EF 实体（应该用 ID + DTO）？
- [ ] Outbox 处理器有没有重试上限和死信队列？
- [ ] Saga 步骤里有没有同步等待 HTTP / 消息（应该异步）？
- [ ] Specification 里有没有 `await` 或 `DateTime.Now`（应该是纯函数）？
- [ ] 策略里有没有保存字段（应该是无状态）？
- [ ] Pipeline Behavior 顺序是否正确（异常在外、事务在内）？
- [ ] Result 错误有没有被吞掉（`IsFailure` 后没 return）？
- [ ] DTO 是不是直接用了 EF Entity（应该 Map）？
- [ ] Id 是不是 `Guid` 而不是强类型 `OrderId`？
- [ ] 聚合根的领域事件有没有在 SaveChanges 后清空（防重复发）？
- [ ] 工厂命名是不是业务动词（`Place`/`Register`）而不是 `Create`/`Build`？

---

## 附录 H：模式演化路线图（从单体到云原生）

> 不同项目阶段该用哪些模式？DDDJNet 给出一条渐进式演化路径。

### H.1 单体阶段（MVP / 0 → 1）

**目标**：快速验证业务，跑通流程。

| 必备模式 | 可选模式 |
|----------|----------|
| 实体、值对象、聚合根 | 智能枚举 |
| 仓储 + UnitOfWork | Result 模式 |
| 工厂方法 | 强类型 Id（开始就用） |
| 应用服务 | FluentValidation |

**反模式**：不要在这一阶段就引入 CQRS、Saga、Outbox——增加 3 倍复杂度却没收益。

### H.2 模块化单体阶段（1 → 10）

**目标**：拆分领域模块，建立清晰边界。

| 新增模式 | 解决什么 |
|----------|----------|
| 领域服务 | 跨聚合业务 |
| 领域事件（进程内） | 模块解耦 |
| 规约模式 | 复杂查询 |
| Pipeline Behavior | 验证、日志、事务 |
| Smart Enum | 业务状态机 |

**反模式**：模块间用共享的 Entity 类库——会形成"分布式单体"。

### H.3 微服务阶段（10 → 100）

**目标**：按业务能力拆分独立部署单元。

| 新增模式 | 解决什么 |
|----------|----------|
| CQRS（读写分离） | 读端独立优化 |
| 集成事件 | 跨服务异步通信 |
| Outbox | 业务 + 消息原子性 |
| Saga | 跨服务长事务 |
| 策略模式 | 多支付/多渠道 |

**反模式**：先拆服务再想好数据一致性——后期补偿比前期设计贵 10 倍。

### H.4 云原生阶段（100 → ∞）

**目标**：弹性、可观测、容错、可演进。

| 新增模式 | 解决什么 |
|----------|----------|
| AOP / Pipeline Behavior | 链路追踪 / 限流 / 熔断 |
| Specification Evaluator | 多数据源（OLTP+OLAP） |
| 强类型 Id（统一） | 多语言互操作 |
| Result 模式 | 统一错误响应 |

**反模式**：把所有模式"未来都要用"现在就上——选模式要看 ROI。

### H.5 模式引入顺序原则

1. **先解决不变性**（实体、值对象）→ 再加可变性管理（聚合根）→ 最后加一致性（Saga）。
2. **先解决业务表达**（领域服务、领域事件）→ 再加技术解耦（CQRS、Outbox）。
3. **先单体落地** → 跑通 → 拆服务 → 不要一开始就走微服务。
4. **先解决开发体验**（DI、Behavior）→ 再加可观测性（OTel、Serilog）。
5. **业务决定技术**，不是反过来。

---

## 附录 I：DDDJNet 战术模式度量指标

> 上线后如何评估"模式用得对不对"？这里给出一组关键指标。

| 指标 | 健康值 | 异常信号 |
|------|--------|----------|
| 聚合根平均行数 | 100~300 行 | 超过 500 行说明边界不清 |
| 聚合根方法数 | 5~15 个 | 超过 20 个说明职责过载 |
| 仓储方法数 | 5~10 个 | 超过 15 个说明变成"万能数据访问" |
| 仓储返回 IQueryable | 0 | > 0 表示泄漏 ORM |
| 领域事件 Payload 大小 | < 4KB | > 16KB 表示含 EF 实体 |
| Saga 步骤数 | < 10 | > 10 应拆服务或换状态机库 |
| 公开 Setter 数量 | 0 | > 0 表示封装破坏 |
| throw 在业务代码 | 0 | > 0 表示没用 Result |
| IQueryable 暴露 | 0 | > 0 表示泄漏 EF Core |
| Pipeline Behavior 数量 | 5~10 个 | > 15 表示过度切片 |
| Result.Failure 占比 | 5~20% | < 1% 表示错误处理缺失 |
| Specification 复用次数 | > 3 | = 1 表示过度设计 |

**采集方式**：
- 用 **NDepend** / **Roslyn Analyzers** 自动扫描。
- 在 CI 加 Rule（DDDJNet 已内置 20+ 条规则）。
- 每月 Code Review 时复盘。

---

## 附录 J：常见问题 Q&A

### J.1 实体 vs 值对象怎么分？

> **答**：看生命周期——跨多个业务操作存在且需要标识的是实体；纯描述、不可变、可替换的是值对象。判断小技巧：如果删除原对象再创建一个字段完全一样的新对象，业务上没差别——就是值对象。

### J.2 聚合根的边界怎么划？

> **答**：用"**最终一致性**"——同一聚合内强一致（一个事务），不同聚合间最终一致（事件 + Saga）。判断：两个对象是否必须同时修改？如果是 → 同一聚合；如果不是 → 拆开。

### J.3 何时用 Specification vs 直接 Where？

> **答**：规则——如果一个查询在 2+ 处被复用，提为 Specification；如果只在一个 Handler 里，直接 `Where` 即可。Specification 是**复用单元**，不是查询模板。

### J.4 CQRS 必须配 Event Sourcing 吗？

> **答**：不必须。CQRS 只要求读写模型分离，可以共享同一张表（最简单），也可以不同表（投影）。Event Sourcing 是更激进的方案——所有变更都是事件。**90% 的项目用"读写同表 + 不同 DbContext"就够了**。

### J.5 Outbox 会不会丢消息？

> **答**：只要数据库事务提交，Outbox 消息就一定写入（因为它在同一事务里）。后台处理器失败最多导致"延迟"，不会丢。**真正的风险是消费者没幂等**——重试时可能执行多次。

### J.6 Saga 是不是必须的？

> **答**：看你有几个服务。**1~2 个服务**用本地事务即可；**3+ 个服务**才有 Saga 价值。Saga 的代价是"补偿代码量 = 正常代码量"，少服务时得不偿失。

### J.7 Result 模式是不是 over-engineering？

> **答**：看你团队规模。**1~3 人小项目**用 throw 无可厚非；**3+ 人团队**Result 让"业务错误"成为类型系统的一部分，沟通成本下降 50%。

### J.8 强类型 Id 真的有必要吗？

> **答**：必要。原因：`(order.CustomerId == product.CustomerId)` 编译能过但运行时是同一个 Guid——这就是 bug。`OrderId` vs `ProductId` 在编译期就拦住。**这是 DDD 性价比最高的模式之一**。

### J.9 Pipeline Behavior 和 Middleware 啥区别？

> **答**：Middleware 是 ASP.NET Core 概念（处理 HTTP 请求/响应）；Pipeline Behavior 是 MediatR 概念（处理 Command/Query）。**Middleware 处理外部 IO 横切；Behavior 处理应用层横切**。两者互补，不冲突。

### J.10 何时引入事件溯源（ES）？

> **答**：**几乎永远不要在 0 → 1 阶段引入**。ES 的复杂度（投影、Schema 演进、回放）远超想象。只在以下情况考虑：
> - 业务天然事件流（金融交易、IoT 数据）。
> - 需要时间旅行调试。
> - 团队有 ES 专家。
> 否则普通 CRUD + Outbox 已经足够。

---

## 附录 K：推荐阅读清单

| 类别 | 资源 |
|------|------|
| 经典 | Eric Evans《领域驱动设计》 |
| 实战 | Vaughn Vernon《实现领域驱动设计》 |
| 进阶 | Vaughn Vernon《领域驱动设计精粹》 |
| .NET | Alexey Zimarev《Hands-On Domain-Driven Design with .NET》 |
| 微服务 | Chris Richardson《微服务架构设计模式》 |
| 博客 | https://www.dddcommunity.org |
| 中文社区 | https://ddd-china.github.io |
| 视频 | Greg Young CQRS Class, Udi Dahan DDD Course |
| DDDJNet | `docs/ARCHITECTURE.md` · `docs/BEST-PRACTICES.md` · `docs/MICROSERVICES.md` |

---

<div align="center">

📚 **完结** · 你已掌握 DDDJNet 的 20 个核心战术模式 · 下一步：阅读 [BEST-PRACTICES.md](./BEST-PRACTICES.md) 与 [MICROSERVICES.md](./MICROSERVICES.md)

[⬅️ 返回 README](../README.md) · [📐 架构详解](./ARCHITECTURE.md) · [🎯 最佳实践](./BEST-PRACTICES.md) · [🛰️ 微服务与 Saga](./MICROSERVICES.md)

</div>
