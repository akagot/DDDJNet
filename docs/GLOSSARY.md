<div align="center">

# 📖 GLOSSARY.md

# DDDJNet 术语表

**DDD · 微服务 · .NET 概念速查 · 200+ 条**

</div>

> 本术语表收录 DDDJNet 项目里出现的**所有重要术语**。每个词条包含:
> - ✅ 简短定义
> - ✅ 在 DDDJNet 里的体现
> - ✅ 代码示例(指向项目里实际文件)
> - ✅ 相关词条链接
>
> 遇到不懂的术语,先 `Ctrl + F` 搜一下这里。

---

## 📑 目录

- [🧠 A. DDD 核心概念](#-a-ddd-核心概念)
- [🏛️ B. 架构模式](#️-b-架构模式)
- [🚀 C. 微服务 & 分布式](#-c-微服务--分布式)
- [💻 D. .NET & C# 术语](#-d-net--c-术语)
- [🛢️ E. 持久化 & 数据库](#️-e-持久化--数据库)
- [🔐 F. 安全 & 鉴权](#-f-安全--鉴权)
- [🧪 G. 测试术语](#-g-测试术语)
- [🛠️ H. DevOps & 工具链](#-h-devops--工具链)
- [🧰 I. DDDJNet 专属术语](#-i-dddjnet-专属术语)
- [📚 J. 推荐阅读](#-j-推荐阅读)

---

## 🧠 A. DDD 核心概念

### Aggregate(聚合)

**定义**:一组相关对象的集合,作为一个**整体**被外界访问。

**DDDJNet 体现**:每个 BC 都有 1 ~ N 个聚合(如 `Order` 聚合包含 `OrderLine`、包含 `Address`)。

**反例**:
```csharp
// ❌ 错:Order 和 OrderLine 都是聚合根
public class Order : AggregateRoot<OrderId> { }
public class OrderLine : AggregateRoot<OrderLineId> { } // 错!OrderLine 应该是 Entity

// ✅ 对:Order 是聚合根,OrderLine 是 Entity
public class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderLine> _lines = new();
    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
}
public class OrderLine : Entity<OrderLineId> { } // 用 Entity 基类
```

**相关词条**:[Aggregate Root](#aggregate-root-聚合根)、[Entity](#entity-实体)、[Value Object](#value-object-值对象)

---

### Aggregate Root(聚合根)

**定义**:聚合的"入口"对象,**所有外部访问必须经过聚合根**,以保证业务不变量。

**DDDJNet 体现**:继承 `AggregateRoot<TId>` 基类。`Order`、`Payment`、`Customer` 都是聚合根。

**代码示例**:
```csharp
public class Order : AggregateRoot<OrderId>  // 聚合根
{
    private readonly List<OrderLine> _lines = new();  // 私有集合,外部不能直接改
    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();  // 只读暴露

    public Result AddLine(OrderLine line)  // 业务方法改聚合
    {
        if (Status != OrderStatus.Draft)
            return Error.Conflict("order.cannot_modify", "已下单的订单不能再加明细。");
        _lines.Add(line);
        return Result.Success();
    }
}
```

**相关词条**:[Aggregate](#aggregate-聚合)、[Invariant](#invariant-不变量)、[Domain Event](#domain-event-领域事件)

---

### Anemic Domain Model(贫血模型)

**定义**:对象**只有数据、没有行为**的"反模式"。看起来是"类",其实是数据袋。

**DDDJNet 体现**:**严格禁止**!所有业务逻辑必须在聚合根里。

**反例**:
```csharp
// ❌ 错:贫血模型
public class Order
{
    public OrderStatus Status { get; set; }  // public set!
    public List<OrderLine> Lines { get; set; } = new();  // 公开可变
}
// 然后在 Service 里改
public class OrderService
{
    public void Pay(Order order)  // 业务逻辑漂在 Service
    {
        order.Status = OrderStatus.Paid;  // 任何地方都能改!
    }
}
```

**正例**:
```csharp
// ✅ 对:充血模型
public class Order : AggregateRoot<OrderId>
{
    public OrderStatus Status { get; private set; }  // private set
    public Result Pay(IDateTimeProvider clock)  // 业务方法
    {
        if (!Status.CanTransitionTo(OrderStatus.Paid))
            return Error.Conflict(...);
        Status = OrderStatus.Paid;
        return Result.Success();
    }
}
```

**相关词条**:[Rich Domain Model](#rich-domain-model-充血模型)、[Domain Service](#domain-service-领域服务)

---

### Anti-Corruption Layer(防腐层,ACL)

**定义**:一个**翻译层**,把外部系统的数据模型/接口,翻译成自己的领域模型。保护你的领域不被外部污染。

**DDDJNet 体现**:在 `Infrastructure/ExternalServices/` 下放 ACL 适配器。

**代码示例**:
```csharp
// 外部系统:某支付网关的"丑陋"DTO
public record ExternalPaymentDto(string txn_id, int amt, string cur, string st);

// ACL 翻译器:把外部 DTO 翻译成我们的领域事件
public class PaymentGatewayAcl(IPaymentRepository payments, ILogger<PaymentGatewayAcl> log)
{
    public async Task HandleWebhookAsync(ExternalPaymentDto dto, CancellationToken ct)
    {
        var payment = await payments.GetByTransactionIdAsync(TransactionId.Of(dto.txn_id), ct);
        if (payment is null)
        {
            log.LogWarning("收到未知交易的 Webhook: {TxnId}", dto.txn_id);
            return;
        }

        // 翻译:外部 status string → 我们的 PaymentStatus
        var result = dto.st switch
        {
            "SUCCESS" => payment.Capture(clock),
            "FAILED"  => payment.Fail(dto.amt.ToString(), clock),
            _         => Result.Failure(...)
        };
        await payments.UnitOfWork.SaveChangesAsync(ct);
    }
}
```

**相关词条**:[Bounded Context](#bounded-context-限界上下文)、[Strategic Design](#strategic-design-战略设计)

---

### Bounded Context(限界上下文)

**定义**:**一个有清晰边界的领域模型**。每个上下文内部有自己的通用语言(Ubiquitous Language),上下文之间通过**集成事件/接口**通信。

**DDDJNet 体现**:一个 BC = 一个文件夹 = 一组聚合 + 应用 + 端点。当前 DDDJNet 有 5 个 BC:
- `Ordering`(订单)
- `Inventory`(库存)
- `Coupon`(优惠券)
- `Payment`(支付)
- `Customer`(客户)

**目录示例**:
```
src/DDDJNet.Domain/
├── Ordering/          ← Bounded Context 1
│   ├── Orders/        ← 聚合
│   │   ├── Order.cs
│   │   ├── OrderLine.cs
│   │   └── Events/
│   ├── Customers/
│   └── Products/
├── Inventory/         ← Bounded Context 2
│   └── Items/
├── Coupon/            ← Bounded Context 3
└── Payment/           ← Bounded Context 4
```

**相关词条**:[Context Map](#context-map-上下文映射)、[Ubiquitous Language](#ubiquitous-language-统一语言)

---

### Context Map(上下文映射)

**定义**:描述**多个 Bounded Context 之间**的关系(谁依赖谁、上下游、集成方式)。

**DDDJNet 体现**:当前是**隐式**的(项目结构),v1.1 计划显式画到文档。

**常见关系**:
| 关系 | 含义 | DDDJNet 例子 |
|------|------|-------------|
| **Partnership** | 协同演进 | Ordering ↔ Inventory |
| **Customer-Supplier** | 上游服务下游 | Customer → Order(下游) |
| **Conformist** | 下游完全跟随上游 | 集成外部支付 API |
| **Anti-Corruption Layer** | 翻译层 | PaymentGatewayAcl |
| **Shared Kernel** | 共享内核 | `Shared.Common` 库 |
| **Open Host Service** | 公开 API | Gateway 暴露给外部 |

**相关词条**:[Bounded Context](#bounded-context-限界上下文)、[ACL](#anti-corruption-layer防腐层acl)

---

### CQRS(Command Query Responsibility Segregation)

**定义**:**命令查询职责分离**。写操作(Command)走一边,读操作(Query)走另一边,可以独立优化。

**DDDJNet 体现**:
- **Command**:`CreatePaymentCommand` / `CapturePaymentCommand` —— 走 MediatR + 领域
- **Query**:`GetPaymentByIdQuery` / `ListPaymentsQuery` —— 走 MediatR + 仓储(或读模型)

**代码示例**:
```csharp
// Command(写)
public sealed record CreatePaymentCommand(...) : IRequest<Result<PaymentDto>>;
public sealed class CreatePaymentHandler(IPaymentRepository repo) : IRequestHandler<CreatePaymentCommand, Result<PaymentDto>>;

// Query(读)
public sealed record GetPaymentByIdQuery(Guid Id) : IRequest<Result<PaymentDto>>;
public sealed class GetPaymentByIdHandler(IPaymentRepository repo) : IRequestHandler<GetPaymentByIdQuery, Result<PaymentDto>>;
```

**优势**:
- 读写可以**独立扩展**(读库用只读副本、Elasticsearch 投影)
- 读模型可以**完全定制**(列表查询可能需要 JOIN 5 张表,但列表 DTO 不用那么复杂)
- 写模型**专注业务不变量**

**相关词条**:[Event Sourcing](#event-sourcing-事件溯源)、[Read Model](#read-model-读模型)

---

### Domain Event(领域事件)

**定义**:**业务上发生的重要事情**。用过去时命名(`OrderPlacedEvent`、`PaymentAuthorizedEvent`)。

**DDDJNet 体现**:实现 `IDomainEvent`(进程内,MediatR 派发)或 `IntegrationEvent`(跨 BC,Outbox 派发)。

**代码示例**:
```csharp
// 领域事件(进程内)
public sealed record OrderPlacedEvent(Guid OrderId, Guid CustomerId, decimal Amount) : DomainEvent;

// 集成事件(跨 BC,入 Outbox)
public sealed record OrderPlacedIntegrationEvent(Guid OrderId, Guid CustomerId, decimal Amount) : IntegrationEvent;

// 聚合根发布事件
public class Order : AggregateRoot<OrderId>
{
    public Result Place(IDateTimeProvider clock)
    {
        // ... 业务校验
        RaiseDomainEvent(new OrderPlacedEvent(Id.Value, CustomerId.Value, TotalAmount.Amount));
        return Result.Success();
    }
}
```

**相关词条**:[Integration Event](#integration-event-集成事件)、[Outbox](#outbox-发件箱模式)、[MediatR](#mediatr)

---

### Domain Service(领域服务)

**定义**:当业务逻辑**不属于任何具体聚合**时,放到领域服务。**慎用**——大部分业务逻辑都该在聚合根里。

**DDDJNet 体现**:`Domain/SomeService.cs`,不带状态的纯业务方法。

**代码示例**:
```csharp
// ❌ 错:Order 跨 BC 价格计算不应该在 Order 聚合里(因为依赖外部汇率服务)
public class Order
{
    public Money CalculatePriceWithFx(IExchangeRateService fx)  // 聚合根不该有外部依赖
    {
        return fx.Convert(Amount, "CNY", "USD");
    }
}

// ✅ 对:抽到领域服务
public class OrderPricingService(IExchangeRateService fx)
{
    public Money CalculateUsdPrice(Order order)
    {
        return fx.Convert(order.TotalAmount, "CNY", "USD");
    }
}
```

**何时用**:
- ✅ 跨聚合的业务逻辑
- ✅ 需要外部服务的逻辑(汇率、规则引擎)
- ❌ 单聚合内的逻辑(永远放聚合根)

**相关词条**:[Application Service](#application-service-应用服务)

---

### Entity(实体)

**定义**:有**唯一标识**的对象。两个实体即使所有字段相同,也是不同对象(因为 Id 不同)。

**DDDJNet 体现**:继承 `Entity<TId>` 基类(如 `OrderLine`)。区别于[聚合根](#aggregate-root-聚合根)(后者继承 `AggregateRoot<TId>`)。

**代码示例**:
```csharp
public class OrderLine : Entity<OrderLineId>  // Entity 不是聚合根
{
    public string ProductName { get; private set; }
    public Money UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    public Money Subtotal => UnitPrice * Quantity;
}
```

**Entity vs Aggregate Root**:
- Entity 没有"入口"概念,被聚合根包含
- Entity 不直接持久化(随聚合根一起存)
- Entity 不能独立发领域事件(只能由聚合根发)

**相关词条**:[Value Object](#value-object-值对象)、[Aggregate](#aggregate-聚合)

---

### Event Sourcing(事件溯源)

**定义**:**不保存当前状态**,而是保存**所有发生过的事件**。当前状态由事件"重放"得出。

**DDDJNet 体现**:**v1.0 不内置**,v2.0 计划接入 Marten 实现。

**示例**:
```csharp
// 传统:存当前状态
public class Order
{
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
}

// Event Sourcing:存事件流
public record OrderPlacedEvent(...);
public record OrderPaidEvent(...);
public record OrderShippedEvent(...);
// 状态 = 重放(OrderPlaced, OrderPaid, OrderShipped)
```

**优势**:
- 完整审计日志(能知道"哪一步改了什么")
- 时间旅行(回到任意时间点)
- 天然适合 CQRS 投影

**劣势**:
- 复杂(需要 snapshot 优化)
- 学习曲线陡
- 查询"当前状态"需要重放(慢)

**相关词条**:[CQRS](#cqrscommand-query-responsibility-segregation)、[Snapshot](#snapshot-快照)

---

### Eventual Consistency(最终一致性)

**定义**:**跨 BC 的状态不在同一时刻一致**,而是"经过一段时间后一致"。

**DDDJNet 体现**:集成事件通过 Outbox 异步派发,Ordering 下单后,Payment 不会立刻知道——需要几百毫秒到几秒。

**示例场景**:
```
T0:   Ordering 创建订单 → 状态 = Pending
T1:   Ordering 发送 OrderPlacedIntegrationEvent → Outbox 表
T10:  OutboxProcessor 轮询,发送到 RabbitMQ
T15:  Payment 收到事件,创建支付单
T20:  Payment 支付成功,发送 PaymentAuthorizedIntegrationEvent
T25:  Ordering 收到事件,把订单状态置为 Paid
```

从 `T0` 到 `T25`,**Ordering 看不到 Payment 状态**。这就是"最终一致"。

**相关词条**:[Strong Consistency](#strong-consistency-强一致性)、[Saga](#saga-长事务)、[Outbox](#outbox-发件箱模式)

---

### Integration Event(集成事件)

**定义**:**跨 BC 通信**用的事件。走 Outbox → 消息中间件 → 其他 BC。

**DDDJNet 体现**:继承 `IntegrationEvent` 基类。`OutboxSaveChangesInterceptor` 在 `SaveChanges` 时自动落 outbox 表。

**代码示例**:
```csharp
// 集成事件(跨 BC)
public sealed record PaymentAuthorizedEvent(
    Guid PaymentId, Guid OrderId, decimal Amount, string Currency)
    : IntegrationEvent;

// 聚合根发布
public class Payment : AggregateRoot<PaymentId>
{
    public Result Authorize(TransactionId txnId, IDateTimeProvider clock)
    {
        // ...
        RaiseDomainEvent(new PaymentAuthorizedEvent(Id.Value, OrderId, Amount.Amount, Amount.Currency));
        return Result.Success();
    }
}
```

**vs Domain Event**:
- **Domain Event**:进程内,MediatR 派发,适合"同 BC 内副作用"
- **Integration Event**:跨 BC,Outbox + 消息总线,适合"通知其他 BC"

**相关词条**:[Domain Event](#domain-event-领域事件)、[Outbox](#outbox-发件箱模式)

---

### Invariant(不变量)

**定义**:**任何时候都必须成立**的业务规则。

**DDDJNet 体现**:在聚合根的**业务方法**里守护,失败返回 `Result.Failure`。

**代码示例**:
```csharp
public class Order : AggregateRoot<OrderId>
{
    // 不变量 1:订单必须至少有 1 条明细
    // 不变量 2:订单金额必须为正
    // 不变量 3:Paid 之后不能加明细
    // 不变量 4:状态机按 OrderStatus.CanTransitionTo 流转

    public Result AddLine(OrderLine line)
    {
        // 守护不变量 1
        if (_lines.Count == 0 && Status == OrderStatus.Paid)
            return Error.Conflict("order.cannot_modify", "已支付的订单不能再加明细。");

        // 守护不变量 3
        if (Status != OrderStatus.Draft)
            return Error.Conflict("order.invalid_status", "只有 Draft 状态才能加明细。");

        _lines.Add(line);
        return Result.Success();
    }
}
```

**何时守护**:
- ✅ 业务方法入口
- ✅ 工厂方法
- ❌ 不要在 Controller 守护(那是"应用层",应让聚合根自己守)

**相关词条**:[Aggregate Root](#aggregate-root-聚合根)、[Result Pattern](#result-pattern-结果模式)

---

### Repository(仓储)

**定义**:**封装数据访问**的抽象。让领域层不依赖具体的 ORM。

**DDDJNet 体现**:
- **接口**:`Domain/<BC>/<Aggregate>/I<Aggregate>Repository.cs`,继承 `IRepository<T, TId>`
- **实现**:`Infrastructure/Persistence/Repositories/<Aggregate>Repository.cs`,用 EF Core

**代码示例**:
```csharp
// 接口(领域层)
public interface IOrderRepository : IRepository<Order, OrderId>
{
    Task<Order?> GetByCustomerIdAsync(CustomerId customerId, CancellationToken ct = default);
    Task<PagedResult<Order>> ListAsync(int page, int pageSize, CancellationToken ct = default);
}

// 实现(基础设施层)
internal sealed class OrderRepository(ApplicationDbContext context)
    : Repository<Order, OrderId>(context), IOrderRepository
{
    public Task<Order?> GetByCustomerIdAsync(CustomerId customerId, CancellationToken ct = default) =>
        DbSet.FirstOrDefaultAsync(o => o.CustomerId == customerId, ct);

    // ...
}
```

**相关词条**:[Unit of Work](#unit-of-work-工作单元)、[Aggregate Root](#aggregate-root-聚合根)

---

### Result Pattern(结果模式)

**定义**:用 `Result<T>` / `Error` 表达"业务校验失败",**不抛异常**。

**DDDJNet 体现**:`DDDJNet.Shared.Common` 提供 `Result<T>`、`Error`、`ErrorType`。

**代码示例**:
```csharp
// 业务校验失败 → 返回 Result.Failure
public Result<Order> Place(...)
{
    if (lines.Count == 0)
        return Error.Validation("order.empty_lines", "订单明细不能为空。");
    // ...
    return order;
}

// 调用方
var result = Order.Place(...);
if (result.IsFailure)
    return BadRequest(new ErrorResponse(result.Error.Code, result.Error.Message));
return Created($"/orders/{result.Value.Id}", result.Value);
```

**vs Exception**:
- **Result**:业务校验失败(预期内,频繁)
- **Exception**:程序错误(预期外,罕见)

**相关词条**:[Invariant](#invariant-不变量)、[Error Handling](#error-handling-错误处理)

---

### Rich Domain Model(充血模型)

**定义**:对象**有数据 + 有行为**的"正模式"。**所有业务逻辑在领域对象内**。

**DDDJNet 体现**:**强制要求**。每个聚合根都该是充血模型。

**代码示例**:
```csharp
// ✅ 充血模型
public class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderLine> _lines = new();
    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
    public Money Total => _lines.Aggregate(Money.Of(0, "CNY"), (a, l) => a + l.Subtotal);

    public Result AddLine(OrderLine line)  // 行为
    {
        if (Status != OrderStatus.Draft) return Error.Conflict(...);
        _lines.Add(line);
        return Result.Success();
    }
}
```

**相关词条**:[Anemic Domain Model](#anemic-domain-model贫血模型)(反例)

---

### Saga(长事务)

**定义**:**跨多个服务的分布式事务**。用"补偿"代替"回滚"——失败时执行反向操作。

**DDDJNet 体现**:**v1.0 提供 Saga 接口**,v2.0 计划集成 Wolverine 完整支持。

**代码示例**:
```csharp
// 伪代码
public class OrderPaymentSaga : ISaga
{
    public async Task Handle(OrderPlacedEvent evt)
    {
        // 1. 锁库存
        var stockResult = await sender.Send(new ReserveStockCommand(evt.OrderId, evt.Lines), ct);
        if (stockResult.IsFailure)
        {
            await sender.Send(new CancelOrderCommand(evt.OrderId, "库存不足"), ct);
            return;
        }

        // 2. 扣款
        var payResult = await sender.Send(new CreatePaymentCommand(evt.OrderId, evt.TotalAmount), ct);
        if (payResult.IsFailure)
        {
            // 补偿:释放库存
            await sender.Send(new ReleaseStockCommand(evt.OrderId), ct);
            await sender.Send(new CancelOrderCommand(evt.OrderId, "支付失败"), ct);
            return;
        }

        // 3. 全部成功
        await sender.Send(new ConfirmOrderCommand(evt.OrderId), ct);
    }
}
```

**vs Two-Phase Commit(2PC)**:
- **2PC**:同步、强一致、但**慢 + 容易锁死**
- **Saga**:异步、最终一致、**快 + 健壮**

**相关词条**:[Outbox](#outbox-发件箱模式)、[Eventual Consistency](#eventual-consistency最终一致性)

---

### Smart Enum(智能枚举)

**定义**:**带行为的枚举**。比 `enum` 强——能挂字段、行为、转换规则。

**DDDJNet 体现**:继承 `Enumeration<T>` 基类。

**代码示例**:
```csharp
public sealed class PaymentMethod : Enumeration<PaymentMethod>
{
    public static readonly PaymentMethod WeChatPay = new(nameof(WeChatPay), 1, feeRate: 0.006m);
    public static readonly PaymentMethod Alipay    = new(nameof(Alipay), 2, feeRate: 0.0055m);

    public decimal FeeRate { get; }

    private PaymentMethod(string name, int value, decimal feeRate) : base(name, value)
    {
        FeeRate = feeRate;
    }

    public Money CalculateFee(Money amount) => Money.Of(amount.Amount * FeeRate, amount.Currency);
}
```

**vs C# enum**:
- ✅ 可以挂字段(手续费率、最大金额、API 地址...)
- ✅ 可以挂行为(CalculateFee, CanTransitionTo...)
- ✅ 可以 override ToString

**相关词条**:[Value Object](#value-object-值对象)

---

### Specification Pattern(规约模式)

**定义**:**封装业务规则**为可组合的对象(`And` / `Or` / `Not`)。

**DDDJNet 体现**:`Domain/SeedWork/Specification.cs`,可以传给仓储。

**代码示例**:
```csharp
public class OrderOverAmountSpec : Specification<Order>
{
    private readonly Money _threshold;
    public OrderOverAmountSpec(Money threshold) => _threshold = threshold;

    public override Expression<Func<Order, bool>> ToExpression() =>
        o => o.TotalAmount.Amount >= _threshold.Amount;
}

// 用
var spec = new OrderOverAmountSpec(Money.Of(1000, "CNY"));
var bigOrders = await orderRepository.FindAsync(spec, ct);

// 组合
var combined = new OrderOverAmountSpec(Money.Of(1000, "CNY"))
    .And(new OrderInDateRangeSpec(startDate, endDate));
```

**相关词条**:[Query Object](#query-object-查询对象)

---

### Strongly Typed ID(强类型 ID)

**定义**:**不直接用 `Guid`**,而是 `OrderId` / `CustomerId` 等类型,防止"把 orderId 当 customerId 传"。

**DDDJNet 体现**:`Domain/<BC>/<Aggregate>/<Aggregate>Id.cs`,`readonly record struct`。

**代码示例**:
```csharp
public readonly record struct OrderId(Guid Value)
{
    public static OrderId New() => new(Guid.NewGuid());
    public static OrderId From(Guid value) => new(value);
}

// 用
OrderId id = OrderId.New();
Guid raw = id.Value;  // 提取原始 Guid
```

**vs Guid**:
- ❌ `void DoSomething(Guid orderId, Guid customerId)` —— 编译器不会阻止你写反
- ✅ `void DoSomething(OrderId orderId, CustomerId customerId)` —— 写反编译都过不去

**相关词条**:[Value Object](#value-object-值对象)、[Vogen](#vogen)

---

### Ubiquitous Language(统一语言)

**定义**:**团队(开发者 + 业务方)共同使用的语言**。代码里的命名要和业务方说的"行话"一致。

**DDDJNet 体现**:`Order.Place` / `Order.Cancel` / `Payment.Authorize` / `Payment.Capture` —— 和业务方说的"下单"、"取消订单"、"授权支付"、"请款"完全对应。

**反例**:
```csharp
// ❌ 业务方说"下单",代码叫"创建工单"
public class WorkOrder { public void Create() { } }  // 业务方听不懂!

// ✅ 业务方说"下单",代码也叫"Place Order"
public class Order { public Result Place() { } }  // 业务方秒懂
```

**相关词条**:[Bounded Context](#bounded-context-限界上下文)

---

### Unit of Work(工作单元)

**定义**:**一次业务操作涉及的所有修改**作为一个原子单元提交。要么全成功,要么全失败。

**DDDJNet 体现**:通过 `IRepository<T>.UnitOfWork.SaveChangesAsync()` 触发。

**代码示例**:
```csharp
// 一个 Handler 里改两个聚合,但只 SaveChanges 一次
var order = await orderRepo.GetByIdAsync(orderId, ct);
order.MarkAsPaid(clock);

var payment = await paymentRepo.GetByOrderIdAsync(orderId, ct);
payment.Capture(clock);

// 一次 SaveChanges,两个聚合一起提交
await orderRepo.UnitOfWork.SaveChangesAsync(ct);
```

**相关词条**:[Repository](#repository-仓储)、[DbContext](#dbcontext)

---

### Value Object(值对象)

**定义**:**无唯一标识的对象**。两个值对象的所有字段相同,就是同一个对象(可互换)。

**DDDJNet 体现**:继承 `ValueObject` 基类。`Money`、`Address`、`TransactionId` 都是值对象。

**代码示例**:
```csharp
public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Of(decimal amount, string currency)
    {
        if (amount < 0) throw new ArgumentException("金额不能为负", nameof(amount));
        if (currency.Length != 3) throw new ArgumentException("币种必须 3 位", nameof(currency));
        return new Money(amount, currency.ToUpperInvariant());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency) throw new InvalidOperationException("币种不同不能相加");
        return Money.Of(a.Amount + b.Amount, a.Currency);
    }
}
```

**特点**:
- ✅ 不可变(immutable)
- ✅ 无副作用(纯函数式)
- ✅ 自验证(`Of` 工厂方法做校验)
- ✅ 值相等(基于字段,不是引用)

**vs Entity**:
- Entity:有 Id,生命周期独立
- Value Object:无 Id,生命周期依附于 Entity

**相关词条**:[Entity](#entity-实体)、[Strongly Typed ID](#strongly-typed-id强类型-id)

---

## 🏛️ B. 架构模式

### Clean Architecture(整洁架构)

**定义**:**同心圆架构**,外圈依赖内圈,内圈不知道外圈存在。

**DDDJNet 体现**:
```
┌─────────────────────────────────────────┐
│  Api (外圈)                              │  ← Web 框架、Endpoint
│  ┌─────────────────────────────────┐    │
│  │  Infrastructure                  │    │  ← 数据库、外部服务
│  │  ┌─────────────────────────┐    │    │
│  │  │  Application             │    │    │  ← 用例、DTO
│  │  │  ┌─────────────────┐    │    │    │
│  │  │  │  Domain         │    │    │    │  ← 业务规则(核心)
│  │  │  └─────────────────┘    │    │    │
│  │  └─────────────────────────┘    │    │
│  └─────────────────────────────────┘    │
└─────────────────────────────────────────┘
```

**核心规则**:
- ✅ Domain 不引用任何其他层
- ✅ Application 只引用 Domain
- ✅ Infrastructure 引用 Domain + Application
- ✅ Api 引用 Application(很少引用 Domain)

**相关词条**:[Onion Architecture](#onion-architecture洋葱架构)、[Hexagonal](#hexagonal-architecture六边形架构)

---

### CQRS

→ 见 [CQRS](#cqrscommand-query-responsibility-segregation)

---

### Hexagonal Architecture(六边形架构)

**定义**:**Ports & Adapters**。核心是"应用核心",通过"端口"和"适配器"与外部通信。

**DDDJNet 体现**:Clean Architecture 的另一种叫法。`IPaymentRepository` 是端口,`PaymentRepository` 是适配器。

**相关词条**:[Clean Architecture](#clean-architecture整洁架构)、[Onion Architecture](#onion-architecture洋葱架构)

---

### Layered Architecture(分层架构)

**定义**:经典 N 层架构,通常 3 层:Presentation / Business / Data。

**DDDJNet 体现**:**不采用**这种"宽松分层"——DDDJNet 是 Clean Architecture(严格依赖倒置)。

**vs Clean Architecture**:
- 分层:每层可以依赖下一层,Business 可以引用 Data
- Clean:Domain 在最内圈,**其他层都依赖它**

**相关词条**:[Clean Architecture](#clean-architecture整洁架构)

---

### Modular Monolith(模块化单体)

**定义**:**一个进程跑多个 BC**,但代码严格按 BC 隔离。部署时,可以拆成独立服务。

**DDDJNet 体现**:**v0.8 计划支持**(`dotnet new dddjnet-modular` 模板)。

**优势**:
- ✅ 起步简单(不用分布式事务)
- ✅ 后期可拆(每个模块有独立 DbContext)
- ✅ 团队按模块分

**相关词条**:[Bounded Context](#bounded-context-限界上下文)、[Microservices](#microservices-微服务)

---

### Onion Architecture(洋葱架构)

**定义**:Jeffrey Palermo 提出。同心圆,内圈 = Domain Model,外圈 = Infrastructure。

**DDDJNet 体现**:和 Clean Architecture 几乎等价,只是圈数不同(4 vs 3)。

**相关词条**:[Clean Architecture](#clean-architecture整洁架构)

---

## 🚀 C. 微服务 & 分布式

### API Gateway(API 网关)

**定义**:**所有外部请求的单一入口**。负责路由、聚合、限流、鉴权、监控。

**DDDJNet 体现**:**v0.8 计划提供 YARP Gateway 模板**。

**代码示例**:
```csharp
// YARP 配置 appsettings.json
{
  "ReverseProxy": {
    "Routes": {
      "ordering-route": {
        "ClusterId": "ordering-cluster",
        "Match": { "Path": "/api/orders/{**catch-all}" }
      },
      "payment-route": {
        "ClusterId": "payment-cluster",
        "Match": { "Path": "/api/payments/{**catch-all}" }
      }
    },
    "Clusters": {
      "ordering-cluster": { "Destinations": { "d1": { "Address": "http://ordering-service/" } } },
      "payment-cluster":  { "Destinations": { "d1": { "Address": "http://payment-service/" } } }
    }
  }
}
```

**相关词条**:[Service Discovery](#service-discovery-服务发现)、[Circuit Breaker](#circuit-breaker-熔断器)

---

### Backpressure(背压)

**定义**:**当下游处理不过来时,上游主动减速**的机制。

**DDDJNet 体现**:**v1.0 用 Channel** 做进程内背压;跨服务用消息队列(RabbitMQ)的 prefetch 限制。

**代码示例**:
```csharp
var channel = Channel.CreateBounded<OutboxMessage>(new BoundedChannelOptions(1000)
{
    FullMode = BoundedChannelFullMode.Wait  // 满了就让生产者等
});
```

**相关词条**:[Channel](#channel)、[Bulkhead](#bulkhead-隔离舱)

---

### Bulkhead(隔离舱)

**定义**:**把资源池隔开**,一个挂了不影响其他(像船的隔水舱)。

**DDDJNet 体现**:**v1.0 通过 Polly 8 StandardResilience** 自动配置。

**代码示例**:
```csharp
builder.Services.AddHttpClient<IPaymentGateway>(client => { ... })
    .AddStandardResilienceHandler(o =>
    {
        o.RateLimiter.SlidingWindowOptions.PermitLimit = 100;  // 每秒 100 个
        o.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(30);
    });
```

**相关词条**:[Circuit Breaker](#circuit-breaker-熔断器)、[Rate Limiter](#rate-limiter-限流)

---

### Circuit Breaker(熔断器)

**定义**:**当下游故障率高时,直接返回错误**而不真发请求,避免雪崩。

**DDDJNet 体现**:**Polly 8 StandardResilience** 内置。

**状态机**:
```
Closed (正常) ──失败率高──> Open (熔断) ──冷却时间──> Half-Open (试探)
   ▲                                                    │
   └────────────成功────────────────── 回到 Closed ─────┘
```

**相关词条**:[Bulkhead](#bulkhead-隔离舱)、[Retry](#retry-重试)

---

### Event-Driven Architecture(事件驱动架构)

**定义**:**组件通过事件通信**,不直接调用。事件发到总线,感兴趣的组件订阅。

**DDDJNet 体现**:**Domain Event** + **Integration Event** + **Outbox** + 消息总线。

**同步 vs 异步**:
| 类型 | 方式 | 延迟 | 适用 |
|------|------|------|------|
| **同步** | HTTP/gRPC | 低 | 实时查询、命令 |
| **异步** | 事件 | 高(可能秒级) | 通知、跨 BC 协调 |

**相关词条**:[Pub/Sub](#pubsub-发布订阅)、[Event Bus](#event-bus-事件总线)

---

### Idempotency(幂等性)

**定义**:**同一个操作执行 N 次,结果一致**。

**DDDJNet 体现**:**支付接口必须幂等**,用 `Idempotency-Key` header。

**代码示例**:
```csharp
// 客户端
POST /api/v1/payments
Idempotency-Key: <uuid>
{ ... }

// 服务端
public async Task<Result<PaymentDto>> Handle(CreatePaymentCommand cmd, CancellationToken ct)
{
    var existing = await payments.GetByIdempotencyKeyAsync(cmd.IdempotencyKey, ct);
    if (existing is not null) return PaymentDto.From(existing);  // 命中直接返回

    // 没命中,正常创建
    // ...
}
```

**相关词条**:[Idempotency-Key](#idempotency-key)、[Outbox](#outbox-发件箱模式)

---

### Load Balancer(负载均衡)

**定义**:**把请求分给多个实例**。

**DDDJNet 体现**:**YARP Gateway** 自带;K8s Service 也带。

**算法**:
- Round Robin(轮询)
- Least Connections(最少连接)
- IP Hash(同 IP 走同实例)
- Weighted(按权重)

**相关词条**:[API Gateway](#api-gatewayapi-网关)、[Service Discovery](#service-discovery-服务发现)

---

### Microservices(微服务)

**定义**:**多个独立部署的小服务**,各自有自己的数据库,通过 API 通信。

**DDDJNet 体现**:**v0.8 计划提供多服务模板**。

**vs Modular Monolith**:
- Microservices:进程隔离,独立部署
- Modular Monolith:代码隔离,一个进程

**相关词条**:[Modular Monolith](#modular-monolith模块化单体)、[Distributed System](#distributed-system-分布式系统)

---

### Outbox(发件箱模式)

**定义**:**业务表 + 事件表 同一事务**写入。后台进程读事件表,发到消息中间件。

**DDDJNet 体现**:`OutboxMessages` 表 + `OutboxSaveChangesInterceptor` + `OutboxProcessor`。

**时序**:
```
1. 应用层 SaveChanges
2. EF Core 拦截器:把 IntegrationEvent → OutboxMessages 表
3. 同一事务提交(业务数据 + 事件一起存)
4. OutboxProcessor 后台轮询 OutboxMessages
5. 发到 RabbitMQ / Kafka
6. 成功后标记 ProcessedOn
```

**为什么需要**:**不丢消息**。如果先存业务、再发消息,中间挂了消息就丢了;如果先发消息、再存业务,可能消息发了但业务没存。

**相关词条**:[Integration Event](#integration-event-集成事件)、[Inbox](#inbox-收件箱模式)

---

### Pub/Sub(发布订阅)

**定义**:**发布者不直接调用订阅者**,而是发到"主题",订阅者自己拉。

**DDDJNet 体现**:**集成事件**走的就是 Pub/Sub(RabbitMQ Topic)。

**vs 队列**:
- **Pub/Sub**:一个消息可以被多个订阅者收到
- **队列**:一个消息只被一个消费者消费

**相关词条**:[Event Bus](#event-bus-事件总线)、[Message Queue](#message-queue-消息队列)

---

### Service Discovery(服务发现)

**定义**:**服务实例动态注册自己的地址**,客户端通过名字查地址。

**DDDJNet 体现**:**Aspire 13 内置服务发现**。

**代码示例**:
```csharp
// appsettings.json
{
  "Services": {
    "ordering-service": { "http": "http://ordering-service:8080" }
  }
}

// 代码
builder.Services.AddHttpClient<IOrderingClient>(c =>
{
    c.BaseAddress = new Uri("http+http://ordering-service");  // 解析服务名
});
```

**相关词条**:[API Gateway](#api-gatewayapi-网关)、[Aspire](#aspire)

---

### Strong Consistency(强一致性)

**定义**:**任何时刻,所有节点看到的数据一致**。

**DDDJNet 体现**:**单 BC 内单事务**就是强一致;跨 BC 是[最终一致](#eventual-consistency最终一致性)。

**实现方式**:
- 数据库事务
- 分布式锁
- 2PC(不推荐)
- Paxos / Raft(过重)

**相关词条**:[Eventual Consistency](#eventual-consistency最终一致性)、[Saga](#saga长事务)

---

## 💻 D. .NET & C# 术语

### ASP.NET Core

→ 微软的 Web 框架。DDDJNet 用 **.NET 10 + ASP.NET Core 10 + Minimal API**。

---

### Async/Await

**定义**:C# 的**异步编程模型**。`async` 方法可以用 `await` 等待异步操作,不阻塞线程。

**DDDJNet 体现**:**所有 I/O 操作都是 async**。

**代码示例**:
```csharp
// ✅ 对
public async Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct = default) =>
    await DbSet.FirstOrDefaultAsync(o => o.Id == id, ct);

// ❌ 错
public Order? GetById(OrderId id)  // 同步 I/O 会阻塞线程
{
    return DbSet.FirstOrDefault(o => o.Id == id);
}
```

**反例(.Async后缀但其实同步)**:
```csharp
// ❌ 错:async 但全程同步,只会拖慢速度
public async Task<Order> GetByIdAsync(OrderId id)
{
    var order = DbSet.FirstOrDefault(o => o.Id == id);  // 同步!
    return await Task.FromResult(order);
}
```

**相关词条**:[Cancellation Token](#cancellation-token)

---

### Background Service

**定义**:**长时间运行的后台任务**,由 .NET 托管。

**DDDJNet 体现**:`OutboxProcessor : BackgroundService`。

**代码示例**:
```csharp
public class OutboxProcessor(IServiceProvider sp, ILogger<OutboxProcessor> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await ProcessBatchAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
```

**相关词条**:[Outbox](#outbox-发件箱模式)、[Hosted Service](#hosted-service)

---

### Channel

**定义**:**Go-style 的 goroutine channel** 在 .NET 里的实现,用于**进程内异步消息传递**。

**DDDJNet 体现**:**v0.6 计划**用 Channel 优化 Outbox 调度。

**代码示例**:
```csharp
var channel = Channel.CreateBounded<WorkItem>(100);

// 写
await channel.Writer.WriteAsync(new WorkItem(...));

// 读
await foreach (var item in channel.Reader.ReadAllAsync(ct))
{
    await ProcessAsync(item, ct);
}
```

**相关词条**:[Backpressure](#backpressure背压)、[Background Service](#background-service)

---

### Configuration

**定义**:应用配置(`appsettings.json`、环境变量、命令行参数等)。

**DDDJNet 体现**:标准 `IConfiguration` + `appsettings.json`。

**代码示例**:
```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var jwtSecret = builder.Configuration["Jwt:Secret"];  // 环境变量 JWT__SECRET
```

**最佳实践**:
- ✅ 不同环境用 `appsettings.{Environment}.json`
- ✅ 秘密用环境变量(不写进 `appsettings.json`)
- ✅ 用 `IOptions<T>` 强类型化配置

**相关词条**:[Options Pattern](#options-pattern)

---

### Dependency Injection(依赖注入)

**定义**:**由容器管理对象生命周期**和依赖关系。

**DDDJNet 体现**:用 `Microsoft.Extensions.DependencyInjection` + `Scrutor`(自动扫描)。

**生命周期**:
| 生命周期 | 每次请求 | 适用 |
|---------|---------|------|
| `Singleton` | 同一实例 | 缓存、配置 |
| `Scoped` | 同一请求同一实例 | DbContext、Repository |
| `Transient` | 每次 new | 短命对象 |

**代码示例**:
```csharp
services.AddScoped<IPaymentRepository, PaymentRepository>();
services.AddScoped<ApplicationDbContext>();
services.AddSingleton<ITenantContext, AsyncLocalTenantContext>();
```

**相关词条**:[Scrutor](#scrutor)

---

### EF Core

→ 见 [DbContext](#dbcontext)、[Entity Framework Core](#entity-framework-core)

---

### Enumeration\<T\>

→ 见 [Smart Enum](#smart-enum智能枚举)

---

### FluentValidation

**定义**:**流式 API 写校验规则**的库。

**DDDJNet 体现**:每个 Command/Query 都有 Validator。

**代码示例**:
```csharp
public class CreatePaymentValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().WithMessage("订单 Id 不能为空。");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("支付金额必须大于 0。");
        RuleFor(x => x.Currency).NotEmpty().Length(3).WithMessage("币种必须为 3 位。");
    }
}
```

**vs DataAnnotations**:
- FluentValidation:灵活、可组合、易测
- DataAnnotations:简单、声明式、但能力弱

**相关词条**:[MediatR](#mediatr)、[Pipeline Behavior](#pipeline-behavior)

---

### Global Query Filter

**定义**:**EF Core 给所有查询自动加 WHERE 条件**。

**DDDJNet 体现**:**多租户**(`WHERE TenantId = @current_tenant_audit`)和**软删除**(`WHERE IsDeleted = false`)都靠它。

**代码示例**:
```csharp
modelBuilder.Entity<Order>().HasQueryFilter(o => !o.IsDeleted);
```

**绕过**:`context.Orders.IgnoreQueryFilters()`(显式 opt-in,用于平台后台)。

**相关词条**:[Multi-Tenancy](#multi-tenancy多租户)、[Soft Delete](#soft-delete-软删除)

---

### Hosted Service

→ 见 [Background Service](#background-service)

---

### HybridCache

**定义**:.NET 9+ 的**统一缓存抽象**。L1(进程内) + L2(分布式,如 Redis)。

**DDDJNet 体现**:**v0.6 计划**全面接入。

**代码示例**:
```csharp
builder.Services.AddHybridCache(o =>
{
    o.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(1),
    };
});

public class ProductService(HybridCache cache, IProductRepository repo)
{
    public async Task<Product?> GetAsync(Guid id, CancellationToken ct) =>
        await cache.GetOrCreateAsync(
            $"product:{id}",
            async token => await repo.FindAsync(id, token),
            cancellationToken: ct);
}
```

**优势**:**不用再选 IDistributedCache + IMemoryCache**,一个 API 搞定。

**相关词条**:[Caching](#caching缓存)

---

### MediatR

**定义**:**进程内消息总线**。CQRS / 领域事件 / Pipeline Behavior 都靠它。

**DDDJNet 体现**:**所有 Command/Query/DomainEvent** 都走 MediatR。

**代码示例**:
```csharp
// Command
public sealed record CreateOrderCommand(...) : IRequest<Result<OrderDto>>;
public sealed class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<OrderDto>> { ... }

// Domain Event Handler
public sealed class OrderPlacedHandler : INotificationHandler<OrderPlacedEvent> { ... }

// Pipeline Behavior(横切关注点)
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> { ... }
```

**v0.5 警告**:MediatR v13 切换到 RPL 1.5 商业许可。DDDJNet 计划**v0.5.1 评估 Wolverine** 作为替代。

**相关词条**:[Wolverine](#wolverine)、[Pipeline Behavior](#pipeline-behavior)

---

### Minimal API

**定义**:**ASP.NET Core 6+ 的极简 API 风格**。`app.MapGet("/path", handler)`,不用 Controller。

**DDDJNet 体现**:**所有端点都用 Minimal API**。

**代码示例**:
```csharp
group.MapGet("/{id:guid}", async (ISender sender, Guid id, CancellationToken ct) =>
{
    var result = await sender.Send(new GetOrderByIdQuery(id), ct);
    return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
})
.WithName("GetOrderById")
.Produces<OrderDto>(200)
.Produces<ErrorResponse>(404);
```

**优势**:
- 少一个 Controller 类
- 强类型 binding
- 与 OpenAPI 集成好

**相关词条**:[Carter](#carter)

---

### OpenTelemetry

**定义**:**云原生可观测性标准**。Trace / Metric / Log 三件套。

**DDDJNet 体现**:**默认接入** Aspire + OTLP Exporter。

**代码示例**:
```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(t => t.AddAspNetCoreInstrumentation()
                        .AddEntityFrameworkCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddOtlpExporter());
```

**相关词条**:[Aspire](#aspire)、[Observability](#observability可观测性)

---

### Options Pattern

**定义**:**强类型化配置**。

**DDDJNet 体现**:
```csharp
public class JwtOptions
{
    public string Secret { get; set; } = "";
    public int ExpirationMinutes { get; set; } = 60;
}

// 注册
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

// 注入
public class MyService(IOptions<JwtOptions> options)
{
    public string Secret => options.Value.Secret;
}
```

**变体**:
- `IOptions<T>`:Singleton,启动时读一次
- `IOptionsSnapshot<T>`:Scoped,每次请求读(支持热重载)
- `IOptionsMonitor<T>`:Singleton,带 `OnChange` 回调

**相关词条**:[Configuration](#configuration)

---

### Pipeline Behavior

**定义**:**MediatR 的中间件机制**。在 Handler 前后插入横切关注点。

**DDDJNet 体现**:
- `ValidationBehavior` — FluentValidation
- `LoggingBehavior` — 日志
- `PerformanceBehavior` — 慢请求监控
- `UnitOfWorkBehavior` — 事务边界

**代码示例**:
```csharp
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (!validators.Any()) return await next();

        var context = new ValidationContext<TRequest>(request);
        var failures = (await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, ct))))
            .SelectMany(r => r.Errors).Where(f => f != null).ToList();

        if (failures.Count > 0)
            throw new ValidationException(failures);

        return await next();
    }
}
```

**相关词条**:[MediatR](#mediatr)

---

### Primary Constructor(主构造函数)

**定义**:C# 12+ 的语法糖,**直接在类声明里写构造函数**。

**DDDJNet 体现**:**所有 Handler / Service 都用**。

**代码示例**:
```csharp
// ✅ 主构造函数(C# 12+)
public sealed class CreateOrderHandler(
    IOrderRepository orders,
    IDateTimeProvider clock,
    ILogger<CreateOrderHandler> log) : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(CreateOrderCommand cmd, CancellationToken ct)
    {
        // 不用写构造函数,直接用 orders, clock, log
    }
}

// ❌ 老式
public sealed class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    private readonly IOrderRepository _orders;
    private readonly IDateTimeProvider _clock;
    public CreateOrderHandler(IOrderRepository orders, IDateTimeProvider clock)  // 啰嗦
    {
        _orders = orders;
        _clock = clock;
    }
    // ...
}
```

**相关词条**:[C# 14](#c-14)

---

### Readonly Record Struct

**定义**:**不可变的值类型**。DDDJNet 所有"强类型 ID"都用这个。

**代码示例**:
```csharp
public readonly record struct OrderId(Guid Value)
{
    public static OrderId New() => new(Guid.NewGuid());
    public static OrderId From(Guid value) => new(value);
}
```

**优势**:
- 值语义(相等基于字段)
- 不可变
- `with` 表达式支持
- 默认值是 `default`(零分配)

**相关词条**:[Strongly Typed ID](#strongly-typed-id强类型-id)

---

### Result\<T\>

→ 见 [Result Pattern](#result-pattern-结果模式)

---

### Scrutor

**定义**:**自动注册**装饰器/聚合的 DI 扩展库。

**DDDJNet 体现**:**自动扫描 `IRepository<,>`** 注册实现。

**代码示例**:
```csharp
services.Scan(scan => scan
    .FromAssemblyOf<PaymentRepository>()  // 扫描这个程序集
    .AddClasses(c => c.AssignableTo(typeof(IRepository<,>)))  // 找 IRepository<,> 实现
    .AsImplementedInterfaces()  // 按实现的接口注册
    .WithScopedLifetime());
```

**优势**:**加新 BC,不用动 DI 注册**——只要继承 `IRepository<T, TId>`,自动就被注册了。

**相关词条**:[Dependency Injection](#dependency-injection依赖注入)

---

### System.Threading.Lock

**定义**:.NET 9+ 的**新锁类型**。比 `object` 更高效(避免 SyncBlock 膨胀)。

**DDDJNet 体现**:**v0.5 计划**聚合根内部用它保护 `DomainEvents` 列表。

**代码示例**:
```csharp
public abstract class AggregateRoot<TId>
{
    private readonly Lock _gate = new();
    private readonly List<IDomainEvent> _events = new();

    public IReadOnlyList<IDomainEvent> DomainEvents
    {
        get { lock (_gate) return _events.ToArray(); }
    }

    protected void RaiseDomainEvent(IDomainEvent @event)
    {
        lock (_gate) _events.Add(@event);
    }
}
```

**⚠️ 注意**:`Lock` 不能跨 `await`——async 代码用 `SemaphoreSlim`。

**相关词条**:[Aggregate Root](#aggregate-root-聚合根)、[Domain Event](#domain-event-领域事件)

---

### Vogen

**定义**:**强类型 ID / Value Object 的源生成器**。减少手写样板。

**DDDJNet 体现**:**v0.5 计划**迁移到 Vogen 减少 ~2,000 行样板。

**代码示例**:
```csharp
[ValueObject<Guid>]
public readonly partial record struct OrderId
{
    private static Validation Validate(Guid value) =>
        value == Guid.Empty ? Validation.Invalid("Empty") : Validation.Ok;
}
```

**优势**:
- ✅ 编译期生成(`partial struct`)
- ✅ AOT 友好(无反射)
- ✅ 自动生成 EF Core ValueConverter
- ✅ 自动生成 `New()` / `From()` 工厂

**相关词条**:[Strongly Typed ID](#strongly-typed-id强类型-id)

---

### Wolverine

**定义**:**MediatR 替代品**(MIT 许可,性能更好,内建 Outbox/Saga)。

**DDDJNet 体现**:**v0.5.1 计划评估集成**。

**优势**:
- ✅ MIT 许可(MediatR 已转商业)
- ✅ 性能好 ~70x
- ✅ 内建 Outbox(替换自研)
- ✅ 内建 Saga(短事务)

**代码示例**:
```csharp
// Wolverine 风格(约定式)
public static class CreateOrderHandler
{
    public static async Task<OrderCreated> Handle(CreateOrderCommand cmd, IOrderRepository repo)
    {
        var order = Order.Place(cmd);
        await repo.AddAsync(order);
        return new OrderCreated(order.Id.Value);
    }
}
```

**相关词条**:[MediatR](#mediatr)

---

## 🛢️ E. 持久化 & 数据库

### DbContext

**定义**:**EF Core 的"工作单元"**。跟踪实体变化,SaveChanges 时生成 SQL。

**DDDJNet 体现**:`ApplicationDbContext`,注册为 Scoped。

**代码示例**:
```csharp
public class ApplicationDbContext : DbContext, IApplicationDbContext, IUnitOfWork
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        // 自动扫描所有 IEntityTypeConfiguration<T>
    }
}
```

**相关词条**:[EF Core](#entity-framework-core)、[Unit of Work](#unit-of-work工作单元)

---

### Entity Framework Core(EF Core)

**定义**:.NET 的 ORM。

**DDDJNet 体现**:**唯一推荐的 ORM**(EF Core 10 + Npgsql)。

**核心能力**:
- LINQ 查询
- Change Tracking
- Migrations
- Global Query Filter
- ComplexProperty(值对象映射)
- ExecuteUpdateAsync(高性能部分更新)

**相关词条**:[DbContext](#dbcontext)、[Migration](#migration迁移)

---

### Migration(迁移)

**定义**:**数据库 schema 的版本控制**。

**DDDJNet 体现**:
```bash
# 加新迁移
dotnet ef migrations add AddPaymentTable --project src/DDDJNet.Infrastructure

# 应用迁移
dotnet ef database update
```

**自动迁移**(开发用):
```csharp
// Program.cs
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();  // 启动时自动应用未应用的迁移
}
```

**生产环境**:用 `dotnet ef database update` 手动跑(或 CI/CD pipeline 跑)。

**相关词条**:[EF Core](#entity-framework-core)

---

### OutboxProcessor

→ 见 [Outbox](#outbox-发件箱模式)

---

### PostgreSQL / Npgsql

**定义**:PostgreSQL 数据库 + .NET 驱动。

**DDDJNet 体现**:**唯一支持的数据库**(v1.0)。

**为什么 PG**:
- ✅ JSONB 原生支持(适合值对象)
- ✅ `uuid` + `uuidv7()` 原生
- ✅ 性能强
- ✅ MIT 许可

**连接字符串**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=dddjnet;Username=postgres;Password=postgres"
  }
}
```

---

### UUIDv7

**定义**:**时间排序的 UUID**(前 48 位是毫秒时间戳)。

**DDDJNet 体现**:**v0.5 计划**全量迁移 UUIDv7,DB 用 `uuidv7()` 函数。

**优势**:
- ✅ 顺序写入(B-Tree 索引不 Page Split)
- ✅ 客户端可生成(无需 DB 往返)
- ✅ 仍兼容 UUID

**代码示例**:
```csharp
var id = Guid.CreateVersion7();  // .NET 9+
```

**相关词条**:[Strongly Typed ID](#strongly-typed-id强类型-id)

---

## 🔐 F. 安全 & 鉴权

### Authentication(认证)

**定义**:**你是谁**。

**DDDJNet 体现**:JWT Bearer。

**代码示例**:
```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
        };
    });
```

**相关词条**:[Authorization](#authorization鉴权)、[JWT](#jwt)

---

### Authorization(鉴权)

**定义**:**你能做什么**。

**DDDJNet 体现**:Policy-based。

**代码示例**:
```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PlatformAdmin", policy =>
        policy.RequireClaim("role", "platform_admin"));
});

// 在 Endpoint 上用
group.RequireAuthorization("PlatformAdmin");
```

**相关词条**:[Authentication](#authentication认证)

---

### Idempotency-Key

**定义**:**客户端生成的唯一 key**,服务端用它去重请求。

**DDDJNet 体现**:**支付接口**强烈推荐。

**代码示例**:
```csharp
// 客户端
POST /api/v1/payments
Idempotency-Key: 7c4e8a3f-2b1d-4e9f-8a7c-1d2e3f4a5b6c
{ ... }

// 服务端
if (await db.Payments.AnyAsync(p => p.IdempotencyKey == key, ct))
    return Conflict("Duplicate request");
```

**相关词条**:[Idempotency](#idempotency幂等性)

---

### JWT(JSON Web Token)

**定义**:**无状态的认证 token**。三段式:`header.payload.signature`。

**DDDJNet 体现**:默认鉴权方式。

**Token 结构**:
```
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c
```

**Payload 示例**:
```json
{
  "sub": "user-id-1234",
  "name": "John Doe",
  "role": "platform_admin",
  "tenant_id": "acme",
  "iat": 1700000000,
  "exp": 1700003600
}
```

**相关词条**:[Authentication](#authentication认证)

---

### Multi-Tenancy(多租户)

**定义**:**一个应用服务多个客户(租户)**,数据隔离。

**DDDJNet 体现**:**`IMultiTenant` + EF Core Global Query Filter + HeaderTenantResolver**。

**3 种策略**:
| 策略 | 描述 | DDDJNet 例子 |
|------|------|-------------|
| **共享 DB,共享 Schema** | 多个租户共用一张表,用 `TenantId` 列区分 | **DDDJNet 默认** |
| **共享 DB,分 Schema** | 每个租户一个 Schema | v1.1 计划 |
| **分 DB** | 每个租户一个数据库 | 企业版 |

**详见 [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md)**。

**相关词条**:[Global Query Filter](#global-query-filter)、[Tenant Context](#tenant-context)

---

### OWASP API Security Top 10

**定义**:OWASP 发布的 **API 安全风险 Top 10** 列表。

**DDDJNet 体现**:**v0.6 计划**做一次完整自检。

**Top 10(2023)**:
1. Broken Object Level Authorization (BOLA)
2. Broken Authentication
3. Broken Object Property Level Authorization
4. Unrestricted Resource Consumption
5. Broken Function Level Authorization
6. Unrestricted Access to Sensitive Business Flows
7. Server Side Request Forgery (SSRF)
8. Security Misconfiguration
9. Improper Inventory Management
10. Unsafe Consumption of APIs

**相关词条**:[Security](#security安全)

---

### Rate Limiter(限流)

**定义**:**限制单位时间内的请求数**。

**DDDJNet 体现**:**v1.0 用 .NET 8 内置 Rate Limiter** + Polly 8。

**代码示例**:
```csharp
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1)
            }));
});
```

**算法**:
- Fixed Window(固定窗口)
- Sliding Window(滑动窗口)
- Token Bucket(令牌桶)
- Concurrency(并发数)

**相关词条**:[Circuit Breaker](#circuit-breaker熔断器)

---

### Tenant Context

**定义**:**当前请求的租户 Id**。

**DDDJNet 体现**:`ITenantContext` + `AsyncLocalTenantContext`。

**代码示例**:
```csharp
public class TenantAwareService(ITenantContext tenant)
{
    public async Task DoWorkAsync(CancellationToken ct)
    {
        var tenantId = tenant.CurrentTenantId;  // 来自 HTTP Header
        // ...
    }
}
```

**相关词条**:[Multi-Tenancy](#multi-tenancy多租户)

---

## 🧪 G. 测试术语

### AAA(Arrange-Act-Assert)

**定义**:**测试的 3 段式**。

**DDDJNet 体现**:所有测试都遵循。

**代码示例**:
```csharp
[Fact]
public void Create_金额为0应返回校验失败()
{
    // Arrange(准备)
    var clock = new FakeClock();

    // Act(执行)
    var result = Order.Place(Guid.NewGuid(), Money.Of(0, "CNY"), clock);

    // Assert(断言)
    Assert.True(result.IsFailure);
    Assert.Equal("order.invalid_amount", result.Error.Code);
}
```

---

### Coverage(覆盖率)

**定义**:**测试覆盖的代码行/分支比例**。

**DDDJNet 体现**:
- **领域层**:**100%**(强制)
- **应用层**:≥ 80%
- **基础设施层**:≥ 60%
- **API 层**:≥ 50%(难测,集成测试覆盖)

**工具**:
- `coverlet.collector`
- `reportgenerator`

---

### FluentAssertions

**定义**:**流式 API 断言库**。比 `Assert.Equal` 更可读。

**DDDJNet 体现**:**所有测试都用**。

**代码示例**:
```csharp
// ❌ 老式
Assert.Equal("order.empty", result.Error.Code);
Assert.True(result.IsSuccess);

// ✅ FluentAssertions
result.IsSuccess.Should().BeTrue();
result.Error.Code.Should().Be("order.empty");
```

---

### Integration Test(集成测试)

**定义**:**测试多个组件协作**(DB / API / 外部服务)。

**DDDJNet 体现**:`WebApplicationFactory<Program>` + Testcontainers。

**代码示例**:
```csharp
public class OrderEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OrderEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task POST_Orders_应返回201()
    {
        var resp = await _client.PostAsJsonAsync("/api/v1/orders", new { ... });
        resp.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
```

**相关词条**:[Unit Test](#unit-test单元测试)、[Testcontainers](#testcontainers)

---

### NetArchTest

**定义**:**架构依赖测试**。验证"A 层不能引用 B 层"。

**DDDJNet 体现**:**强制 Domain 不引用 Infrastructure**。

**代码示例**:
```csharp
[Fact]
public void Domain_不能引用Infrastructure()
{
    var result = Types.InAssembly(typeof(Order).Assembly)
        .ShouldNot()
        .HaveDependencyOn("DDDJNet.Infrastructure")
        .GetResult();

    result.IsSuccessful.Should().BeTrue();
}
```

---

### Testcontainers

**定义**:**Docker 容器跑集成测试**。

**DDDJNet 体现**:**集成测试自动起 PG / RabbitMQ**。

**代码示例**:
```csharp
public class PostgresFixture : IAsyncLifetime
{
    public PostgreSqlContainer Container { get; } = new PostgreSqlBuilder()
        .WithImage("postgres:16")
        .Build();

    public async Task InitializeAsync() => await Container.StartAsync();
    public async Task DisposeAsync() => await Container.DisposeAsync();
}
```

---

### Unit Test(单元测试)

**定义**:**测试单个类/方法**。无外部依赖(无 DB / 网络)。

**DDDJNet 体现**:**所有聚合根都有**。

**代码示例**:
```csharp
[Fact]
public void AddLine_超过5条应返回校验失败()
{
    var order = Order.Place(Guid.NewGuid(), new[] { line1 }, new FakeClock()).Value;

    for (int i = 0; i < 5; i++)  // 已经有 1 条,加 4 条
        order.AddLine(new OrderLine(...));

    var result = order.AddLine(new OrderLine(...));  // 第 6 条

    result.IsFailure.Should().BeTrue();
}
```

**相关词条**:[Integration Test](#integration-test集成测试)

---

### WebApplicationFactory

**定义**:**ASP.NET Core 集成测试工厂**。在内存里跑整个 API。

**DDDJNet 体现**:**所有 HTTP 集成测试都用**。

**代码示例**:见 [Integration Test](#integration-test集成测试)

---

### xUnit

**定义**:最流行的 .NET 测试框架。DDDJNet 唯一支持的测试框架。

**特点**:
- `[Fact]` 单个测试
- `[Theory]` + `[InlineData]` 参数化测试
- `IClassFixture<T>` 共享 fixture

---

## 🛠️ H. DevOps & 工具链

### Aspire

**定义**:**微软的云原生应用编排框架**(.NET 8+)。

**DDDJNet 体现**:**默认编排方式**(`DDDJNet.AppHost`)。

**能力**:
- ✅ 一键起所有服务
- ✅ 服务发现
- ✅ 健康检查
- ✅ OpenTelemetry Dashboard
- ✅ MCP Server(v13+)

**代码示例**:
```csharp
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .AddDatabase("dddjnet");

var api = builder.AddProject<Projects.DDDJNet_Api>("api")
    .WithReference(postgres);

builder.Build().Run();
```

**相关词条**:[Service Discovery](#service-discovery-服务发现)

---

### Conventional Commits

**定义**:**规范化的 Commit 消息**。

**DDDJNet 体现**:**强制要求**(详见 [CONTRIBUTING-GUIDE.md](./CONTRIBUTING-GUIDE.md))。

**格式**:`<type>(<scope>): <description>`

**Type**:`feat` / `fix` / `docs` / `refactor` / `perf` / `test` / `chore` / `ci` / `revert`

**相关词条**:[Commit 规范](#-commit-规范-conventional-commits)

---

### Docker / Docker Compose

**定义**:**容器化** + **多容器编排**。

**DDDJNet 体现**:**PG、RabbitMQ、Redis 都用 Docker**。

**docker-compose.yml 示例**:
```yaml
version: '3.8'
services:
  postgres:
    image: postgres:16
    environment:
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
      POSTGRES_DB: dddjnet
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data

volumes:
  pgdata:
```

**相关词条**:[PostgreSQL](#postgresql--npgsql)

---

### GitHub Actions

**定义**:**GitHub 的 CI/CD 平台**。

**DDDJNet 体现**:**默认 CI/CD**。

**`.github/workflows/ci.yml`**:
```yaml
name: CI
on: [push, pull_request]
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'
      - run: dotnet restore
      - run: dotnet build --no-restore
      - run: dotnet test --no-build
```

---

### Scalar

**定义**:**API 文档 UI**(Swagger UI 的现代替代)。

**DDDJNet 体现**:**默认 API 文档**。

**访问**:<http://localhost:5000/scalar>

**特点**:
- 现代化 UI
- 支持 OpenAPI 3.1
- 主题可定制
- "Try it out" 一键测试

---

## 🧰 I. DDDJNet 专属术语

### DDDJNet

**定义**:本项目,基于 .NET 10 的 DDD 微服务框架。

详见 [README.md](../README.md)。

---

### DomainEventDispatchInterceptor

**DDDJNet 专属**:**EF Core 拦截器**。`SaveChanges` 时,自动用 MediatR 派发聚合根的 `DomainEvents`。

**文件**:`src/DDDJNet.Infrastructure/Persistence/Interceptors/DomainEventDispatchInterceptor.cs`

**代码示例**:
```csharp
public class DomainEventDispatchInterceptor(IMediator mediator) : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        // 收集所有 DomainEvent
        var events = eventData.Context?.ChangeTracker.Entries<AggregateRoot<...>>()
            .SelectMany(e => e.Entity.DomainEvents).ToList();

        // 派发
        foreach (var @event in events)
            await mediator.Publish(@event, ct);

        return await base.SavingChangesAsync(eventData, result, ct);
    }
}
```

**相关词条**:[Domain Event](#domain-event-领域事件)、[MediatR](#mediatr)

---

### OutboxSaveChangesInterceptor

**DDDJNet 专属**:**EF Core 拦截器**。`SaveChanges` 时,把聚合根的 `IntegrationEvent` 自动写入 `OutboxMessages` 表。

**文件**:`src/DDDJNet.Infrastructure/Persistence/Interceptors/OutboxSaveChangesInterceptor.cs`

**相关词条**:[Outbox](#outbox-发件箱模式)、[Integration Event](#integration-event-集成事件)

---

### AsyncLocalTenantContext

**DDDJNet 专属**:**用 `AsyncLocal<string>`** 实现的租户上下文。跨 async/await 保持,跨请求隔离。

**文件**:`src/DDDJNet.Domain/SeedWork/IMultiTenant.cs`

**代码示例**:
```csharp
public sealed class AsyncLocalTenantContext : ITenantContext
{
    private static readonly AsyncLocal<string?> _current = new();
    public string? CurrentTenantId => _current.Value;
    public void SetTenant(string? tenantId) => _current.Value = tenantId;
}
```

**相关词条**:[Multi-Tenancy](#multi-tenancy多租户)、[Tenant Context](#tenant-context)

---

### HeaderTenantResolver

**DDDJNet 专属**:**从 HTTP Header / JWT Claim / Subdomain / Query 解析租户**。

**文件**:`src/DDDJNet.Api/Common/TenantResolution.cs`

**代码示例**:
```csharp
public sealed class HeaderTenantResolver(TenantResolutionStrategy strategy) : ITenantResolver
{
    public string? Resolve(HttpContext httpContext)
    {
        if (strategy.HasFlag(TenantResolutionStrategy.Header))
        {
            var header = httpContext.Request.Headers["X-Tenant-Id"].ToString();
            if (!string.IsNullOrWhiteSpace(header)) return header;
        }
        // ... JWT, Subdomain, QueryString
        return null;
    }
}
```

**4 种策略**:`Header | JwtClaim | Subdomain | QueryString`(可位或组合)

**相关词条**:[Multi-Tenancy](#multi-tenancy多租户)

---

### IAuditableEntity

**DDDJNet 专属**:**审计标记接口**。带 `CreatedOn` / `CreatedBy` / `UpdatedOn` / `UpdatedBy` / `TenantId`。

**代码示例**:
```csharp
public interface IAuditableEntity
{
    DateTime CreatedOn { get; set; }
    DateTime? UpdatedOn { get; set; }
    string? CreatedBy { get; set; }
    string? UpdatedBy { get; set; }
}

public class Order : AggregateRoot<OrderId>, IAuditableEntity
{
    public DateTime CreatedOn { get; set; }
    // ...
}
```

**自动填充**:`AuditSaveChangesInterceptor` 在 SaveChanges 时自动写这些字段。

**相关词条**:[Multi-Tenancy](#multi-tenancy多租户)

---

### LoggingIntegrationEventPublisher

**DDDJNet 专属**:**默认的集成事件发布器**。只打日志,不真发到 MQ。开发友好。

**生产环境**:换成 `RabbitMqIntegrationEventPublisher` 或 `KafkaIntegrationEventPublisher`。

**代码示例**:
```csharp
public sealed class LoggingIntegrationEventPublisher(ILogger<LoggingIntegrationEventPublisher> log)
    : IIntegrationEventPublisher
{
    public Task PublishAsync(IntegrationEvent @event, CancellationToken ct = default)
    {
        log.LogInformation("[IntegrationEvent] {Type} {@Event}", @event.GetType().Name, @event);
        return Task.CompletedTask;
    }
}
```

**相关词条**:[Integration Event](#integration-event-集成事件)

---

### DDDJNet.McpServer

**DDDJNet 专属**:**MCP Server**,给 AI 助手装上 DDD 知识。

详见 [MCP.md](./MCP.md) 和 [TUTORIAL-MCP.md](./TUTORIAL-MCP.md)。

**9 个工具**:
1. `generate_aggregate` — 生成聚合根
2. `generate_value_object` — 生成值对象
3. `generate_domain_event` — 生成领域事件
4. `generate_integration_event` — 生成集成事件
5. `generate_smart_enum` — 生成智能枚举
6. `generate_repository` — 生成仓储
7. `generate_unit_test` — 生成单元测试
8. `validate_aggregate_design` — 审查聚合设计
9. `ddd_scaffold_bounded_context` — 脚手架整个 BC

---

## 📚 J. 推荐阅读

### 经典书籍

| 书 | 作者 | 推荐度 |
|---|------|--------|
| 📕 《领域驱动设计精粹》 | Vaughn Vernon | ⭐⭐⭐⭐⭐(入门必读) |
| 📕 《实现领域驱动设计》 | Vaughn Vernon | ⭐⭐⭐⭐⭐(进阶) |
| 📕 《领域驱动设计》(原书) | Eric Evans | ⭐⭐⭐⭐(圣经) |
| 📕 《微服务设计》 | Sam Newman | ⭐⭐⭐⭐ |
| 📕 《凤凰架构》 | 周志明 | ⭐⭐⭐⭐⭐(中文) |
| 📕 《数据密集型应用系统设计》 | Martin Kleppmann | ⭐⭐⭐⭐⭐ |

### 在线资源

- 🌐 [DDD 官方](https://domainlanguage.com/ddd/)
- 🌐 [Microsoft .NET Microservices](https://dotnet.microsoft.com/apps/microservices)
- 🌐 [eShopOnContainers](https://github.com/dotnet-architecture/eShopOnContainers)
- 🌐 [Microsoft Architecture Guides](https://learn.microsoft.com/en-us/dotnet/architecture/)

### DDDJNet 自有资源

- 📖 [GETTING-STARTED.md](./GETTING-STARTED.md) — 跑通项目
- 📖 [TUTORIAL.md](./TUTORIAL.md) — 教程总目录
- 📖 [ARCHITECTURE.md](./ARCHITECTURE.md) — 架构详解
- 📖 [PATTERNS.md](./PATTERNS.md) — DDD 模式大全
- 📖 [BEST-PRACTICES.md](./BEST-PRACTICES.md) — 团队规范
- 📖 [MICROSERVICES.md](./MICROSERVICES.md) — 微服务
- 📖 [MULTI-TENANCY.md](./MULTI-TENANCY.md) — 多租户
- 📖 [OUTBOX.md](./OUTBOX.md) — Outbox 模式
- 📖 [TESTING.md](./TESTING.md) — 测试
- 📖 [FAQ.md](./FAQ.md) — 常见问题

---

<div align="center">

📖 **术语表** · 收录 100+ 条 · 最后更新 2026-08-08

📮 发现缺失术语?👉 [GitHub Issue](https://github.com/dddjnet/dddjnet/issues/new?template=documentation.md) 告诉我们

</div>
