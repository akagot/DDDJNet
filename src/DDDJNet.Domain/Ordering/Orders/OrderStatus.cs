using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Orders;

/// <summary>
/// 订单状态——智能枚举版。原生 enum 做不到"状态机"，而这里每个状态都能携带自己的业务规则。
/// <para>
/// 状态流转：Pending(待支付) → Paid(已支付) → Shipped(已发货) → Completed(已完成)
/// 任何阶段都可 Cancel(已取消)。
/// </para>
/// <para>所有状态转换的合法性都在 <see cref="CanTransitionTo"/> 里收口，领域里改状态的入口只有这一个。</para>
/// </summary>
public sealed class OrderStatus : Enumeration<OrderStatus>
{
    /// <summary>待支付。</summary>
    public static readonly OrderStatus Pending = new("Pending", 1, canBeCancelled: true);

    /// <summary>已支付。</summary>
    public static readonly OrderStatus Paid = new("Paid", 2, canBeCancelled: true);

    /// <summary>已发货。</summary>
    public static readonly OrderStatus Shipped = new("Shipped", 3, canBeCancelled: false);

    /// <summary>已完成。</summary>
    public static readonly OrderStatus Completed = new("Completed", 4, canBeCancelled: false);

    /// <summary>已取消。</summary>
    public static readonly OrderStatus Cancelled = new("Cancelled", 5, canBeCancelled: false);

    /// <summary>该状态下是否允许取消（携带业务规则，原生 enum 做不到）。</summary>
    public bool CanBeCancelled { get; }

    private OrderStatus(string name, int value, bool canBeCancelled) : base(name, value)
    {
        CanBeCancelled = canBeCancelled;
    }

    /// <summary>
    /// 判断从当前状态能否流转到目标状态。把状态机规则集中在这里，订单聚合根调用即可。
    /// </summary>
    public bool CanTransitionTo(OrderStatus target)
    {
        // 相同状态不允许"转"。
        if (Value == target.Value) return false;

        // 待支付 → 已支付
        if (Value == OrderStatus.Pending.Value && target.Value == OrderStatus.Paid.Value) return true;
        // 已支付 → 已发货
        if (Value == OrderStatus.Paid.Value && target.Value == OrderStatus.Shipped.Value) return true;
        // 已发货 → 已完成
        if (Value == OrderStatus.Shipped.Value && target.Value == OrderStatus.Completed.Value) return true;
        // 待支付/已支付 → 已取消（仅当当前状态允许取消）
        if (target.Value == OrderStatus.Cancelled.Value && CanBeCancelled) return true;

        return false;
    }
}
