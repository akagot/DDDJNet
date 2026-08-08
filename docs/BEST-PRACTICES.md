# DDDJNet 最佳实践指南（Best Practices）

> **适用版本**：DDDJNet v1.0（基于 .NET 8+ / 9 / 10）  
> **目标读者**：DDDJNet 框架使用者、企业级 .NET 架构师、领域驱动设计实践者  
> **更新时间**：2026-08-08  
> **字数目标**：10,000+ 字

本指南基于 DDD 战术模式与 .NET 生态 2024–2026 综述报告、.NET DDD 框架全景调研报告，并结合 ABP Framework / Furion / MasaFramework / CleanArchitecture / Wolverine / Marten 等开源框架的实践提炼而成。**所有规则都有可执行的代码示例**与**反例对照**，并附带决策表帮助在不同场景下做选择。

---

## 目录

1. [DDD 编码规范](#1-ddd-编码规范)
2. [聚合根设计原则](#2-聚合根设计原则)
3. [值对象设计原则](#3-值对象设计原则)
4. [领域事件设计](#4-领域事件设计)
5. [仓储模式使用](#5-仓储模式使用)
6. [Result 模式使用](#6-result-模式使用)
7. [CQRS 实践](#7-cqrs-实践)
8. [微服务拆分策略](#8-微服务拆分策略)
9. [性能优化](#9-性能优化)
10. [测试策略](#10-测试策略)
11. [常见陷阱与反模式](#11-常见陷阱与反模式)
12. [代码审查清单（50 项）](#12-代码审查清单50-项)
13. [可观测性实践](#13-可观测性实践)
14. [安全实践](#14-安全实践)
15. [部署与运维](#15-部署与运维)
16. [多租户实施清单](#16-多租户实施清单) 🆕
17. [HybridCache 接入步骤](#17-hybridcache-接入步骤) 🆕
18. [Outbox 调试技巧](#18-outbox-调试技巧) 🆕
19. [Trace 链路串联](#19-trace-链路串联) 🆕
20. [性能优化清单](#20-性能优化清单) 🆕
21. [安全审计清单](#21-安全审计清单) 🆕

> 🆕 = v1.0 新增章节

---

## 1. DDD 编码规范

### 1.1 命名约定

DDDJNet 中所有"领域公民"都有一套**强语义命名规则**，目的是让代码读起来像业务语言。

| 类型 | 命名约定 | 示例 | 错误示例 |
|---|---|---|---|
| **聚合根 (AggregateRoot)** | 名词单数 | `Order`、`Customer`、`Inventory` | `OrderData`、`CustomerInfo` |
| **实体 (Entity)** | 名词单数、不可加 Data/Info/Model 后缀 | `OrderItem`、`ShippingAddress` | `OrderItemData`、`OrderItemModel` |
| **值对象 (ValueObject)** | 名词、描述度量/概念 | `Money`、`Address`、`Sku` | `MoneyVO`、`AddressValueObject` |
| **强类型 ID** | `{实体名}Id` 后缀 | `OrderId`、`CustomerId` | `OrderIdType`、`OrderGuid` |
| **仓储 (Repository)** | `I{聚合名}Repository` | `IOrderRepository` | `OrderRepo`、`OrderDao` |
| **领域服务 (DomainService)** | `{业务行为}Service` | `PricingService`、`ShippingCalculator` | `OrderHelper`、`OrderUtil` |
| **应用服务/Handler** | `{动作}CommandHandler` / `{动作}QueryHandler` | `PlaceOrderHandler`、`GetOrderHandler` | `OrderBusiness`、`OrderManager` |
| **领域事件 (DomainEvent)** | 过去时态动词 + 名词 | `OrderPlaced`、`PaymentCaptured` | `PlaceOrderEvent`、`OnOrderPlace` |
| **集成事件 (IntegrationEvent)** | 过去时态 + `IntegrationEvent` 后缀 | `OrderPlacedIntegrationEvent` | `OrderPlacedMessage` |
| **规约 (Specification)** | `{条件}Specification` | `OverdueOrdersSpec`、`HighValueCustomerSpec` | `OrderSpec`、`OrderQuery` |
| **SmartEnum** | 名词短语 | `OrderStatus`、`PaymentMethod` | `OrderStatusEnum` |

#### ✅ Do

- 所有 ID 用强类型（Vogen 生成的 `OrderId`、`CustomerId`）
- 事件名用过去时态（业务已经"发生了"）
- 仓储接口以聚合根为单位（`IOrderRepository`，而非 `IOrderItemRepository`）
- 领域服务名要体现"业务能力"，而非技术实现

#### ❌ Don't

- ❌ `OrderData`、`OrderInfo`、`OrderModel`（"Data/Info/Model" 是反模式后缀）
- ❌ `Manager`、`Helper`、`Util`（含义不清，无法表达领域能力）
- ❌ `OrderDTO` 与 `OrderDto` 混用（C# 官方推荐 `Dto`）
- ❌ `IOrderService` 既当应用服务又当领域服务

#### 💡 Pro Tip

> 使用 EditorConfig + `.editorconfig` 强制命名风格；用 **.NET Roslyn 分析器**（`Microsoft.CodeAnalysis.PublicApiAnalyzers`）约束公开 API 命名一致性。在 CI 中运行 `dotnet format --verify-no-changes` 杜绝命名漂移。

#### 📊 Code Example

```csharp
// ✅ 推荐：命名清晰、体现业务
public class Order : AggregateRoot<OrderId>
{
    public OrderId Id { get; private set; }
    public Money Total { get; private set; }
    public OrderStatus Status { get; private set; }
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public static Order Place(CustomerId customerId, IReadOnlyList<OrderItem> items)
    {
        // 业务规则校验 + 创建聚合
    }
}

public sealed record OrderPlacedDomainEvent(
    OrderId OrderId,
    CustomerId CustomerId,
    Money Total,
    DateTime OccurredAtUtc) : IDomainEvent;

// ❌ 反例：命名混乱
public class OrderData
{
    public Guid Id;
    public string Status;
}
public class OrderHelper
{
    public void DoSomething(OrderData order) { /* 不知道做什么 */ }
}
```

#### 🎯 Decision Table

| 元素 | 何时用单数 | 何时用复数 | 备注 |
|---|---|---|---|
| 聚合根 | ✅ 永远单数 | ❌ | 表达"一个完整的业务实体" |
| 实体 | ✅ 永远单数 | ❌ | 同上 |
| 值对象 | ✅ 单数 | ❌ | 描述"概念"，如 `Address` |
| 集合字段 | — | ✅ `_items`、`_lines` | 私有集合用复数 |
| 公开只读集合 | — | ✅ `Items`、`Lines` | 暴露 `IReadOnlyCollection<T>` |

---

### 1.2 命名空间组织

DDDJNet 推荐**"按 Bounded Context + 战术模式"**双层命名空间。

#### ✅ Do

```text
DDDJNet.Orders                          ← Bounded Context 根
├── DDDJNet.Orders.Domain              ← 领域层
│   ├── DDDJNet.Orders.Domain.Orders
│   ├── DDDJNet.Orders.Domain.Customers
│   ├── DDDJNet.Orders.Domain.Shared   ← 跨聚合共享
│   └── DDDJNet.Orders.Domain.SeedWork ← 基础设施
├── DDDJNet.Orders.Application
│   ├── DDDJNet.Orders.Application.Orders
│   │   ├── Commands
│   │   ├── Queries
│   │   ├── Handlers
│   │   └── Validators
├── DDDJNet.Orders.Infrastructure
└── DDDJNet.Orders.Api
```

#### ❌ Don't

- ❌ `DDDJNet.Common`、`DDDJNet.Utils`、`DDDJNet.Helpers` —— 含义不清，是"垃圾抽屉"
- ❌ `DDDJNet.Orders.Entities` —— `Entities` 是反 DDD 后缀，类本身已表明是 Entity
- ❌ 命名空间深度超过 5 层

#### 💡 Pro Tip

> DDDJNet 约定**一个 Bounded Context = 一个命名空间根** + 三个项目（`Domain` / `Application` / `Infrastructure`），最后挂一个 `Api` 表现层项目。这样强制团队无法跨 Context 直接引用内部类型。

---

### 1.3 文件结构

#### ✅ Do

- 一个公开类 / 接口 / 记录 = 一个 `.cs` 文件
- 文件名 = 类名（PascalCase 严格一致）
- 相关类型聚合到同一目录（如 `Events/`、`Specifications/`）
- 不要按"技术分层"组织文件，要按"特性"（Feature）组织

```text
Orders/                                  ← Bounded Context
├── Domain/                               ← 纯领域（无外部依赖）
│   ├── Orders/
│   │   ├── Order.cs                      ← 聚合根
│   │   ├── OrderItem.cs                  ← 实体
│   │   ├── Events/
│   │   │   ├── OrderPlacedDomainEvent.cs
│   │   │   └── OrderCancelledDomainEvent.cs
│   │   └── Specifications/
│   │       ├── OrdersByCustomerSpec.cs
│   │       └── OverdueOrdersSpec.cs
│   └── Shared/
│       ├── Money.cs
│       └── Address.cs
└── Application/
    └── Orders/
        ├── PlaceOrder/
        │   ├── PlaceOrderCommand.cs
        │   ├── PlaceOrderHandler.cs
        │   └── PlaceOrderValidator.cs
        └── CancelOrder/
```

#### ❌ Don't

- ❌ 一个文件放 10 个相关类（应拆分）
- ❌ 文件名 `OrderAggregate.cs` 包含多个聚合根
- ❌ 公共类用 `internal` 修饰语以避免"文件污染"

#### 💡 Pro Tip

> DDDJNet 脚手架会按特性（Feature）生成 Vertical Slice 目录，**Command / Handler / Validator / Endpoint 同目录**，改一个特性只动一个文件夹，符合 VSA 原则。

---

### 1.4 可见性原则（public / internal / private）

| 元素 | 默认可见性 | 说明 |
|---|---|---|
| 领域层全部类型 | `public` | 跨项目引用，但避免暴露不必要成员 |
| 聚合根的状态变更方法 | `public` | 必须外部可调用 |
| 内部状态、辅助方法 | `private` / `protected` | 封装不变量 |
| 仓储实现类 | `internal` | 不暴露给上层 |
| DI 扩展方法 | `internal` | 防止误用 |
| DTO 字段 | `public init` | record 风格 |
| 工厂方法 | `public static` | 推荐静态工厂 |

#### ✅ Do

```csharp
public class Order : AggregateRoot<OrderId>
{
    public OrderId Id { get; private set; }              // private set 防外部修改
    public OrderStatus Status { get; private set; }
    
    public static Order Place(CustomerId customerId)    // 静态工厂
    {
        // 业务规则校验
        return new Order(...);
    }
    
    internal void Apply(OrderItemAddedEvent evt)        // 事件溯源回放用
    {
        // 内部状态变更
    }
}
```

#### ❌ Don't

- ❌ 用 `public` setter 暴露所有属性
- ❌ 用 `[InternalsVisibleTo]` 滥用跨项目访问
- ❌ 把 EF Core 实体 `public` 暴露给 Api 层（必须经 DTO 中转）

#### 💡 Pro Tip

> 启用 **CA1062**（验证参数非空）、**CA1051**（可见实例字段）、**CA1812**（避免未实例化的 internal 类）等 Roslyn 分析器，让编译器替你把关。

---

## 2. 聚合根设计原则

聚合根是 DDD 的"原子业务单元"，所有不变量（invariant）都应在聚合根内部守护。

### 2.1 单一职责

每个聚合根只表达**一个核心业务概念**，不要把"订单 + 物流 + 支付"塞进一个聚合。

#### ✅ Do

```csharp
public class Order : AggregateRoot<OrderId>
{
    public OrderId Id { get; private set; }
    public CustomerId CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money Total => _items.Sum(i => i.Subtotal);
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    // 只管"订单"自己的事
}
```

#### ❌ Don't

```csharp
// ❌ 反例：大泥球聚合
public class Order : AggregateRoot<OrderId>
{
    public ShippingInfo Shipping { get; set; }       // 属于 Shipping 聚合
    public PaymentInfo Payment { get; set; }         // 属于 Payment 聚合
    public List<InventoryReservation> Reservations { get; set; }  // 属于 Inventory 聚合
}
```

#### 💡 Pro Tip

> 一句话测试："删除这个对象，业务还合理吗？" 如果删除 `Order.Shipping` 后 `Order` 仍合理，Shipping 就该是另一个聚合。

---

### 2.2 不变量守护

所有"必须永远成立"的业务规则，由聚合根在状态变更方法入口**主动校验**。

#### ✅ Do

```csharp
public class Order : AggregateRoot<OrderId>
{
    public void AddItem(Sku sku, int quantity, Money unitPrice)
    {
        // 不变量 1：订单只能在下单后 5 分钟内修改
        if (Status != OrderStatus.Pending)
            throw new DomainException("只有待处理订单可添加商品");

        // 不变量 2：每个 SKU 只能添加一次（数量累加）
        var existing = _items.FirstOrDefault(i => i.Sku == sku);
        if (existing is not null)
            throw new DomainException($"SKU {sku} 已存在，请使用 UpdateQuantity");

        // 不变量 3：数量必须为正
        if (quantity <= 0) throw new DomainException("数量必须大于 0");
        if (unitPrice.Amount < 0) throw new DomainException("价格不能为负");

        _items.Add(new OrderItem(sku, quantity, unitPrice));
        AddDomainEvent(new OrderItemAddedDomainEvent(Id, sku, quantity));
    }

    public void Cancel(string reason)
    {
        if (Status == OrderStatus.Shipped)
            throw new DomainException("已发货订单无法取消");
        if (Status == OrderStatus.Cancelled)
            throw new DomainException("订单已取消");

        Status = OrderStatus.Cancelled;
        AddDomainEvent(new OrderCancelledDomainEvent(Id, reason));
    }
}
```

#### ❌ Don't

- ❌ 把不变量检查放在 Controller / Service 层（业务规则必须在领域内）
- ❌ 不变量散落在多个方法中（聚合根"碎片化"）
- ❌ 用 `try/catch` 守护不变量（应用 throw 主动失败）

#### 💡 Pro Tip

> 领域异常建议自定义 `DomainException` 基类，并配合 **Wolverine / MediatR 的全局异常中间件**统一映射为 `ErrorOr.Error` 或 HTTP 400/409。

---

### 2.3 状态机显式化

订单、审批等有"生命周期"的对象必须用**显式状态机**表达。

#### ✅ Do

```csharp
// 1) 用 SmartEnum 表达状态
public sealed class OrderStatus : SmartEnum<OrderStatus>
{
    public static readonly OrderStatus Pending   = new(nameof(Pending), 1);
    public static readonly OrderStatus Confirmed = new(nameof(Confirmed), 2);
    public static readonly OrderStatus Shipped   = new(nameof(Shipped), 3);
    public static readonly OrderStatus Cancelled = new(nameof(Cancelled), 4);

    private OrderStatus(string name, int value) : base(name, value) { }

    public bool CanTransitionTo(OrderStatus next) =>
        (this, next) switch
        {
            (Pending, Confirmed)   => true,
            (Pending, Cancelled)   => true,
            (Confirmed, Shipped)   => true,
            (Confirmed, Cancelled) => true,
            _ => false
        };
}

// 2) 聚合根内部用状态机
public class Order : AggregateRoot<OrderId>
{
    public void Confirm()
    {
        if (!Status.CanTransitionTo(OrderStatus.Confirmed))
            throw new DomainException($"无法从 {Status} 转换到 Confirmed");
        Status = OrderStatus.Confirmed;
        AddDomainEvent(new OrderConfirmedDomainEvent(Id));
    }
}
```

#### ❌ Don't

- ❌ 用魔法字符串 `"Confirmed"` 表示状态
- ❌ 状态判断散落在多个 if-else（无法看清全局）

#### 📊 Code Example 对比

```csharp
// ❌ 反例：字符串 + if-else
public void Confirm()
{
    if (Status == "Pending")
        Status = "Confirmed";
    else
        throw new Exception("不能确认");
}
// 问题：拼写错误、状态列表散落、IDE 无法提示

// ✅ 正例：SmartEnum + 状态机
public void Confirm()
{
    if (!Status.CanTransitionTo(OrderStatus.Confirmed))
        throw new DomainException($"无法从 {Status} 转换到 Confirmed");
    Status = OrderStatus.Confirmed;
}
```

#### 🎯 Decision Table：状态机选型

| 状态数 | 简单程度 | 推荐方案 |
|---|---|---|
| < 5 个状态，< 5 个转换 | 简单 | 原生 `enum` + 静态字典 |
| 5–20 个状态，复杂转换 | 中 | **Ardalis.SmartEnum** + 转换矩阵 |
| > 20 个状态 / 多角色审批 | 复杂 | **Stateless** 库 或 **MassTransit Automatonymous** |

---

### 2.4 避免大聚合

大聚合是 DDD 最常见的反模式，会导致并发冲突、加载缓慢、内存占用高。

#### ✅ Do

- 一个聚合包含 1–3 个实体（不包括值对象）
- 总字段数 < 30
- 加载聚合只触 1–2 张表
- 跨聚合通过 **ID 引用**，不通过对象引用

#### ❌ Don't

- ❌ 聚合跨越 5+ 张表
- ❌ 每次加载都把"订单 + 所有历史 + 物流 + 评价"全加载
- ❌ 跨聚合直接修改对方状态（`order.Shipping.Update(...)`）

#### 💡 Pro Tip

> 用 **"事务边界测试"** 判断：两个对象的修改是否需要"原子提交"？如果不需要（最终一致即可），就该拆成两个聚合。

#### 🎯 Decision Table

| 场景 | 单聚合 | 多聚合 |
|---|---|---|
| 订单 + 订单行项 | ✅（强一致） | — |
| 订单 + 物流单 | ❌（最终一致即可） | ✅ 独立 Shipping 聚合 |
| 订单 + 支付单 | ❌（支付异步） | ✅ 独立 Payment 聚合 |
| 用户 + 角色 | ❌（关系多变） | ✅ User / Role 独立 |
| 购物车 + 商品快照 | ✅（必须原子） | — |

---

### 2.5 强一致性边界

聚合内部 = 强一致（一个事务）；聚合之间 = 最终一致（领域事件 + Outbox）。

#### ✅ Do

```csharp
// 单个 Handler / 事务：聚合内部强一致
public static async Task<OrderPlacedDomainEvent> Handle(PlaceOrderCommand cmd, IDocumentSession session)
{
    var order = Order.Place(cmd.CustomerId, cmd.Items);
    session.Store(order);                                  // 单事务
    await session.SaveChangesAsync();
    return new OrderPlacedDomainEvent(order.Id);           // 同步派发
}
```

#### ❌ Don't

- ❌ 一个事务跨两个聚合（造成隐式耦合）
- ❌ 用分布式锁（Redis / Zookeeper）做"伪强一致"

#### 💡 Pro Tip

> 聚合之间用 **领域事件 + Outbox + 幂等消费者** 实现最终一致，永远不要为了"方便"而合并聚合。

---

### 2.6 跨聚合通过 ID 而非对象引用

#### ✅ Do

```csharp
public class Order : AggregateRoot<OrderId>
{
    public CustomerId CustomerId { get; private set; }   // ID，不是对象
    // 不持有 Customer 实体
}
```

#### ❌ Don't

```csharp
// ❌ 反例：跨聚合对象引用
public class Order : AggregateRoot<OrderId>
{
    public Customer Customer { get; set; }  // 错！会强制加载整个 Customer
}
```

#### 📊 Code Example 对比

```csharp
// ✅ 通过 ID 跨聚合
public class Order : AggregateRoot<OrderId>
{
    public CustomerId CustomerId { get; private set; }
}

// 在 Application 层按需加载
public static async Task<OrderDto> Handle(GetOrderDetailQuery q, IOrderRepository repo, ICustomerRepository customerRepo)
{
    var order = await repo.GetByIdAsync(q.OrderId);
    var customer = await customerRepo.GetByIdAsync(order.CustomerId);  // 显式按需
    return OrderDto.From(order, customer);
}
```

#### 💡 Pro Tip

> ID 引用 + 显式按需加载 = 聚合边界的"物理隔离"。需要批量信息时用 **领域事件同步投影**到读模型，而不是 JOIN 多个聚合。

---

## 3. 值对象设计原则

值对象（Value Object）= **无身份 + 不可变 + 自描述**。

### 3.1 不可变

#### ✅ Do

```csharp
public readonly record struct Money(decimal Amount, string Currency)
{
    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException("货币不一致");
        return new Money(Amount + other.Amount, Currency);
    }
}
```

#### ❌ Don't

```csharp
// ❌ 反例：可变值对象
public class Money
{
    public decimal Amount { get; set; }   // 错！可被外部修改
    public string Currency { get; set; }
}
```

---

### 3.2 自我验证

值对象在构造时**必须自验**，避免"无效 Money"在系统中流转。

#### ✅ Do

```csharp
// 方案 1：record + 工厂方法
public readonly record struct Email
{
    public string Value { get; }
    private Email(string value) => Value = value;
    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            throw new DomainException("Invalid email");
        return new Email(value);
    }
}

// 方案 2：Vogen（推荐）
[ValueObject<string>(conversions: Conversions.EfCoreValueConverter)]
public partial class Email
{
    private static Validation Validate(string v) =>
        v.Contains('@') ? Validation.Ok : Validation.Invalid();
}
```

#### ❌ Don't

- ❌ 信任输入数据，不做验证
- ❌ 把验证逻辑散落在 Handler / Service

---

### 3.3 无副作用

值对象的方法**必须返回新值**，不能修改自身。

#### ✅ Do

```csharp
public Money Add(Money other) => new(Amount + other.Amount, Currency);
public Money Multiply(decimal factor) => new(Amount * factor, Currency);
```

#### ❌ Don't

```csharp
public void Add(Money other)  // 错！修改自身
{
    Amount += other.Amount;
}
```

---

### 3.4 用 record struct 优先

#### 📊 Code Example 对比

```csharp
// ✅ 推荐：readonly record struct
public readonly record struct Address(string Street, string City, string ZipCode, string Country);

// ✅ 备选：Vogen（需要 EF Core / 验证集成时）
[ValueObject<string>]
public partial class Address
{
    private static Validation Validate(string v) => Validation.Ok;
}

// ❌ 反例：可变 class
public class Address
{
    public string Street { get; set; }
    public string City { get; set; }
}
```

#### 🎯 Decision Table：值对象实现选型

| 场景 | 推荐 | 理由 |
|---|---|---|
| 简单度量（Money / DateRange） | `readonly record struct` | 零分配、值语义 |
| 需要 EF Core 映射 | **Vogen `[ValueObject]`** | 自动生成 ValueConverter |
| 需要 JSON 自定义序列化 | `record class` + `JsonConverter` | 控制序列化逻辑 |
| 需要携带行为 + 字段较多 | `record class` | struct 不适合 > 4 字段 |
| 需要继承 | `record class` | struct 不支持继承 |

#### 💡 Pro Tip

> DDDJNet 约定：VO 默认 `readonly record struct`；与 EF Core 集成的 VO 用 **Vogen**。实体**禁止**使用 `record`（破坏 EF Core 变更追踪）。

---

## 4. 领域事件设计

### 4.1 命名规范（动词过去式）

领域事件描述"已经发生的事情"，所以用**过去时**。

#### ✅ Do

- `OrderPlaced`、`OrderConfirmed`、`OrderShipped`、`OrderCancelled`
- `PaymentCaptured`、`PaymentRefunded`
- `InventoryReserved`、`InventoryReleased`

#### ❌ Don't

- ❌ `PlaceOrderEvent`、`OnOrderPlaced`、`OrderPlacedEventData`
- ❌ `CreateOrderCommand`（这是命令，不是事件）
- ❌ `OrderStatusChangedEvent`（含糊，应说清楚变成什么：`OrderActivatedEvent`）

#### 💡 Pro Tip

> 事件名 = 业务结果，不是过程。把 `ProcessPayment` 改成 `PaymentProcessed`。

---

### 4.2 包含足够上下文

事件消费者需要的**全部数据**都应在事件中，避免"反查数据库"。

#### ✅ Do

```csharp
public sealed record OrderPlacedDomainEvent(
    OrderId OrderId,
    CustomerId CustomerId,
    Money Total,
    IReadOnlyList<OrderItemSnapshot> Items,   // 完整快照
    DateTime OccurredAtUtc) : DomainEventBase;

public sealed record OrderItemSnapshot(
    Sku Sku,
    int Quantity,
    Money UnitPrice);
```

#### ❌ Don't

- ❌ 事件只放 ID，消费者必须调用 `GetByIdAsync(orderId)`（耦合 + 性能差）
- ❌ 事件携带整个聚合根（暴露内部结构）

#### 💡 Pro Tip

> DDDJNet 约定：事件载荷用**专门的 Snapshot/DTO 类型**，不直接复用聚合根。这样聚合根演化不影响事件 schema。

---

### 4.3 版本演进

事件 schema 一定会变，必须设计**可演进**的事件。

#### ✅ Do

```csharp
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredAtUtc { get; }
    int Version { get; }  // schema 版本
}

public abstract record DomainEventBase : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
    public int Version { get; init; } = 1;
}

// 演进：新版本
public sealed record OrderPlacedDomainEventV2(
    OrderId OrderId,
    CustomerId CustomerId,
    Money Total,
    IReadOnlyList<OrderItemSnapshot> Items,
    string SourceChannel,         // 新增字段
    DateTime OccurredAtUtc) : DomainEventBase
{
    public override int Version => 2;
}
```

#### ❌ Don't

- ❌ 直接修改已有事件字段（破坏下游消费者）
- ❌ 字段删除（必须标记 `[Obsolete]` 或保留 + 标记）

#### 💡 Pro Tip

> 推荐"加字段"原则：永远只**追加**字段，不删除、不改类型。下游消费者用**版本感知**的处理逻辑。

---

### 4.4 与集成事件的区别

| 维度 | Domain Event | Integration Event |
|---|---|---|
| 范围 | 进程内，同一 Bounded Context | 跨进程、跨服务 |
| 传输 | in-memory bus | 消息代理（Rabbit/Kafka） |
| 持久性 | 否（默认） | 必须（Outbox 落库） |
| 一致性 | 强（同事务） | 最终一致 |
| 重试 | 不需要 | 必需 + 幂等 |
| Schema 演化 | 自由（编译期控制） | 受限（必须兼容） |
| 序列化 | .NET 对象 | JSON / Protobuf / Avro |

#### ✅ Do

```csharp
// Domain Event：进程内派发
public sealed record OrderPlacedDomainEvent(
    OrderId OrderId,
    Money Total,
    DateTime OccurredAtUtc) : DomainEventBase;

// Integration Event：跨服务，额外携带追踪信息
public sealed record OrderPlacedIntegrationEvent(
    Guid EventId,
    string SourceService,
    int Version,
    OrderId OrderId,
    CustomerId CustomerId,
    Money Total,
    Guid CorrelationId,
    Guid CausationId,
    DateTime OccurredAtUtc) : IntegrationEventBase;

// Mapper：Domain → Integration
public class OrderPlacedMapper : IIntegrationEventMapper<OrderPlacedDomainEvent, OrderPlacedIntegrationEvent>
{
    public OrderPlacedIntegrationEvent Map(OrderPlacedDomainEvent evt) =>
        new(Guid.NewGuid(), "OrderService", 1, evt.OrderId, default, evt.Total, ..., evt.OccurredAtUtc);
}
```

#### ❌ Don't

- ❌ 同一事件既当 Domain Event 又当 Integration Event（schema 耦合）
- ❌ Domain Event 序列化后跨进程传递（绑定特定序列化器）

#### 💡 Pro Tip

> DDDJNet 模板自动生成 `OrderPlacedDomainEvent`（Domain 层）和 `OrderPlacedIntegrationEvent`（Application.Contracts 层）+ 双向 Mapper，避免"复用"陷阱。

---

## 5. 仓储模式使用

### 5.1 何时用 / 何时不用

#### ✅ Do：什么时候用仓储

- 跨多个聚合根的复杂查询（需要 Specification 组合）
- 业务层需要解耦 EF Core（可测试性）
- 需要"按业务概念"加载（`OrdersByCustomerSpec`）而不是"按 SQL 概念"

#### ❌ Don't：什么时候不用

- ❌ 简单的"按主键查"（直接用 `DbContext.Set<T>().FindAsync` 即可）
- ❌ 写操作（直接 `Add` / `Update` / `Remove`，仓储不是必须）
- ❌ 单表 CRUD 后台（用 Scaffolded Razor Pages 即可）

#### 💡 Pro Tip

> DDDJNet 默认 `IOrderRepository` 只暴露 5 个方法：`GetBySpecAsync`、`ListAsync`、`CountAsync`、`AddAsync`、`UpdateAsync`。任何额外的"专用查询"都应**通过 Specification 表达**，而不是加仓储方法。

---

### 5.2 Aggregate-only 原则

仓储只针对**聚合根**暴露，**不暴露聚合内部的实体**。

#### ✅ Do

```csharp
public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct = default);
    // Load 时通过 Include 加载 OrderItem
}

// 加载时：
public class OrderByIdSpec : SingleResultSpecification<Order>
{
    public OrderByIdSpec(OrderId id) =>
        Query.Where(o => o.Id == id).Include(o => o.Items);
}
```

#### ❌ Don't

```csharp
// ❌ 反例：暴露 OrderItem 仓储
public interface IOrderItemRepository : IRepository<OrderItem>
{
    Task<OrderItem?> GetByIdAsync(OrderItemId id);
    // 这是泄漏！OrderItem 不是聚合根
}
```

#### 💡 Pro Tip

> DDDJNet 提供了 `Architecture.Test`：自动扫描"非聚合根类型是否被注册为仓储"，一旦发现 CI 失败。

---

### 5.3 Specification 配合

#### ✅ Do

```csharp
// 1) 单结果
public class OrderByIdSpec : SingleResultSpecification<Order>
{
    public OrderByIdSpec(OrderId id) =>
        Query.Where(o => o.Id == id)
             .Include(o => o.Items)
             .TagWith("OrderByIdSpec");
}

// 2) 多结果 + 动态过滤
public class OrdersByFilterSpec : Specification<Order>
{
    public OrdersByFilterSpec(OrderFilter f)
    {
        Query.Include(o => o.Items)
             .Where(o => o.CustomerId == f.CustomerId, f.CustomerId.HasValue)
             .Where(o => o.Status == f.Status, f.Status.HasValue)
             .Where(o => o.CreatedAt >= f.From, f.From.HasValue)
             .OrderByDescending(o => o.CreatedAt);
    }
}

// 使用
var order = await _repo.GetBySpecAsync(new OrderByIdSpec(id), ct);
var page  = await _repo.ListAsync(new OrdersByFilterSpec(filter), ct);
```

#### ❌ Don't

- ❌ 仓储方法爆炸（`GetByIdAndStatusAndDateRangeAsync(...)`）
- ❌ Specification 内部使用 `AsNoTracking()`（让仓储统一控制）
- ❌ 在 Specification 里写业务规则（仅用于查询表达）

---

### 5.4 异步优先

#### ✅ Do

```csharp
Task<Order?> GetBySpecAsync(ISpecification<Order> spec, CancellationToken ct = default);
Task<IReadOnlyList<Order>> ListAsync(ISpecification<Order> spec, CancellationToken ct = default);
Task<int> CountAsync(ISpecification<Order> spec, CancellationToken ct = default);
```

#### ❌ Don't

- ❌ 同步方法 `Order GetBySpec(...)`（阻塞线程池，AspNet Core 全异步必须)
- ❌ 忘记传递 `CancellationToken`（无法响应请求取消）

#### 💡 Pro Tip

> DDDJNet 模板自动为所有仓储方法生成 `CancellationToken` 参数 + 默认值 `= default`。Architecture test 确保**没有任何方法漏掉 CT**。

---

## 6. Result 模式使用

### 6.1 业务失败 vs 异常

**业务失败** = 可预期的、用 Result 表达；**系统异常** = 不可预期的、抛异常。

#### ✅ Do

```csharp
// 业务失败 → Result
public async Task<ErrorOr<OrderDto>> Handle(PlaceOrderCommand cmd, CancellationToken ct)
{
    if (await _customerRepo.GetByIdAsync(cmd.CustomerId, ct) is null)
        return Error.NotFound("CUSTOMER_NOT_FOUND", "客户不存在");

    if (await _stock.IsOutOfStockAsync(cmd.Sku, ct))
        return Error.Conflict("OUT_OF_STOCK", "库存不足");

    // ... 业务逻辑
    return orderDto;
}

// 系统异常 → throw
public async Task<Order> LoadAsync(OrderId id, CancellationToken ct)
{
    var order = await _db.Orders.FindAsync(id, ct)
        ?? throw new OrderNotFoundException(id);  // 系统级异常
    return order;
}
```

#### ❌ Don't

- ❌ 用异常做业务控制流（`throw new BusinessException("库存不足")`）
- ❌ 所有方法都返回 Result（包括 `GetById` 找不到的情况）
- ❌ 在基础设施层使用 Result（基础设施异常应抛）

#### 🎯 Decision Table

| 场景 | 用 Result | 用 Exception |
|---|---|---|
| 用户输入错误（校验失败） | ✅ | ❌ |
| 业务规则冲突（库存不足） | ✅ | ❌ |
| 资源未找到 | ✅ | ❌ |
| 第三方 API 故障 | ❌ | ✅ |
| 数据库连接失败 | ❌ | ✅ |
| 内存溢出 | ❌ | ✅ |
| 框架内部断言 | ❌ | ✅ |

---

### 6.2 错误码设计

#### ✅ Do

错误码采用**分层命名**：

```text
{BOUNDED_CONTEXT}.{AGGREGATE}.{ERROR_NAME}

示例：
ORDER.NOT_FOUND
ORDER.OUT_OF_STOCK
ORDER.INVALID_STATE
PAYMENT.CARD_DECLINED
PAYMENT.INSUFFICIENT_FUNDS
CUSTOMER.EMAIL_ALREADY_EXISTS
```

#### ❌ Don't

- ❌ `ERR_001`（无语义）
- ❌ `InvalidInput`（未指定是哪个字段）
- ❌ 不同服务用同名的"通用错误"（`NOT_FOUND` 太泛）

#### 💡 Pro Tip

> 把所有错误码集中到 `BuildingBlocks/Errors/ErrorCodes.cs`，让团队成员**一眼能找全**所有可能的错误。

---

### 6.3 ErrorType 选择

ErrorOr 提供 4 种 `ErrorType`，对应 HTTP 状态码：

| ErrorType | HTTP | 适用场景 |
|---|---|---|
| `ErrorType.Validation` | 400 | 输入校验失败 |
| `ErrorType.NotFound` | 404 | 资源未找到 |
| `ErrorType.Conflict` | 409 | 业务冲突（重复、状态机非法） |
| `ErrorType.Unauthorized` | 401 | 未认证 |
| `ErrorType.Forbidden` | 403 | 已认证但无权限 |
| `ErrorType.Failure` | 500 | 业务级失败（非系统异常） |

#### ✅ Do

```csharp
return Error.NotFound("ORDER.NOT_FOUND", $"订单 {id} 不存在");
return Error.Conflict("ORDER.OUT_OF_STOCK", $"SKU {sku} 库存不足");
return Error.Validation("ORDER.INVALID_QUANTITY", "数量必须大于 0");
```

#### ❌ Don't

- ❌ 所有错误都用 `Error.Failure`（丢失语义，HTTP 状态全变 500）
- ❌ 错误消息暴露内部细节（`"SQL exception: duplicate key 'idx_orders_customer'"`）

#### 💡 Pro Tip

> DDDJNet 的 `ErrorOr.AspNetCore` 中间件自动把 `ErrorOr` 映射为 `ProblemDetails`（RFC 7807），前端可直接消费。

---

## 7. CQRS 实践

### 7.1 Command 命名

**Command = 意图**，命名体现"业务动作"。

#### ✅ Do

```csharp
public record PlaceOrderCommand(
    CustomerId CustomerId,
    IReadOnlyList<OrderItemDto> Items) : ICommand<ErrorOr<OrderId>>;

public record ConfirmOrderCommand(OrderId OrderId) : ICommand<ErrorOr<Unit>>;
public record CancelOrderCommand(OrderId OrderId, string Reason) : ICommand<ErrorOr<Unit>>;
```

#### ❌ Don't

- ❌ `CreateOrderRequest`（Request 是 Web 概念）
- ❌ `UpdateOrderCommand`（"Update"太宽泛，应说明"做什么"）
- ❌ 同一个 Command 既能下单又能取消（违背 CQS）

#### 💡 Pro Tip

> Command 命名遵循 **"动词 + 实体"** 模式，且必须是**命令式**（不是过去时）。每个 Command 对应一个 Use Case。

---

### 7.2 Query 优化

Query 只负责**读数据**，不能有副作用。

#### ✅ Do

```csharp
// 1) 投影到 DTO，避免加载整个聚合
public record GetOrderByIdQuery(OrderId OrderId) : IQuery<ErrorOr<OrderDto>>;

// 2) Handler 中用 AsNoTracking + ProjectTo
public async Task<ErrorOr<OrderDto>> Handle(GetOrderByIdQuery q, CancellationToken ct)
{
    return await _db.Orders
        .AsNoTracking()
        .Where(o => o.Id == q.OrderId)
        .ProjectTo<OrderDto>(_mapper.ConfigurationProvider)
        .FirstOrDefaultAsync(ct)
        ?? Error.NotFound("ORDER.NOT_FOUND", "订单不存在");
}

// 3) 多结果 Query 支持分页
public record ListOrdersQuery(int Page, int Size) : IQuery<ErrorOr<PagedResult<OrderSummaryDto>>>;
```

#### ❌ Don't

- ❌ Query 修改数据库（破坏 CQS）
- ❌ 加载整个聚合再映射（应直接 `ProjectTo`）
- ❌ Query 返回 `IQueryable` 给 Controller（泄漏 ORM）
- ❌ 忘记分页（`ListAsync(spec)` 可能返回 100 万行）

#### 💡 Pro Tip

> DDDJNet 模板约定：**所有 Query 必须返回 DTO 类型**（不返回 Entity），由 Architecture Test 强制。

---

### 7.3 Pipeline Behaviors 顺序

Wolverine / MediatR 的 Pipeline 行为有**严格顺序**，错位会导致性能浪费或 bug。

#### ✅ Do：推荐顺序（从外到内）

```text
1. LoggingBehavior              ← 最外层：记录完整链路
2. TracingBehavior              ← OTel Span 包裹
3. AuthorizationBehavior        ← 鉴权
4. ValidationBehavior           ← FluentValidation
5. UnitOfWorkBehavior           ← 事务
6. [实际 Handler]                ← 最内层：业务逻辑
7. DomainEventDispatcherBehavior ← 派发领域事件
8. PerformanceBehavior          ← 慢命令告警
```

```csharp
// Wolverine 示例
options.Policies.AddMiddleware<LoggingMiddleware>();
options.Policies.AddMiddleware<TracingMiddleware>();
options.Policies.AddMiddleware<AuthorizationMiddleware>();
options.Policies.AddMiddleware<ValidationMiddleware>();
options.Policies.AddMiddleware<UnitOfWorkMiddleware>();
```

#### ❌ Don't

- ❌ Validation 在 Logging 之外（日志会记录无效请求）
- ❌ UnitOfWork 在 Validation 之外（无效请求也会开事务）
- ❌ Tracing 在最内层（无法追踪整个 Pipeline）

#### 🎯 Decision Table

| 行为 | 位置 | 原因 |
|---|---|---|
| Logging | 最外层 | 看到所有请求，包括失败的 |
| Tracing | 次外层 | Span 覆盖完整 Pipeline |
| Authorization | 验证之前 | 无权限请求不消耗验证资源 |
| Validation | 鉴权之后 | 已认证用户的输入才需要验证 |
| UnitOfWork | 验证之后 | 无效请求不应开事务 |
| 业务 Handler | 最内层 | 所有前置检查通过才执行业务 |

---

### 7.4 Validation 粒度

#### ✅ Do

- **基础格式验证**（非空、长度、范围）→ FluentValidation
- **业务规则验证**（库存、唯一性）→ Handler 内
- **不变量验证**（聚合内部）→ 聚合根方法内

```csharp
// 1) FluentValidation：基础格式
public class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty().Must(x => x.Count <= 100).WithMessage("单次最多 100 项");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Sku).NotEmpty();
            item.RuleFor(i => i.Quantity).GreaterThan(0);
        });
    }
}

// 2) Handler：业务规则
public async Task<ErrorOr<OrderId>> Handle(PlaceOrderCommand cmd, CancellationToken ct)
{
    if (await _customerRepo.GetByIdAsync(cmd.CustomerId, ct) is null)
        return Error.NotFound("CUSTOMER.NOT_FOUND", "客户不存在");
    // ...
}

// 3) 聚合根：不变量
public void AddItem(Sku sku, int quantity)
{
    if (quantity <= 0) throw new DomainException("数量必须 > 0");
    // ...
}
```

#### ❌ Don't

- ❌ 把库存检查写在 FluentValidation（违反分层）
- ❌ 把不变量检查写在 Handler（应在聚合内部）
- ❌ 同一校验逻辑在三处都写（重复）

#### 💡 Pro Tip

> DDDJNet 模板自动为每个 Command 生成 Validator，并注册到 MediatR/Wolverine Pipeline。**新 Command 必须有 Validator**，由 Architecture Test 强制。

---

## 8. 微服务拆分策略

### 8.1 何时拆

#### ✅ Do：必须拆的信号

- **团队 > 50 人**：合并 PR 频繁冲突
- **编译 / 部署时间 > 15 分钟**：开发体验崩溃
- **故障域隔离**：核心业务不能被边缘功能拖死
- **不同 SLO**：订单系统要 99.99%，报表系统只要 99.5%
- **独立伸缩**：大促时只扩容订单服务

#### ❌ Don't：过早拆的代价

- ❌ **分布式事务**：本可以用单事务解决的，现在要 Saga
- ❌ **网络不可靠**：本地调用变 RPC
- ❌ **运维成本**：N 个服务的 CI/CD、监控、日志
- ❌ **数据一致性**：跨服务 JOIN 不可能

#### 💡 Pro Tip

> **"先单体，后微服务"**（Martin Fowler）—— DDDJNet 推荐先用 **模块化单体**（每个 Bounded Context 一个程序集），等真出现上述信号时再拆分，**代码无需重写**。

---

### 8.2 Bounded Context 边界

#### ✅ Do

- 按**业务能力**切分（订单、支付、库存、账户）
- 每个 Context 有**独立的 Ubiquitous Language**
- 每个 Context 拥有**自己的数据存储**

```text
DDDJNet.Orders        ← 订单上下文（OrderService）
DDDJNet.Payments      ← 支付上下文（PaymentService）
DDDJNet.Inventory     ← 库存上下文（InventoryService）
DDDJNet.Identity      ← 身份上下文（IdentityService）
```

#### ❌ Don't

- ❌ 按技术层切分（`Order.Api` + `Order.Dao` + `Order.Service`）
- ❌ 两个 Context 共享同一张表（隐式耦合）
- ❌ Context 边界频繁变化（每次重构都跨服务改代码）

#### 🎯 Decision Table：Bounded Context 识别

| 信号 | 独立 Context | 同一 Context |
|---|---|---|
| 不同的业务对象（如 Order vs PaymentIntent） | ✅ | — |
| 不同的业务规则演化速度 | ✅ | — |
| 不同的团队 ownership | ✅ | — |
| 不同的 SLO 要求 | ✅ | — |
| 共享同一个表 / 实体 | — | ❌ 必须合并 |
| 紧密的事务一致性 | — | ❌ 必须合并 |

---

### 8.3 数据所有权

#### ✅ Do：Database per Service

- 每个微服务**独占一个数据库**（包括独立 Schema）
- 其他服务**不能直接读**对方的表
- 跨服务数据通过 **API / 集成事件**获取

```text
orders_db       ← Order Service 独占
payments_db     ← Payment Service 独占
inventory_db    ← Inventory Service 独占
```

#### ❌ Don't

- ❌ 多个服务共享一个数据库（"分布式单体"）
- ❌ 跨服务 JOIN（`SELECT * FROM orders JOIN payments ON ...`）
- ❌ 跨服务外键约束（数据库无法跨服务定义外键）

#### 💡 Pro Tip

> DDDJNet 推荐 **PostgreSQL 多 Schema** + **EF Core 迁移独立**：每个服务一个 Schema，物理上同库但逻辑隔离，简化运维。

---

### 8.4 跨服务通信

#### ✅ Do

| 场景 | 通信方式 | 协议 |
|---|---|---|
| **同步查询**（少用） | HTTP / gRPC | gRPC 优先（强类型、性能好） |
| **异步事件**（默认） | 消息总线 | RabbitMQ / Kafka / ASB |
| **广播通知** | 集成事件 | 同上 |
| **长事务编排** | Saga | MassTransit / Temporal |

```csharp
// 1) 同步：gRPC Typed Client
public class OrderServiceClient(IOrderGrpcClient grpc) : IOrderServiceClient
{
    public async Task<OrderDto> GetAsync(OrderId id, CancellationToken ct)
    {
        var reply = await grpc.GetOrderAsync(new OrderRequest { Id = id.Value.ToString() }, cancellationToken: ct);
        return OrderDto.From(reply);
    }
}

// 2) 异步：Integration Event
public sealed record OrderPlacedIntegrationEvent(...) : IntegrationEventBase;

// Outbox 自动发布
await _bus.PublishAsync(new OrderPlacedIntegrationEvent(...), ct);
```

#### ❌ Don't

- ❌ 默认同步 HTTP（容易级联故障）
- ❌ 跨服务 2PC（不可行，违反 CAP）
- ❌ 没有 Outbox 就发集成事件（双写问题）

#### 💡 Pro Tip

> DDDJNet 集成 **Polly v8 `AddStandardResilienceHandler()`** 自动给所有 HTTP 调用加 Retry + Circuit Breaker + Timeout，无需手写。

---

## 9. 性能优化

### 9.1 异步全链路

#### ✅ Do

- 所有 I/O 操作（DB / HTTP / 消息）一律 `async/await`
- 传递 `CancellationToken` 到底
- 不要 `.Result` / `.Wait()`（死锁风险）

```csharp
public async Task<OrderDto> GetAsync(OrderId id, CancellationToken ct)
{
    var order = await _repo.GetBySpecAsync(new OrderByIdSpec(id), ct);
    return _mapper.MapToDto(order);
}
```

#### ❌ Don't

- ❌ 混合 `async` 与 `Task.Run`（ThreadPool 浪费）
- ❌ 忘了传递 `CancellationToken`

#### 💡 Pro Tip

> DDDJNet 模板用 **Roslyn 分析器**强制所有 `Task` 方法必须有 `CancellationToken` 参数。

---

### 9.2 避免 N+1

#### ✅ Do：一次性 Include / ProjectTo

```csharp
// 1) EF Core Include
var orders = await _db.Orders
    .Include(o => o.Items)
    .Where(o => o.CustomerId == customerId)
    .ToListAsync(ct);

// 2) 投影（更高效）
var orderDtos = await _db.Orders
    .Where(o => o.CustomerId == customerId)
    .Select(o => new OrderDto(
        o.Id,
        o.Total.Amount,
        o.Items.Select(i => new OrderItemDto(i.Sku.Value, i.Quantity)).ToList()))
    .ToListAsync(ct);
```

#### ❌ Don't

```csharp
// ❌ 反例：循环内查询（N+1）
var orders = await _db.Orders.ToListAsync(ct);
foreach (var o in orders)
{
    o.Items = await _db.OrderItems.Where(i => i.OrderId == o.Id).ToListAsync(ct);
    // 1 + N 次查询！
}
```

---

### 9.3 AsNoTracking 默认

#### ✅ Do

- **Query**（只读）→ `AsNoTracking()` 默认
- **Command**（写操作）→ 用 EF Core 默认 Tracking

```csharp
public class OrderQueryRepository
{
    public async Task<OrderDto> GetAsync(OrderId id, CancellationToken ct)
    {
        return await _db.Orders
            .AsNoTracking()         // Query 路径无变更追踪
            .Where(o => o.Id == id)
            .ProjectTo<OrderDto>(_mapper.Config)
            .FirstOrDefaultAsync(ct);
    }
}
```

#### 💡 Pro Tip

> DDDJNet 模板默认 `DbContext` QueryTrackingBehavior = `NoTracking`，Command 路径用 `DbContext.Update(order)` 显式追踪。

---

### 9.4 投影到 DTO

#### ✅ Do：永远不要返回 Entity 给上层

```csharp
// 1) Mapperly（推荐）
[Mapper]
public partial class OrderMapper
{
    public partial OrderDto ToDto(Order order);
}

// 2) 直接 ProjectTo（最高效）
var dto = await _db.Orders
    .Where(o => o.Id == id)
    .ProjectTo<OrderDto>(_mapper.ConfigurationProvider)
    .FirstOrDefaultAsync(ct);
```

#### ❌ Don't

- ❌ 返回 `IQueryable<Order>` 给 Controller
- ❌ 返回 `Order` Entity 给 API（暴露内部结构）
- ❌ 在 Controller 里 `Order → OrderDto` 映射（应放在 Handler）

---

### 9.5 批量操作

#### ✅ Do

```csharp
// 1) EF Core 批量插入
await _db.Orders.AddRangeAsync(orders, ct);
await _db.SaveChangesAsync(ct);

// 2) EF Core 7+ 批量更新
await _db.Orders
    .Where(o => o.Status == OrderStatus.Pending && o.CreatedAt < threshold)
    .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, OrderStatus.Cancelled), ct);

// 3) EF Core 7+ 批量删除
await _db.Orders
    .Where(o => o.IsDeleted)
    .ExecuteDeleteAsync(ct);
```

#### ❌ Don't

```csharp
// ❌ 反例：循环 SaveChanges
foreach (var order in orders)
{
    _db.Orders.Add(order);
    await _db.SaveChangesAsync(ct);   // N 次事务！
}
```

---

### 9.6 缓存策略

#### ✅ Do

| 缓存类型 | 适用场景 | 工具 |
|---|---|---|
| 内存缓存（进程内） | 不变数据、配置 | `IMemoryCache` |
| 分布式缓存 | 跨实例共享 | Redis + `IDistributedCache` |
| HybridCache (.NET 9+) | 自动多级 | `HybridCache` |
| 读模型缓存 | CQRS Query 路径 | Redis + 失效策略 |

```csharp
// 1) 内存缓存
public async Task<Product?> GetAsync(ProductId id, CancellationToken ct)
{
    return await _cache.GetOrCreateAsync($"product:{id}", async entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        return await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
    });
}

// 2) HybridCache（.NET 9+，推荐）
public async Task<OrderDto> GetAsync(OrderId id, CancellationToken ct)
{
    return await _hybridCache.GetOrCreateAsync(
        $"order:{id}",
        async ct => await LoadFromDbAsync(id, ct),
        new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(10) },
        cancellationToken: ct);
}
```

#### ❌ Don't

- ❌ 缓存可变数据但不失效（脏数据）
- ❌ 用 `MemoryCache` 做分布式缓存（各实例数据不一致）
- ❌ 没有缓存键命名规范（`"order1"` vs `"orders_1"` 混用）

#### 💡 Pro Tip

> DDDJNet 模板约定缓存键格式：`{entity}:{id}` 或 `{entity}:{query}:{hash}`，并提供 `ICacheKeyBuilder` 工具统一生成。

---

## 10. 测试策略

### 10.1 单元测试（领域层）

#### ✅ Do

- 测试**业务规则**而非实现细节
- 一个测试 = 一个不变量
- 命名规范：`Method_State_ExpectedBehavior`

```csharp
public class OrderTests
{
    [Fact]
    public void AddItem_WhenStatusPending_ShouldAddItem()
    {
        // Arrange
        var order = Order.Place(CustomerId.New(), new List<OrderItem>());

        // Act
        order.AddItem(Sku.Of("ABC-001"), 2, Money.Of(99.99m, "CNY"));

        // Assert
        order.Items.Should().HaveCount(1);
    }

    [Fact]
    public void Cancel_WhenStatusShipped_ShouldThrowDomainException()
    {
        // Arrange
        var order = Order.Place(CustomerId.New(), new List<OrderItem>());
        order.Confirm();
        order.Ship();

        // Act
        var act = () => order.Cancel("客户取消");

        // Assert
        act.Should().Throw<DomainException>()
           .WithMessage("*已发货*");
    }
}
```

#### ❌ Don't

- ❌ 测试私有方法
- ❌ Mock 聚合根（应直接 new）
- ❌ 测试 EF Core（在集成测试中测）

#### 💡 Pro Tip

> DDDJNet 模板默认用 **xUnit + FluentAssertions + NSubstitute**；领域层单元测试覆盖率**目标 ≥ 90%**。

---

### 10.2 集成测试（应用层）

#### ✅ Do

- 用 **Testcontainers** 起真实数据库（Postgres / SQL Server）
- 测试**整个 Command 流程**（Handler + Repository + Validator）
- 一个测试 = 一个完整用例

```csharp
public class PlaceOrderHandlerTests : IClassFixture<PostgresContainer>
{
    [Fact]
    public async Task Handle_WithValidCommand_ShouldCreateOrder()
    {
        // Arrange
        var customer = Customer.Register("Alice", "alice@example.com");
        await _customerRepo.AddAsync(customer);
        var cmd = new PlaceOrderCommand(customer.Id, new[] { new OrderItemDto("ABC-001", 2) });

        // Act
        var result = await _handler.Handle(cmd, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        var order = await _orderRepo.GetByIdAsync(result.Value, CancellationToken.None);
        order.Should().NotBeNull();
    }
}
```

#### ❌ Don't

- ❌ Mock 仓储（应使用真实数据库 + 真实仓储）
- ❌ 单元测试里开 DI 容器（用集成测试）
- ❌ 测试间共享状态（每个测试应独立）

#### 💡 Pro Tip

> DDDJNet 模板用 **Respawn** 自动重置数据库，每个测试前清表。

---

### 10.3 端到端测试（API 层）

#### ✅ Do

- 用 **WebApplicationFactory** 启动完整应用
- 测试**真实 HTTP 请求**（含鉴权、序列化、错误处理）
- 覆盖**成功 + 失败**两条路径

```csharp
public class OrderApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Post_WithValidRequest_ShouldReturn201()
    {
        // Arrange
        var client = _factory.CreateClient();
        var cmd = new { customerId = ..., items = new[] { new { sku = "ABC-001", quantity = 2 } } };

        // Act
        var response = await client.PostAsJsonAsync("/api/orders", cmd);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
```

#### ❌ Don't

- ❌ 直接调用 Controller 方法（应走 HTTP 管道）
- ❌ 在 E2E 测试里 mock 业务逻辑（应跑全链路）

---

### 10.4 测试覆盖率目标

| 层 | 推荐覆盖率 | 工具 |
|---|---|---|
| **Domain** | ≥ 90% | coverlet + ReportGenerator |
| **Application** | ≥ 80% | 同上 |
| **Infrastructure** | ≥ 60% | 同上（仓储、Mapper） |
| **Api** | ≥ 70% | 同上 |
| **整体** | ≥ 80% | CI 强制阈值 |

---

### 10.5 命名规范

| 测试类型 | 命名格式 | 示例 |
|---|---|---|
| 单元测试 | `MethodName_StateUnderTest_ExpectedBehavior` | `AddItem_WhenStockEmpty_ShouldThrow` |
| 集成测试 | `Method_Scenario_ExpectedResult` | `Place_WithValidData_ShouldPersist` |
| E2E 测试 | `Endpoint_Scenario_ExpectedResult` | `POST_Orders_WithValidData_Returns201` |

---

## 11. 常见陷阱与反模式

### 11.1 贫血模型（Anemic Domain Model）

#### ❌ 反例

```csharp
public class Order
{
    public Guid Id { get; set; }
    public string Status { get; set; }   // public setter
    public List<OrderItem> Items { get; set; } = new();
}

// 业务逻辑在 Service
public class OrderService
{
    public void AddItem(Order order, OrderItem item)
    {
        if (order.Status != "Pending") throw new Exception("不能添加");
        order.Items.Add(item);
    }
}
```

#### ✅ 正例

```csharp
// 业务逻辑在聚合根
public class Order : AggregateRoot<OrderId>
{
    public OrderStatus Status { get; private set; }
    private readonly List<OrderItem> _items = new();

    public void AddItem(Sku sku, int quantity, Money price)
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("只有待处理订单可添加");
        // ... 业务规则
        _items.Add(new OrderItem(sku, quantity, price));
        AddDomainEvent(new OrderItemAddedDomainEvent(Id, sku));
    }
}
```

#### 💡 Pro Tip

> 检验标准：聚合根的方法数量 > 属性数量。贫血模型的"对象"只有属性没有方法。

---

### 11.2 大泥球聚合（Big Ball of Mud Aggregate）

#### ❌ 反例

```csharp
public class Order : AggregateRoot<OrderId>
{
    public Customer Customer { get; set; }     // 跨聚合
    public Payment Payment { get; set; }        // 跨聚合
    public Shipping Shipping { get; set; }      // 跨聚合
    public List<Refund> Refunds { get; set; }    // 跨聚合
    public List<Review> Reviews { get; set; }   // 跨聚合
    // 10+ 个集合
}
```

#### ✅ 正例

```csharp
public class Order : AggregateRoot<OrderId>
{
    public CustomerId CustomerId { get; private set; }   // ID 引用
    public OrderStatus Status { get; private set; }
    public Money Total { get; private set; }
    private readonly List<OrderItem> _items = new();     // 只 1 个集合
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
}
```

---

### 11.3 跨聚合直接修改

#### ❌ 反例

```csharp
// ❌ 在 Order 聚合里直接修改 Payment
public class Order : AggregateRoot<OrderId>
{
    public void MarkAsPaid()
    {
        this.Payment.Status = PaymentStatus.Completed;  // 跨聚合！
        this.Status = OrderStatus.Paid;
    }
}
```

#### ✅ 正例

```csharp
// 1) 聚合只管自己
public class Order : AggregateRoot<OrderId>
{
    public void ConfirmPayment(PaymentId paymentId)
    {
        if (Status != OrderStatus.Pending) throw new DomainException("状态错误");
        Status = OrderStatus.Paid;
        AddDomainEvent(new OrderPaymentConfirmedDomainEvent(Id, paymentId));
    }
}

// 2) Payment 服务订阅事件
public class OrderPaymentConfirmedHandler
{
    public async Task Handle(OrderPaymentConfirmedDomainEvent evt, CancellationToken ct)
    {
        var payment = await _paymentRepo.GetByIdAsync(evt.PaymentId, ct);
        payment.MarkCompleted();   // Payment 聚合内部
    }
}
```

---

### 11.4 仓储泄露（IQueryable）

#### ❌ 反例

```csharp
// ❌ 仓储返回 IQueryable
public interface IOrderRepository
{
    IQueryable<Order> Query();  // 危险！暴露 ORM
}

// Controller 自由拼接
var orders = _repo.Query()
    .Where(o => o.Status == "Pending")
    .OrderBy(o => o.CreatedAt)
    .ToList();
```

#### ✅ 正例

```csharp
// ✅ 仓储只暴露有限方法
public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetBySpecAsync(ISpecification<Order> spec, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> ListAsync(ISpecification<Order> spec, CancellationToken ct = default);
}
```

#### 💡 Pro Tip

> DDDJNet 模板在 `Repository.cs` 文件头加 `// <auto-generated />` + Architecture Test **禁止返回 IQueryable**。

---

### 11.5 异常当控制流

#### ❌ 反例

```csharp
// ❌ 用 try/catch 做业务判断
try
{
    var order = await _repo.GetByIdAsync(id);
}
catch (NotFoundException)
{
    return NotFound();
}
```

#### ✅ 正例

```csharp
// ✅ 用 Result 显式表达
public async Task<ErrorOr<OrderDto>> Handle(GetOrderByIdQuery q, CancellationToken ct)
{
    var order = await _repo.GetBySpecAsync(new OrderByIdSpec(q.OrderId), ct);
    return order is null
        ? Error.NotFound("ORDER.NOT_FOUND", "订单不存在")
        : _mapper.ToDto(order);
}
```

---

### 11.6 暴露 Entity 给前端

#### ❌ 反例

```csharp
// ❌ Controller 直接返回 Entity
[HttpGet("{id}")]
public async Task<Order> Get(Guid id) => await _repo.GetByIdAsync(id);
```

#### ✅ 正例

```csharp
// ✅ 永远返回 DTO
[HttpGet("{id}")]
public async Task<ErrorOr<OrderDto>> Get(Guid id)
{
    var order = await _repo.GetBySpecAsync(new OrderByIdSpec(OrderId.Of(id)), HttpContext.RequestAborted);
    return order is null
        ? Error.NotFound("ORDER.NOT_FOUND", "订单不存在")
        : _mapper.ToDto(order);
}
```

---

### 11.7 同进程内过度拆分（Premature Microservices）

#### ❌ 反例

```text
项目初期就拆 20 个微服务：
- OrderService
- OrderItemService
- OrderQueryService
- OrderEventService
- OrderHistoryService
- ...
```

#### ✅ 正例

```text
项目初期用模块化单体：
- DDDJNet.Orders.Domain
- DDDJNet.Orders.Application
- DDDJNet.Orders.Infrastructure
- DDDJNet.Orders.Api

等出现拆分信号时再物理拆开。
```

---

### 11.8 过早微服务化

#### 警告信号

- ❌ 3 个开发人员搞 10 个服务
- ❌ 没有 CI/CD 基础设施
- ❌ 没有可观测性平台
- ❌ 没有 DevOps 能力

#### ✅ 正确路径

```text
单体 → 模块化单体 → 微服务（仅在必要时）
```

---

## 12. 代码审查清单（50 项）

### 12.1 领域层（10 项）

- [ ] 1. 聚合根继承 `AggregateRoot<TId>`，不直接继承 `Entity`
- [ ] 2. 所有 ID 用 Vogen 强类型，无 `Guid` / `int` 裸 ID
- [ ] 3. 值对象用 `readonly record struct` 或 Vogen 生成
- [ ] 4. 公开属性用 `private set`，业务变更通过方法
- [ ] 5. 业务规则在聚合根内部，Handler / Controller 不写业务
- [ ] 6. 领域异常用 `DomainException` 基类
- [ ] 7. 状态机用 SmartEnum + `CanTransitionTo` 校验
- [ ] 8. 跨聚合用 ID 引用，无对象引用
- [ ] 9. 领域事件命名用过去时（`OrderPlaced`）
- [ ] 10. 领域层无 EF Core / ASP.NET Core 引用（用 Architecture Test 强制）

### 12.2 应用层（10 项）

- [ ] 11. Command 命名用动词 + 实体（`PlaceOrderCommand`）
- [ ] 12. Query 命名用 `Get/List` 开头（`GetOrderByIdQuery`）
- [ ] 13. 每个 Command 有对应 Validator（FluentValidation）
- [ ] 14. Handler 返回 `ErrorOr<T>`，不抛业务异常
- [ ] 15. 错误码用 `{Context}.{Aggregate}.{Error}` 命名
- [ ] 16. 集成事件和领域事件分离
- [ ] 17. Handler 接收 `CancellationToken` 参数
- [ ] 18. DTO 与 Entity 分离，Handler 内转换（Mapperly）
- [ ] 19. 集成事件走 Outbox
- [ ] 20. 跨服务调用走 `IHttpClientFactory` + Refit/Typed Client

### 12.3 基础设施层（10 项）

- [ ] 21. 仓储接口在 Domain，实现在 Infrastructure
- [ ] 22. 仓储只暴露 5 个方法（Get / List / Count / Add / Update）
- [ ] 23. 仓储不返回 `IQueryable`
- [ ] 24. 复杂查询用 Specification 表达
- [ ] 25. EF Core Query 默认 `AsNoTracking`
- [ ] 26. 避免 N+1，用 `Include` 或 `ProjectTo`
- [ ] 27. DbContext 用 `SaveChangesInterceptor` 注入审计字段
- [ ] 28. 批量操作用 `ExecuteUpdate` / `ExecuteDelete`
- [ ] 29. Outbox 实现用成熟库（MassTransit / Wolverine）
- [ ] 30. 不在 Infrastructure 写业务规则

### 12.4 表现层（10 项）

- [ ] 31. Controller / Minimal API 极薄，只做 HTTP 适配
- [ ] 32. 所有端点返回 `ErrorOr` → `ProblemDetails`
- [ ] 33. 输入校验不写在 Controller，用 Validator
- [ ] 34. 鉴权用 `[Authorize]` + Permission，不用 if-else
- [ ] 35. API 文档用 Scalar / Swashbuckle
- [ ] 36. API 路径用复数名词（`/api/orders`）
- [ ] 37. 状态码正确（200 / 201 / 204 / 400 / 404 / 409）
- [ ] 38. 不在 Controller 加载 Entity，直接返回 DTO
- [ ] 39. 全局异常中间件处理未捕获异常
- [ ] 40. CORS / Rate Limiting / Health Check 配置正确

### 12.5 性能 / 安全 / 可观测性（10 项）

- [ ] 41. 异步全链路，传递 `CancellationToken`
- [ ] 42. SQL 注入防护：EF Core 参数化 / Dapper 参数化
- [ ] 43. 敏感数据不写日志（密码、token、PII）
- [ ] 44. 所有外部 HTTP 走 `AddStandardResilienceHandler`
- [ ] 45. OpenTelemetry Traces / Metrics / Logs 全部开启
- [ ] 46. 结构化日志用 Serilog / Microsoft.Extensions.Logging
- [ ] 47. 关键业务 Span 自定义（`ActivitySource.StartActivity`）
- [ ] 48. 健康检查覆盖 DB / 缓存 / 外部 API
- [ ] 49. 配置走 `IOptions<T>` + 环境变量
- [ ] 50. 密钥走 Secret Manager（Azure Key Vault / AWS Secrets Manager），不写代码

---

## 13. 可观测性实践

### 13.1 黄金信号（Golden Signals）

Google SRE 定义的四个黄金信号：

| 信号 | 含义 | 监控指标 |
|---|---|---|
| **Latency** | 响应时间 | `http.server.duration` |
| **Traffic** | 请求量 | `http.server.requests` |
| **Errors** | 错误率 | `http.server.requests{status=5xx}` |
| **Saturation** | 资源饱和度 | `process.cpu.usage`、`dotnet.gc.heap.size` |

#### ✅ Do

```csharp
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r
        .AddService(serviceName: "OrderService", serviceVersion: "1.0.0"))
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSource("OrderService.*")
        .AddSource("MassTransit.*")   // 框架自动 Span
        .AddOtlpExporter())
    .WithMetrics(m => m
        .AddAspNetCoreInstrumentation()
        .AddRuntimeInstrumentation()
        .AddOtlpExporter());

builder.Logging.AddOpenTelemetry(l => l.AddOtlpExporter());
```

#### ❌ Don't

- ❌ 用 vendor-specific exporter（Datadog / NewRelic 强耦合）
- ❌ Span 数量无节制（每次循环创建 Span）
- ❌ Metric 标签基数无界（`userId` 当 label）

---

### 13.2 RED / USE 方法

#### RED 方法（面向服务）

| 指标 | 说明 |
|---|---|
| **Rate** | 每秒请求数 |
| **Errors** | 错误率 |
| **Duration** | 响应时间分布 |

#### USE 方法（面向资源）

| 指标 | 说明 |
|---|---|
| **Utilization** | 资源使用率（CPU / 内存） |
| **Saturation** | 资源饱和度（队列长度） |
| **Errors** | 资源错误事件 |

#### ✅ Do

- **应用层指标**用 RED：业务服务的请求速率、错误率、响应时间
- **基础设施指标**用 USE：CPU、内存、磁盘、网络的利用率
- **业务指标**：订单数、转化率、GMV（独立于 RED/USE）

#### 💡 Pro Tip

> DDDJNet 模板自动暴露 `/metrics` 端点（Prometheus 格式），并通过 OTel Collector 转发到任意后端。

---

## 14. 安全实践

### 14.1 认证（Authentication）

#### ✅ Do

- 用 **JWT Bearer** + OpenIddict / IdentityServer
- 短期 access token（5–15 分钟）+ 长期 refresh token
- 强制 HTTPS

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://identity.dddjnet.com";
        options.Audience = "orders-api";
        options.RequireHttpsMetadata = true;  // 生产强制 HTTPS
    });
```

#### ❌ Don't

- ❌ 自建认证系统（用 OpenIddict / Keycloak / Auth0）
- ❌ JWT 存敏感信息（Payload 是 Base64，可解码）
- ❌ 长期 access token（> 1 小时）

---

### 14.2 授权（Authorization）

#### ✅ Do：基于策略的授权

```csharp
// 1) 定义策略
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanCancelOrder", policy =>
        policy.RequireClaim("permission", "order:cancel"));
});

// 2) 使用
[HttpPost("{id}/cancel")]
[Authorize(Policy = "CanCancelOrder")]
public async Task<ErrorOr<Unit>> Cancel(Guid id) { ... }
```

#### ❌ Don't

- ❌ 业务代码里 `if (user.Role != "Admin") return Forbid();`（散落难维护）
- ❌ 仅检查角色不检查资源所有权（`user.Id == order.CustomerId`）

#### 💡 Pro Tip

> DDDJNet 集成 **ABP Permission** 体系，支持多租户、角色、声明、资源的细粒度授权。

---

### 14.3 输入验证

#### ✅ Do

- **白名单校验**（不接受未知字段）
- **长度 / 范围 / 格式** 用 FluentValidation
- **业务规则** 在 Handler

```csharp
public class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty().Must(x => x.Count <= 100);
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Sku).NotEmpty().MaximumLength(50);
            item.RuleFor(i => i.Quantity).GreaterThan(0).LessThanOrEqualTo(1000);
        });
    }
}
```

#### ❌ Don't

- ❌ 用黑名单（`if (!containsBadWord)`）
- ❌ 信任前端校验（前端可绕过）

---

### 14.4 SQL 注入防护

#### ✅ Do

- **EF Core** 自动参数化（首选）
- **Dapper** 用 `DynamicParameters` 或匿名对象参数

```csharp
// ✅ EF Core：自动参数化
var orders = await _db.Orders
    .Where(o => o.CustomerId == customerId)   // 参数化
    .ToListAsync(ct);

// ✅ Dapper：参数化
var orders = await _connection.QueryAsync<Order>(
    "SELECT * FROM orders WHERE customer_id = @CustomerId",
    new { CustomerId = customerId });
```

#### ❌ Don't

- ❌ 字符串拼接 SQL
- ❌ `FromSqlRaw($"...{userInput}...")` （用 `FromSqlInterpolated` 替代）

```csharp
// ❌ 反例：字符串拼接 = SQL 注入
var sql = $"SELECT * FROM orders WHERE customer_id = '{customerId}'";
```

---

## 16. 多租户实施清单

> 一份可直接落地的多租户改造 checklist —— 复制就能用。

### 16.1 改造范围

| # | 任务 | 工时 | 验收 |
|---|------|------|------|
| 1 | 实体加 `IMultiTenant` + `TenantId` | 2h | 架构测试通过 |
| 2 | `ITenantContext` + `AsyncLocalTenantContext` | 1h | 单元测试 |
| 3 | `HeaderTenantResolver` + 中间件 | 1h | Header 解析 |
| 4 | EF Core 全局 QueryFilter | 1h | 跨租户查询为空 |
| 5 | `TenantSaveChangesInterceptor` | 1h | Add 时自动注入 |
| 6 | 缓存 Key 加 `t:{tenant}` 前缀 | 0.5h | 不跨租户 |
| 7 | Outbox 消息带 `TenantId` | 0.5h | 已有 |
| 8 | 架构测试（强制加 TenantId） | 1h | 编译失败 |
| **合计** | | **8h** | |

### 16.2 Do / Don't

#### ✅ Do

```csharp
// 1) 实体
public class Order : AggregateRoot<OrderId>, IMultiTenant
{
    public string TenantId { get; set; } = default!;
}

// 2) 全局过滤
foreach (var e in b.Model.GetEntityTypes()
    .Where(t => typeof(IMultiTenant).IsAssignableFrom(t.ClrType)))
{
    e.AddQueryFilter<IMultiTenant>(x => x.TenantId == _tenantContext.CurrentTenantId);
}

// 3) 缓存 Key
await cache.GetOrCreateAsync(
    $"t:{tenantId}:order:{orderId}",
    async ct => await db.Orders.FindAsync(orderId, ct));
```

#### ❌ Don't

```csharp
// ❌ 在 Repository 里手动加 Where
public async Task<Order?> GetByIdAsync(Guid id)
    => await db.Orders.Where(o => o.TenantId == _tenant.Current).FirstOrDefaultAsync();
// 容易漏! 用全局过滤

// ❌ 用 IgnoreQueryFilters 不打日志
var orders = await db.Orders.IgnoreQueryFilters().ToListAsync();
// 必须: if (audit.IsAdmin) log("Cross-tenant query by " + user.Id);

// ❌ 缓存 Key 不带租户
await cache.GetOrCreateAsync($"user:{userId}", ...);
// 跨租户数据泄露!
```

### 16.3 端到端测试

```csharp
[Fact]
public async Task Tenant_A_cannot_see_Tenant_B_data()
{
    // Given
    await CreateOrder(tenant: "A");
    await CreateOrder(tenant: "B");

    // When
    using (tenantContext.UseTenant("A"))
    {
        var orders = await repo.ListAsync();

        // Then
        Assert.All(orders, o => Assert.Equal("A", o.TenantId));
    }
}
```

---

## 17. HybridCache 接入步骤

> 5 步把现有的 `IMemoryCache` 升级到 `HybridCache`。

### 17.1 Step-by-Step

**Step 1: 安装包**

```xml
<PackageReference Include="Microsoft.Extensions.Caching.Hybrid" Version="9.0.0" />
<PackageReference Include="Microsoft.Extensions.Caching.StackExchangeRedis" Version="9.0.0" />
```

**Step 2: 注册**

```csharp
builder.Services.AddHybridCache(opt =>
{
    opt.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromSeconds(30),
    };
});
builder.Services.AddStackExchangeRedisCache(o =>
    o.Configuration = builder.Configuration.GetConnectionString("Redis"));
```

**Step 3: 改造现有代码**

```csharp
// ❌ 之前
public async Task<OrderDto> GetOrderAsync(Guid id, CancellationToken ct)
{
    var key = $"order:{id}";
    if (_cache.TryGetValue(key, out OrderDto cached)) return cached;
    var dto = await db.Orders.ProjectToDto().FirstAsync(...);
    _cache.Set(key, dto, TimeSpan.FromMinutes(5));
    return dto;
}

// ✅ 之后
public async Task<OrderDto> GetOrderAsync(Guid id, CancellationToken ct)
{
    return await _cache.GetOrCreateAsync(
        $"order:{id}",
        async token => await db.Orders.ProjectToDto().FirstAsync(token),
        new() { Expiration = TimeSpan.FromMinutes(5) },
        tags: new[] { "orders" },
        cancellationToken: ct);
}
```

**Step 4: 主动失效**

```csharp
// 业务变更时
public async Task UpdateOrderAsync(Guid id, UpdateOrderRequest req, CancellationToken ct)
{
    var order = await db.Orders.FindAsync(id, ct);
    order.Update(req);
    await db.SaveChangesAsync(ct);
    
    // 1) 失效具体 key
    await _cache.RemoveAsync($"order:{id}", ct);
    // 2) 失效 tag
    await _cache.RemoveByTagAsync("orders", ct);
}
```

**Step 5: 监控**

```csharp
// 已经内置
public static readonly Meter Meter = new("DDDJNet.Cache");
public static readonly Counter<long> Hit = Meter.CreateCounter<long>("cache_hit_total");
public static readonly Counter<long> Miss = Meter.CreateCounter<long>("cache_miss_total");
```

### 17.2 性能验收

| 指标 | 目标 |
|------|------|
| L1 命中率 | ≥ 80% |
| 端到端 P99 延迟 | ≤ 5ms（L1）/ 50ms（L2）|
| 缓存雪崩 | 0（自动防） |
| 跨租户泄露 | 0（架构测试保证） |

---

## 18. Outbox 调试技巧

> Outbox 出问题最让人头疼。**这 7 个技巧**能解决 90% 的工单。

### 18.1 7 大调试场景

#### ① 消息积压

```sql
-- 1) 查积压
SELECT COUNT(*), MIN(created_on) AS oldest
FROM outbox_messages
WHERE processed_on IS NULL;

-- 2) 查最近 10 条
SELECT id, event_type, retry_count, error, created_on
FROM outbox_messages
WHERE processed_on IS NULL
ORDER BY created_on LIMIT 10;
```

#### ② 消息全部失败

```sql
-- 查错误分布
SELECT error, COUNT(*)
FROM outbox_messages
WHERE processed_on IS NULL AND error IS NOT NULL
GROUP BY error
ORDER BY 2 DESC
LIMIT 5;
```

#### ③ 死信堆积

```sql
-- 查死信
SELECT event_type, COUNT(*), MAX(dead_lettered_on)
FROM outbox_dead_letters
WHERE dead_lettered_on > now() - interval '1 day'
GROUP BY event_type;
```

#### ④ 重复消费

```sql
-- 查 Inbox 是否有重复的 message_id + consumer_type
SELECT message_id, consumer_type, COUNT(*)
FROM inbox_messages
GROUP BY 1, 2
HAVING COUNT(*) > 1;
```

#### ⑤ 链路追踪（已知 CorrelationId）

```bash
# 在 Grafana Tempo / Jaeger 中查
trace_id = "abc-123-def-456"
# 整条 OutboxProcessor → MQ → Consumer 链路一目了然
```

#### ⑥ 强制重放

```csharp
// 1) 重放某条死信
POST /admin/dead-letters/{id}/replay

// 2) 重放一类失败消息
UPDATE outbox_messages
SET processed_on = NULL, retry_count = 0
WHERE event_type = 'OrderPlacedIntegrationEvent'
  AND error LIKE '%timeout%';
```

#### ⑦ 暂停 OutboxProcessor

```bash
# 紧急情况下停止
kubectl scale deployment ordering-api --replicas=0

# 修好后再恢复
kubectl scale deployment ordering-api --replicas=3
```

### 18.2 调试 SQL 一键脚本

```sql
-- 整体健康度
SELECT
    (SELECT COUNT(*) FROM outbox_messages WHERE processed_on IS NULL) AS pending,
    (SELECT COUNT(*) FROM outbox_messages WHERE processed_on IS NOT NULL) AS done,
    (SELECT COUNT(*) FROM outbox_dead_letters) AS dead_letter,
    (SELECT COUNT(*) FROM inbox_messages) AS inbox_total;
```

---

## 19. Trace 链路串联

> 分布式系统调试的第一性原理：**把 Trace 串起来**。

### 19.1 自动注入 CorrelationId

DDDJNet 已经把 `Activity.Current?.TraceId` 注入到 Outbox 消息中：

```csharp
// DomainEventDispatchInterceptor.cs
outbox.Add(OutboxMessage.FromEvent(
    integrationEvent, json,
    correlationId: Activity.Current?.TraceId.ToString(),
    causationId: de.CausationId));
```

### 19.2 消费端自动恢复上下文

```csharp
public class OrderPlacedConsumer : IConsumer<OrderPlacedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<OrderPlacedIntegrationEvent> ctx)
    {
        // ⭐ 自动从 MQ 头恢复 Trace
        using var activity = DDDJNetTelemetry.ActivitySource.StartActivity(
            "consume.order_placed",
            ActivityKind.Consumer,
            parentId: ctx.Headers.Get<string>("traceparent"));
        
        activity?.SetTag("order.id", ctx.Message.OrderId);
        
        await inventory.DecrementStockAsync(ctx.Message.OrderId, ctx.CancellationToken);
    }
}
```

### 19.3 端到端 Trace 效果

在 Grafana Tempo 中：

```
HTTP POST /api/v1/orders (trace_id=abc123)
  ├─ CreateOrderHandler
  │   ├─ SaveChanges (SQL: INSERT order)
  │   └─ SaveChanges (SQL: INSERT outbox_message)
  │
  └─ [Async, 5s later]
      └─ OutboxProcessor
          └─ Publish to RabbitMQ
              └─ OrderPlacedConsumer (trace_id=abc123 ← 自动继承)
                  └─ SaveChanges (SQL: INSERT inbox_message)
                  └─ DecrementStock (SQL: UPDATE inventory)
```

---

## 20. 性能优化清单

> 100 条性能 checklist, 复制就能用。

### 20.1 数据库（25 条）

#### 索引

- [ ] 主键用 `UUIDv7`（避免 B-Tree Page Split）
- [ ] 外键加索引
- [ ] 多租户字段加复合索引 `(tenant_id, created_on DESC)`
- [ ] 软删除字段加 partial index（`WHERE deleted_on IS NULL`）
- [ ] 高频查询加 covering index

#### 查询

- [ ] 列表查询用 `ProjectToDto` 投影，不用 `Include`
- [ ] 只读查询加 `AsNoTrackingWithIdentityResolution()`
- [ ] 分页用 Keyset 而非 OFFSET（`WHERE id > ? ORDER BY id LIMIT ?`）
- [ ] 大数据用 `IAsyncEnumerable<T>` 流式返回
- [ ] `Where` + `Select` 提前做（不返回完整实体）
- [ ] 批量操作 `ExecuteUpdate` / `ExecuteDelete`（EF Core 7+）
- [ ] `String.Contains` 改 `EF.Functions.ILike`（PG）或 `Contains` + 参数

#### 写入

- [ ] SaveChanges 批处理（默认开 1 条 → 改 100 条批）
- [ ] 关闭自动 `DetectChanges`
- [ ] 关闭 `AutoTransaction`（单条 insert 不需要事务）
- [ ] 用 Bulk Insert 库（`EFCore.BulkExtensions`）灌数据
- [ ] JSON 列部分更新（PG `jsonb_set`）

#### 事务

- [ ] 事务尽量短（< 100ms）
- [ ] 避免事务中调用外部 HTTP
- [ ] 嵌套事务用 `TransactionScope`
- [ ] 死锁时用 retry

#### 架构

- [ ] 读写分离（写主库，读从库）
- [ ] 热点数据加 Redis 缓存
- [ ] 大表分区（按 tenant_id 或时间）
- [ ] Compiled Model（启动时编译 EF Model）
- [ ] 监控慢查询（`pg_stat_statements`）

### 20.2 缓存（15 条）

- [ ] 选 `HybridCache` 而非 `IMemoryCache`
- [ ] L1 TTL 短（30s~2min），L2 TTL 长（5~30min）
- [ ] Cache Key 必带 `t:{tenantId}` 前缀
- [ ] 业务变更时主动失效
- [ ] 用 Tag 失效而非单 key
- [ ] 不缓存大对象（> 1MB）
- [ ] 缓存可序列化对象（避免 EF Entity）
- [ ] 监控 `cache_hit_total` / `cache_miss_total`
- [ ] 雪崩演练：手动清空缓存观察系统
- [ ] 穿透防护：负缓存（null 也缓存 5s）
- [ ] 不用缓存用户密码
- [ ] 不缓存敏感数据（身份证 / 卡号）
- [ ] OutputCache 用于公共 GET 端点
- [ ] 分布式锁用 Redis `SET NX EX`
- [ ] 不要缓存"已经很快"的

### 20.3 HTTP（15 条）

- [ ] 启用 HTTP/2 + HTTP/3
- [ ] 启用 Brotli 压缩
- [ ] 启用 Response Caching
- [ ] Kestrel 限流 `MaxConcurrentConnections`
- [ ] 静态资源走 CDN
- [ ] API Key 不进 URL
- [ ] 用 `HttpClientFactory` 而非 `new HttpClient()`
- [ ] HttpClient 加 `AddStandardResilienceHandler`（Polly v8）
- [ ] 分页 size 上限 ≤ 100
- [ ] Request body 大小限制
- [ ] 启用 Gzip 中间件
- [ ] 监控 `http_request_duration_seconds`
- [ ] 用 `IAsyncEnumerable<T>` 流式返回大集合
- [ ] Swagger/Scalar 限流
- [ ] API 版本带 Sunset Header

### 20.4 .NET 运行时（15 条）

- [ ] 启用 ReadyToRun（R2R）
- [ ] 启用 Tiered Compilation
- [ ] Server GC（默认）
- [ ] 容器内 `DOTNET_gcHeapHardLimit = 容器内存 × 0.75`
- [ ] 静态 lambda（避免闭包）
- [ ] `Span<T>` / `ArrayPool<T>`
- [ ] `ConfigureAwait(false)`（库代码）
- [ ] `System.Threading.Lock`（.NET 9+）
- [ ] `Task.WhenAll` 并行 IO
- [ ] 异步全链路
- [ ] 不 `.Result` / `.Wait()`
- [ ] `CancellationToken` 透传
- [ ] AOT 兼容：避免反射
- [ ] 源生成：`System.Text.Json` / Mapperly
- [ ] 监控 GC、ThreadPool

### 20.5 监控告警（10 条）

- [ ] 关键指标 P50/P95/P99 仪表盘
- [ ] 慢查询自动记录
- [ ] 缓存命中率仪表盘
- [ ] Outbox 积压告警
- [ ] 死信告警
- [ ] 限流触发告警
- [ ] 异常率 > 1% 告警
- [ ] 资源使用（CPU / Mem / Disk）
- [ ] 业务关键指标（订单量、支付成功率）
- [ ] On-call 排班

### 20.6 架构（10 条）

- [ ] CQRS 读库独立
- [ ] 事件驱动解耦
- [ ] Saga 处理长事务
- [ ] Outbox + Inbox 必做
- [ ] 幂等设计（所有写操作支持 Idempotency-Key）
- [ ] 不跨服务事务
- [ ] 不跨服务 JOIN
- [ ] 服务无状态
- [ ] 配置外置
- [ ] 12-Factor App

### 20.7 性能基线（10 条）

- [ ] BenchmarkDotNet 单元基准
- [ ] NBomber / k6 负载测试
- [ ] CI 中跟踪性能回归
- [ ] 容量评估（PV/UV/峰值 QPS）
- [ ] 压测目标：1.5x 当前峰值
- [ ] 慢启动检测（cold start < 1s）
- [ ] 内存基线
- [ ] 依赖审计（NuGet 漏洞）
- [ ] AOT 兼容性测试
- [ ] 定期 Review 优化项

---

## 21. 安全审计清单

> 50 条安全检查项,直接复制到 CI 流水线。

### 21.1 认证 / 授权（10 条）

- [ ] 所有端点都 `RequireAuthorization()`（除显式 AllowAnonymous）
- [ ] JWT 验证 5 件事全部启用
- [ ] 密码用 BCrypt（cost ≥ 12）
- [ ] Refresh Token Rotation
- [ ] MFA 支持（TOTP / WebAuthn）
- [ ] 失败登录限流（5 次/分）
- [ ] Token TTL ≤ 15 分钟
- [ ] 服务间用 mTLS 或自签 JWT
- [ ] 集中 RBAC / ABAC
- [ ] 审计日志：who/when/what/where

### 21.2 输入验证（10 条）

- [ ] 所有 DTO FluentValidation
- [ ] SQL 全部参数化
- [ ] JSON 反序列化限制大小（10MB）
- [ ] 文件上传限制类型 + 大小
- [ ] URL / Redirect 域名白名单
- [ ] HTML 输出编码（防 XSS）
- [ ] Header 防 CRLF 注入
- [ ] JSON 字段白名单
- [ ] 文件上传存对象存储 + 病毒扫描
- [ ] Content-Type 验证

### 21.3 数据保护（10 条）

- [ ] HTTPS 全站 + HSTS
- [ ] 敏感字段加密（AES-GCM）
- [ ] 日志脱敏（密码 / 身份证 / 卡号）
- [ ] 备份加密
- [ ] GDPR / 个保法合规
- [ ] 硬删除不留临时文件
- [ ] DB 连接 SSL
- [ ] API Key 不进 URL
- [ ] Secret 轮转
- [ ] 数据分类（公开 / 内部 / 机密）

### 21.4 基础设施（10 条）

- [ ] 容器非 root
- [ ] Distroless 镜像
- [ ] 镜像扫描（Trivy）CRITICAL = 0
- [ ] Pod Security Standards = `restricted`
- [ ] Network Policy
- [ ] mTLS 服务间
- [ ] WAF / DDoS 防护
- [ ] Vault / KMS
- [ ] 镜像签名（cosign）
- [ ] SLSA L3

### 21.5 监控响应（10 条）

- [ ] SIEM 集中日志
- [ ] 异常登录告警
- [ ] 4xx/5xx 告警
- [ ] Outbox 死信告警
- [ ] 限流告警
- [ ] 资源异常告警
- [ ] 渗透测试（半年 1 次）
- [ ] 事件响应 Runbook
- [ ] 备份恢复演练（季度）
- [ ] 安全培训（季度）

---

## 16. 部署与运维

### 15.1 12-Factor App 原则

| 因素 | 实践 |
|---|---|
| **代码库** | 一份代码库，多次部署（Git） |
| **依赖** | 显式声明（`<PackageReference>`、`dotnet list package`） |
| **配置** | 配置外置（环境变量 / Key Vault），不写代码 |
| **后端服务** | 数据库 / 缓存 / 消息总线视为可插拔资源 |
| **构建 / 发布 / 运行** | 严格分离（CI / CD） |
| **进程** | 无状态进程，状态外置（Redis / DB） |
| **端口绑定** | 自包含端口（`ASPNETCORE_URLS`） |
| **并发** | 水平扩展（无状态） |
| **可处置性** | 快速启动 + 优雅关闭 |
| **开发 / 生产等价** | 同一镜像、同一配置流程 |
| **日志** | 标准输出（stdout / stderr） |
| **管理进程** | 一次性任务也走容器 / 进程 |

---

### 15.2 配置外置

#### ✅ Do

```csharp
// 1) appsettings.json（默认配置）
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Database=orders;..."
  },
  "RabbitMQ": {
    "HostName": "localhost"
  }
}

// 2) appsettings.Production.json（生产覆盖）
{
  "ConnectionStrings": {
    "Default": "#{Vault:ProdConnectionString}#"   // 占位符
  }
}

// 3) 环境变量（最高优先级）
//   ConnectionStrings__Default=Host=prod.db;Database=orders;...
```

```csharp
// 4) 强类型配置
public class RabbitMqOptions
{
    public string HostName { get; set; }
    public int Port { get; set; } = 5672;
    public string Username { get; set; }
    public string Password { get; set; }
}

builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection("RabbitMQ"));
```

#### ❌ Don't

- ❌ 配置写死在代码里（`new Uri("https://prod.api.com")`）
- ❌ 把 `.appsettings.Production.json` 提交到 Git
- ❌ 同一份配置多个环境共用

---

### 15.3 密钥管理

#### ✅ Do

- **开发环境**：用 `.NET User Secrets`（`dotnet user-secrets`）
- **生产环境**：用 **Azure Key Vault / AWS Secrets Manager / HashiCorp Vault**
- 通过环境变量注入，不要写在 `appsettings.json`

```csharp
// 1) Program.cs 注入 Azure Key Vault
builder.Configuration.AddAzureKeyVault(
    new Uri("https://dddjnet.vault.azure.net/"),
    new DefaultAzureCredential());

// 2) 使用
public class PaymentService(IOptions<StripeOptions> options)
{
    public async Task ChargeAsync(Money amount)
    {
        var stripeKey = options.Value.ApiKey;  // 来自 Key Vault
        // ...
    }
}
```

#### ❌ Don't

- ❌ 密钥写代码（`var apiKey = "sk_live_..."`）
- ❌ 密钥提交到 Git（即使私有仓库也不安全）
- ❌ 用明文环境变量传密钥（应用层日志可能泄露）

#### 💡 Pro Tip

> DDDJNet 模板自动配置：**开发用 User Secrets，CI 用环境变量，生产用 Key Vault**。CI 中 `dotnet user-secrets` 不存在时自动降级。

---

### 15.4 容器化部署

#### ✅ Do

```dockerfile
# 多阶段构建
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/DDDJNet.Orders.Api/DDDJNet.Orders.Api.csproj", "src/DDDJNet.Orders.Api/"]
RUN dotnet restore "src/DDDJNet.Orders.Api/DDDJNet.Orders.Api.csproj"
COPY . .
RUN dotnet publish "src/DDDJNet.Orders.Api/DDDJNet.Orders.Api.csproj" \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "DDDJNet.Orders.Api.dll"]
```

#### ❌ Don't

- ❌ 单阶段构建（镜像 > 1GB）
- ❌ 用 `latest` 标签（生产必须锁版本）
- ❌ 容器以 root 运行（必须用 `USER app`）

---

### 15.5 健康检查

#### ✅ Do

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<OrdersDbContext>("db")
    .AddRedis("cache")
    .AddRabbitMQ("messaging")
    .AddUrlGroup(new Uri("https://payments.svc/health"), "payments");

// 端点
app.MapHealthChecks("/health/live");   // 进程存活
app.MapHealthChecks("/health/ready");  // 依赖就绪
```

#### ❌ Don't

- ❌ 只检查 `200 OK`（不能反映依赖健康）
- ❌ 健康检查触发副作用（数据库写操作）

---

### 15.6 优雅关闭

#### ✅ Do

- 实现 `IHostedService` 时正确处理 `stoppingToken`
- K8s `terminationGracePeriodSeconds: 30` + 应用处理 SIGTERM
- 完成正在进行的请求后再退出

```csharp
public class OrderProcessorService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // 优雅退出
                break;
            }
        }
    }
}
```

#### ❌ Don't

- ❌ 收到 SIGTERM 立即 `Environment.Exit(0)`（丢失正在处理的请求）
- ❌ 不处理 `CancellationToken`（无法响应关闭信号）

---

### 15.7 持续部署（CI/CD）

#### ✅ Do：推荐的 Pipeline 阶段

```text
1. Build          → dotnet build -c Release
2. Test           → dotnet test + 覆盖率门禁
3. Architecture   → NetArchTest 依赖方向检查
4. Security       → 漏洞扫描（NuGet Audit / Trivy）
5. Package        → docker build + 推镜像
6. Deploy (Dev)   → 自动部署到开发环境
7. Integration    → 跑 E2E 测试
8. Deploy (Prod)  → 蓝绿 / 金丝雀发布
```

#### 💡 Pro Tip

> DDDJNet 模板自带 **GitHub Actions / Azure Pipelines** 完整 Pipeline YAML，开箱即用。

---

## 附录 A：决策速查卡

| 场景 | 推荐 | 不推荐 |
|---|---|---|
| 强类型 ID | **Vogen** | `record struct` 手写 |
| 值对象 | **`readonly record struct`** | `class` + 手动 Equals |
| 智能枚举 | **Ardalis.SmartEnum** | 原生 `enum` + 扩展方法 |
| Specification | **ardalis/Specification** | 仓储方法爆炸 |
| 命令总线 | **Wolverine**（首选）/ MassTransit | MediatR v13+（商业） |
| Outbox | **Wolverine EF Outbox** / MassTransit EF Outbox | 自研 |
| Saga | **Wolverine** / MassTransit State Machine | 手写状态机 |
| CQRS 读库 | **独立 PostgreSQL + 投影** | 与写库共享 |
| Result | **ErrorOr**（业务）/ 异常（基础设施） | 全项目统一 Result |
| 对象映射 | **Mapperly** | AutoMapper v15+（商业） |
| 验证 | **FluentValidation 12** | DataAnnotations |
| ID 生成 | **Guid.CreateVersion7()** (.NET 9) | `Guid.NewGuid()`（v4） |
| 缓存 | **HybridCache**（.NET 9+） | 仅 MemoryCache |
| 弹性 | **Polly v8 AddStandardResilienceHandler** | 手写 retry |
| 可观测 | **OTel + OTLP + Collector** | Vendor SDK |
| HTTP 客户端 | **Typed Client / Refit** | `new HttpClient()` |

---

## 附录 B：参考资源

### B.1 官方文档

- [.NET Aspire](https://learn.microsoft.com/dotnet/aspire/)
- [Wolverine](https://wolverinefx.io)
- [Marten](https://martendb.io)
- [Mapperly](https://mapperly.riok.app)
- [FluentValidation](https://docs.fluentvalidation.net)
- [Vogen](https://stevedunn.github.io/Vogen/)
- [ErrorOr](https://github.com/amantinband/error-or)
- [Polly v8](https://www.pollydocs.org)
- [OpenTelemetry .NET](https://opentelemetry.io/docs/languages/dotnet/)

### B.2 推荐书籍

- Eric Evans《领域驱动设计》
- Vaughn Vernon《实现领域驱动设计》
- Vaughn Vernon《领域驱动设计精粹》
- Robert C. Martin《架构整洁之道》
- Sam Newman《微服务设计》

### B.3 社区

- DDD China 社区
- .NET Conf China
- GitHub Discussions（各框架官方）

---

> **文档结束**。本指南会随 DDDJNet 版本迭代持续更新，最新版本请访问 `https://github.com/dddjnet/docs`。  
> **反馈**：如有改进建议，请提交 Issue 或 PR。
