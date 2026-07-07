using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders.Events;
using DDDJNet.Domain.Ordering.Products;
using DDDJNet.Domain.Ordering.Shared;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Ordering.Orders;

/// <summary>
/// 订单聚合根。整个 Ordering 上下文的"主角"。
/// <para>
/// 它负责守护这些业务不变量（Invariant）：
/// <list type="bullet">
/// <item>订单至少要有一个明细行。</item>
/// <item>明细行的数量、单价必须为正。</item>
/// <item>状态只能按 <see cref="OrderStatus"/> 定义的状态机流转。</item>
/// <item>已取消/已完成的订单不能再修改。</item>
/// </list>
/// </para>
/// <para>
/// 所有改动入口都是"表达意图"的方法（<see cref="MarkAsPaid"/>、<see cref="Ship"/>、<see cref="Cancel"/>），
/// 而不是暴露一堆 setter 让外部瞎改——这就是"告诉，别问"（Tell, Don't Ask）。
/// </para>
/// </summary>
public class Order : AggregateRoot<OrderId>, IAuditableEntity
{
    /// <summary>下单客户。</summary>
    public CustomerId CustomerId { get; private set; } = default!;

    /// <summary>订单状态。</summary>
    public OrderStatus Status { get; private set; } = default!;

    /// <summary>币种（订单内所有金额必须同币种）。</summary>
    public string Currency { get; private set; } = default!;

    /// <summary>明细行集合。外部只读，修改必须走聚合根方法。</summary>
    private readonly List<OrderItem> _items = [];
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    /// <summary>订单总价 = 所有明细小计之和。</summary>
    public Money TotalAmount =>
        _items.Aggregate(Money.Zero(Currency), (sum, item) => sum.Add(item.SubTotal));

    /// <summary>备注。</summary>
    public string? Remark { get; private set; }

    /// <summary>下单时间。</summary>
    public DateTime PlacedOn { get; private set; }

    // 受保护无参构造：供 EF Core 从数据库反序列化时使用。
    protected Order() { }

    /// <summary>
    /// 工厂方法：创建一个待支付的新订单。这是外部创建订单的唯一合法入口。
    /// </summary>
    public static Result<Order> Place(CustomerId customerId, string currency, IEnumerable<(ProductId ProductId, string ProductName, Money UnitPrice, int Quantity)> lines)
    {
        // —— 不变量校验 ——
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            return Error.Validation("order.invalid_currency", "币种必须是 3 位 ISO 4217 代码。");

        var itemList = lines.ToList();
        if (itemList.Count == 0)
            return Error.Validation("order.empty_lines", "订单至少需要一个明细行。");

        var order = new Order
        {
            Id = OrderId.New(),
            CustomerId = customerId,
            Status = OrderStatus.Pending,
            Currency = currency.ToUpperInvariant(),
            PlacedOn = DateTime.UtcNow,
        };

        foreach (var (productId, productName, unitPrice, quantity) in itemList)
        {
            // 币种一致性：明细单价币种必须与订单币种一致。
            if (!string.Equals(unitPrice.Currency, order.Currency, StringComparison.OrdinalIgnoreCase))
                return Error.Validation("order.currency_mismatch", "明细行币种与订单币种不一致。");

            // 复用 OrderItem 的校验（数量为正等），出错向上抛。
            var item = OrderItem.Create(order.Id, productId, productName, unitPrice, quantity);
            order._items.Add(item);
        }

        // —— 抛出领域事件 ——
        order.RaiseDomainEvent(new OrderPlacedEvent(order.Id.Value, customerId.Value, order.TotalAmount.Amount));

        return order;
    }

    /// <summary>标记为已支付。仅当当前为 <see cref="OrderStatus.Pending"/> 时允许。</summary>
    public Result MarkAsPaid()
    {
        if (!Status.CanTransitionTo(OrderStatus.Paid))
            return Error.Conflict("order.invalid_transition", $"订单状态不能从 {Status.Name} 流转到 {OrderStatus.Paid.Name}。");

        var previous = Status.Name;
        Status = OrderStatus.Paid;
        UpdatedOn = DateTime.UtcNow;
        RaiseDomainEvent(new OrderStatusChangedEvent(Id.Value, previous, Status.Name));
        return Result.Success();
    }

    /// <summary>发货。仅当当前为 <see cref="OrderStatus.Paid"/> 时允许。</summary>
    public Result Ship()
    {
        if (!Status.CanTransitionTo(OrderStatus.Shipped))
            return Error.Conflict("order.invalid_transition", $"订单状态不能从 {Status.Name} 流转到 {OrderStatus.Shipped.Name}。");

        var previous = Status.Name;
        Status = OrderStatus.Shipped;
        UpdatedOn = DateTime.UtcNow;
        RaiseDomainEvent(new OrderStatusChangedEvent(Id.Value, previous, Status.Name));
        return Result.Success();
    }

    /// <summary>完成订单。仅当当前为 <see cref="OrderStatus.Shipped"/> 时允许。</summary>
    public Result Complete()
    {
        if (!Status.CanTransitionTo(OrderStatus.Completed))
            return Error.Conflict("order.invalid_transition", $"订单状态不能从 {Status.Name} 流转到 {OrderStatus.Completed.Name}。");

        var previous = Status.Name;
        Status = OrderStatus.Completed;
        UpdatedOn = DateTime.UtcNow;
        RaiseDomainEvent(new OrderStatusChangedEvent(Id.Value, previous, Status.Name));
        return Result.Success();
    }

    /// <summary>取消订单。仅当当前状态允许取消时（见 <see cref="OrderStatus.CanBeCancelled"/>）。</summary>
    public Result Cancel(string? reason = null)
    {
        if (!Status.CanBeCancelled)
            return Error.Conflict("order.cannot_cancel", $"订单当前状态为 {Status.Name}，不允许取消。");

        var previous = Status.Name;
        Status = OrderStatus.Cancelled;
        Remark = reason;
        UpdatedOn = DateTime.UtcNow;
        RaiseDomainEvent(new OrderStatusChangedEvent(Id.Value, previous, Status.Name));
        return Result.Success();
    }
}
