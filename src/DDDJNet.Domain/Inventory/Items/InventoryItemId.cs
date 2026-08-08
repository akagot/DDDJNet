using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Inventory.Items;

/// <summary>
/// 库存项强类型 Id。
/// </summary>
public readonly record struct InventoryItemId
{
    public Guid Value { get; }
    private InventoryItemId(Guid value) => Value = value;
    public static InventoryItemId New() => new(Guid.NewGuid());
    public static InventoryItemId From(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}
