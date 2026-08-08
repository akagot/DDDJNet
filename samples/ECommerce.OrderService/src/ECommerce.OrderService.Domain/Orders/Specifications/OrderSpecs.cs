using DDDJNet.Shared.Specifications;

namespace DDDJNet.Sample.OrderService.Domain.Orders.Specifications;

/// <summary>高价值订单(> 1000)的规约。</summary>
public sealed class HighValueOrderSpec : QuerySpec<Order>
{
    public HighValueOrderSpec(decimal threshold = 1000m)
        : base(o => o.TotalAmount.Amount >= threshold)
    {
        AddOrderByDescending(o => o.TotalAmount.Amount);
    }
}

/// <summary>逾期未支付订单的规约。</summary>
public sealed class OverdueOrderSpec(TimeSpan overdueAfter) : QuerySpec<Order>
{
    public OverdueOrderSpec()
        : this(TimeSpan.FromHours(24))
    { }

    public OverdueOrderSpec(TimeSpan overdueAfter)
        : base(o => o.Status == OrderStatus.Placed
                  && o.CreatedOn < DateTime.UtcNow.Subtract(overdueAfter))
    {
        AddOrderBy(o => o.CreatedOn);
    }
}
