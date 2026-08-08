using DDDJNet.Domain.Inventory.Items.Events;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Inventory.Items;

/// <summary>
/// 库存项聚合根。库存（Inventory）= 实物可用量（OnHand）+ 预占量（Reserved），
/// 业务上"可用"= OnHand - Reserved。这个分离让"下单预占"与"实际出库"解耦，
/// 是 WMS / OMS 系统的基础模式。
/// </summary>
public class InventoryItem : AggregateRoot<InventoryItemId>, IAuditableEntity
{
    /// <summary>商品 Id（这里用 Guid，跨上下文用，区别于 ProductId 这个强类型 Id）。</summary>
    public Guid ProductId { get; private set; }

    /// <summary>SKU 字符串快照（冗余字段，便于跨上下文追溯）。</summary>
    public string Sku { get; private set; } = default!;

    /// <summary>仓库编码。预留字段支持多仓。</summary>
    public string Warehouse { get; private set; } = "DEFAULT";

    /// <summary>物理库存（在库数量）。</summary>
    public int OnHand { get; private set; }

    /// <summary>已预占库存（订单未发货占用的）。</summary>
    public int Reserved { get; private set; }

    /// <summary>低库存阈值（用于触发 <see cref="StockLowEvent"/>）。</summary>
    public int LowStockThreshold { get; private set; } = 10;

    /// <summary>可用库存 = OnHand - Reserved（只读计算）。</summary>
    public int Available => OnHand - Reserved;

    /// <summary>是否处于低库存状态。</summary>
    public bool IsLowStock => Available <= LowStockThreshold;

    private readonly List<StockMovement> _movements = [];
    /// <summary>库存移动历史（只读视图）。</summary>
    public IReadOnlyCollection<StockMovement> Movements => _movements.AsReadOnly();

    protected InventoryItem() { }

    /// <summary>工厂方法：初始化一份库存记录。</summary>
    public static Result<InventoryItem> Create(Guid productId, string sku, int initialOnHand, string warehouse = "DEFAULT", int lowStockThreshold = 10)
    {
        if (productId == Guid.Empty)
            return Error.Validation("inventory.invalid_product_id", "商品 Id 不能为空。");
        if (string.IsNullOrWhiteSpace(sku))
            return Error.Validation("inventory.empty_sku", "SKU 不能为空。");
        if (initialOnHand < 0)
            return Error.Validation("inventory.negative_stock", "初始库存不能为负。");
        if (lowStockThreshold < 0)
            return Error.Validation("inventory.negative_threshold", "低库存阈值不能为负。");

        var item = new InventoryItem
        {
            Id = InventoryItemId.New(),
            ProductId = productId,
            Sku = sku.Trim().ToUpperInvariant(),
            Warehouse = warehouse.Trim().ToUpperInvariant(),
            OnHand = initialOnHand,
            Reserved = 0,
            LowStockThreshold = lowStockThreshold,
        };

        if (initialOnHand > 0)
        {
            item._movements.Add(new StockMovement(StockMovementType.In, initialOnHand, "初始入库", null));
        }

        return item;
    }

    /// <summary>预占库存。预占成功不直接扣 OnHand，而是增加 Reserved，保证发货前可释放。</summary>
    public Result Reserve(int quantity, string orderReference)
    {
        if (quantity <= 0)
            return Error.Validation("inventory.invalid_quantity", "预占数量必须大于 0。");
        if (string.IsNullOrWhiteSpace(orderReference))
            return Error.Validation("inventory.empty_reference", "关联单号不能为空。");
        if (Available < quantity)
            return Error.Conflict("inventory.insufficient_stock",
                $"SKU {Sku} 库存不足：可用 {Available}，需要 {quantity}。");

        Reserved += quantity;
        _movements.Add(new StockMovement(StockMovementType.Reserve, quantity, "订单预占", orderReference));
        UpdatedOn = DateTime.UtcNow;

        RaiseDomainEvent(new StockReservedEvent(Id.Value, ProductId, Sku, quantity, Available, orderReference));

        if (IsLowStock)
            RaiseDomainEvent(new StockLowEvent(Id.Value, ProductId, Sku, Available, LowStockThreshold));

        return Result.Success();
    }

    /// <summary>释放预占（订单取消、超时未支付）。</summary>
    public Result Release(int quantity, string orderReference)
    {
        if (quantity <= 0)
            return Error.Validation("inventory.invalid_quantity", "释放数量必须大于 0。");
        if (Reserved < quantity)
            return Error.Conflict("inventory.release_overflow", $"要释放的数量 {quantity} 超过已预占 {Reserved}。");

        Reserved -= quantity;
        _movements.Add(new StockMovement(StockMovementType.Release, quantity, "释放预占", orderReference));
        UpdatedOn = DateTime.UtcNow;

        RaiseDomainEvent(new StockReleasedEvent(Id.Value, ProductId, Sku, quantity, Available, orderReference));
        return Result.Success();
    }

    /// <summary>实际出库（发货时调用，OnHand 与 Reserved 同步减少）。</summary>
    public Result Ship(int quantity, string orderReference)
    {
        if (quantity <= 0)
            return Error.Validation("inventory.invalid_quantity", "出库数量必须大于 0。");
        if (Reserved < quantity)
            return Error.Conflict("inventory.not_reserved", $"未预占足够的库存：已预占 {Reserved}，要出库 {quantity}。");
        if (OnHand < quantity)
            return Error.Conflict("inventory.negative_onhand", $"物理库存不足：现有 {OnHand}，要出库 {quantity}。");

        OnHand -= quantity;
        Reserved -= quantity;
        _movements.Add(new StockMovement(StockMovementType.Out, quantity, "发货出库", orderReference));
        UpdatedOn = DateTime.UtcNow;

        RaiseDomainEvent(new StockShippedEvent(Id.Value, ProductId, Sku, quantity, Available, orderReference));
        return Result.Success();
    }

    /// <summary>采购入库。</summary>
    public Result Replenish(int quantity, string purchaseOrderRef)
    {
        if (quantity <= 0)
            return Error.Validation("inventory.invalid_quantity", "入库数量必须大于 0。");
        if (string.IsNullOrWhiteSpace(purchaseOrderRef))
            return Error.Validation("inventory.empty_reference", "采购单号不能为空。");

        OnHand += quantity;
        _movements.Add(new StockMovement(StockMovementType.In, quantity, "采购入库", purchaseOrderRef));
        UpdatedOn = DateTime.UtcNow;
        return Result.Success();
    }

    /// <summary>盘点调整（手动修正库存差异）。</summary>
    public Result Adjust(int newOnHand, string reason)
    {
        if (newOnHand < 0)
            return Error.Validation("inventory.negative_onhand", "调整后的库存不能为负。");
        if (string.IsNullOrWhiteSpace(reason))
            return Error.Validation("inventory.empty_reason", "盘点原因必填。");

        var diff = newOnHand - OnHand;
        OnHand = newOnHand;
        _movements.Add(new StockMovement(StockMovementType.Adjust, Math.Abs(diff), reason, null));
        UpdatedOn = DateTime.UtcNow;
        return Result.Success();
    }
}
