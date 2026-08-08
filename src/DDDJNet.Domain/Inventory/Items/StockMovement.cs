using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Inventory.Items;

/// <summary>
/// 库存移动类型。IN=入库，OUT=出库，RESERVE=锁定预占，RELEASE=释放预占，ADJUST=盘点调整。
/// </summary>
public enum StockMovementType
{
    /// <summary>入库（采购、退货、初始化等）。</summary>
    In = 1,
    /// <summary>出库（实际发货出库）。</summary>
    Out = 2,
    /// <summary>预占（订单创建时锁定库存）。</summary>
    Reserve = 3,
    /// <summary>释放（订单取消/超时，释放预占）。</summary>
    Release = 4,
    /// <summary>盘点调整（手动修正）。</summary>
    Adjust = 5,
}

/// <summary>
/// 库存移动记录。展示 EF Core 8+ 的"拥有类型"（owned entity）用法——库存移动作为 <see cref="InventoryItem"/>
/// 内部实体存在，外部只能通过聚合根访问。
/// </summary>
public sealed class StockMovement : Entity<long>
{
    /// <summary>移动类型。</summary>
    public StockMovementType Type { get; private set; }

    /// <summary>数量（正数）。</summary>
    public int Quantity { get; private set; }

    /// <summary>触发原因或备注。</summary>
    public string? Reason { get; private set; }

    /// <summary>关联单号（如订单 Id、调整单号）。</summary>
    public string? Reference { get; private set; }

    /// <summary>发生时间（UTC）。</summary>
    public DateTime OccurredOn { get; private set; }

    // EF Core 用
    private StockMovement() { }

    internal StockMovement(StockMovementType type, int quantity, string? reason, string? reference)
    {
        if (quantity <= 0)
            throw new ArgumentException("数量必须大于 0。", nameof(quantity));
        Type = type;
        Quantity = quantity;
        Reason = reason;
        Reference = reference;
        OccurredOn = DateTime.UtcNow;
    }
}
