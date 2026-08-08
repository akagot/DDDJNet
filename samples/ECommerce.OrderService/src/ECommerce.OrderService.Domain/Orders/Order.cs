using DDDJNet.Domain.SeedWork;
using DDDJNet.Sample.OrderService.Domain.Orders.Events;
using DDDJNet.Shared.Common;

namespace DDDJNet.Sample.OrderService.Domain.Orders;

/// <summary>
/// 订单聚合根 —— DDDJNet 官方示例。
/// <para>展示:强类型 Id / 值对象 / 领域事件 / Result 模式 / Guard 条款 / 乐观并发 / 软删除 / 审计 / 多租户。</para>
/// </summary>
public sealed class Order : AggregateRoot<OrderId>, IAuditableEntity, ISoftDeletable, IMultiTenant
{
    public string CustomerId { get; private set; } = default!;
    public Address ShippingAddress { get; private set; } = default!;
    public Money TotalAmount { get; private set; } = Money.Zero("CNY");
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;

    private readonly List<OrderLine> _lines = [];
    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();

    // 审计 (IAuditableEntity)
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }

    // 软删除 (ISoftDeletable)
    public bool IsDeleted { get; set; }
    public DateTime? DeletedOn { get; set; }

    // 多租户 (IMultiTenant)
    public string TenantId { get; set; } = string.Empty;

    private Order() { } // EF Core

    /// <summary>工厂方法:下新订单。</summary>
    public static Result<Order> Place(
        OrderId id,
        string customerId,
        Address shippingAddress,
        IReadOnlyList<(string ProductId, int Quantity, Money UnitPrice)> lines,
        string tenantId)
    {
        Guard.AgainstNull(id);
        Guard.AgainstNullOrEmpty(customerId);
        Guard.AgainstNull(shippingAddress);
        Guard.AgainstNull(lines);
        Guard.AgainstEmpty(lines, nameof(lines));
        Guard.AgainstNullOrEmpty(tenantId);

        var order = new Order
        {
            Id = id,
            CustomerId = customerId,
            ShippingAddress = shippingAddress,
            TenantId = tenantId,
            Status = OrderStatus.Placed,
        };

        var total = Money.Zero(shippingAddress.Country == "CN" ? "CNY" : "USD");
        foreach (var (productId, qty, unitPrice) in lines)
        {
            if (qty <= 0)
                return Error.Validation("order.invalid_qty", $"数量必须为正数: {productId}");

            var line = new OrderLine(productId, qty, unitPrice);
            order._lines.Add(line);
            total = total.Add(unitPrice.Multiply(qty));
        }

        order.TotalAmount = total;

        order.RaiseDomainEvent(new OrderPlacedDomainEvent(
            order.Id, order.CustomerId, order.TotalAmount, order.OccurredOn));

        return Result<Order>.Success(order);
    }

    /// <summary>取消订单(仅 Draft / Placed 状态可取消)。</summary>
    public Result Cancel(string reason)
    {
        Guard.AgainstNullOrEmpty(reason);

        if (Status is OrderStatus.Cancelled or OrderStatus.Fulfilled)
            return Error.Conflict("order.invalid_state", $"订单当前状态 {Status} 不可取消。");

        var oldStatus = Status;
        Status = OrderStatus.Cancelled;

        RaiseDomainEvent(new OrderCancelledDomainEvent(Id, oldStatus.ToString(), reason));
        return Result.Success();
    }
}

/// <summary>订单状态机(强类型枚举)。</summary>
public enum OrderStatus { Draft, Placed, Paid, Shipped, Fulfilled, Cancelled }
