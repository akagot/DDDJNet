using DDDJNet.Domain.Inventory.Items;
using DDDJNet.Domain.Inventory.Items.Events;
using DDDJNet.Shared.Common;

namespace DDDJNet.Tests;

/// <summary>
/// 库存聚合根测试。覆盖预占、释放、发货、入库、调整等核心业务流。
/// </summary>
public class InventoryAggregateTests
{
    private static InventoryItem MakeItem(int initial = 100) =>
        InventoryItem.Create(
            productId: Guid.NewGuid(),
            sku: "SKU-001",
            initialOnHand: initial,
            warehouse: "WH01",
            lowStockThreshold: 10).Value;

    [Fact]
    public void Create_成功创建并有一条初始入库记录()
    {
        var item = MakeItem(100);
        Assert.Equal(100, item.OnHand);
        Assert.Equal(0, item.Reserved);
        Assert.Equal(100, item.Available);
        Assert.False(item.IsLowStock);
        Assert.Single(item.Movements);
    }

    [Fact]
    public void Create_负库存应失败()
    {
        var result = InventoryItem.Create(Guid.NewGuid(), "SKU-X", -1);
        Assert.True(result.IsFailure);
        Assert.Equal("inventory.negative_stock", result.Error.Code);
    }

    [Fact]
    public void Create_空SKU应失败()
    {
        var result = InventoryItem.Create(Guid.NewGuid(), "", 10);
        Assert.True(result.IsFailure);
        Assert.Equal("inventory.empty_sku", result.Error.Code);
    }

    [Fact]
    public void Reserve_正常预占_发出事件_增加预占数()
    {
        var item = MakeItem(100);
        var result = item.Reserve(20, "ORD-1");

        Assert.True(result.IsSuccess);
        Assert.Equal(20, item.Reserved);
        Assert.Equal(80, item.Available);
        Assert.Contains(item.DomainEvents, e => e is StockReservedEvent);
    }

    [Fact]
    public void Reserve_库存不足应失败()
    {
        var item = MakeItem(10);
        var result = item.Reserve(20, "ORD-1");
        Assert.True(result.IsFailure);
        Assert.Equal("inventory.insufficient_stock", result.Error.Code);
    }

    [Fact]
    public void Reserve_数量非正应失败()
    {
        var item = MakeItem(100);
        Assert.True(item.Reserve(0, "ORD-1").IsFailure);
        Assert.True(item.Reserve(-1, "ORD-1").IsFailure);
    }

    [Fact]
    public void Release_预占释放_减少预占数()
    {
        var item = MakeItem(100);
        item.Reserve(30, "ORD-1");

        var result = item.Release(10, "ORD-1");
        Assert.True(result.IsSuccess);
        Assert.Equal(20, item.Reserved);
        Assert.Contains(item.DomainEvents, e => e is StockReleasedEvent);
    }

    [Fact]
    public void Release_超额释放应失败()
    {
        var item = MakeItem(100);
        item.Reserve(5, "ORD-1");
        var result = item.Release(10, "ORD-1");
        Assert.True(result.IsFailure);
        Assert.Equal("inventory.release_overflow", result.Error.Code);
    }

    [Fact]
    public void Ship_出库_同时扣减OnHand和Reserved()
    {
        var item = MakeItem(100);
        item.Reserve(20, "ORD-1");

        var result = item.Ship(20, "ORD-1");
        Assert.True(result.IsSuccess);
        Assert.Equal(80, item.OnHand);
        Assert.Equal(0, item.Reserved);
        Assert.Contains(item.DomainEvents, e => e is StockShippedEvent);
    }

    [Fact]
    public void Ship_没有预占不能出库()
    {
        var item = MakeItem(100);
        var result = item.Ship(10, "ORD-1");
        Assert.True(result.IsFailure);
        Assert.Equal("inventory.not_reserved", result.Error.Code);
    }

    [Fact]
    public void Replenish_采购入库_增加OnHand()
    {
        var item = MakeItem(50);
        var result = item.Replenish(100, "PO-2025-001");
        Assert.True(result.IsSuccess);
        Assert.Equal(150, item.OnHand);
    }

    [Fact]
    public void Adjust_盘点调整_设置新库存()
    {
        var item = MakeItem(100);
        var result = item.Adjust(80, "盘点差异");
        Assert.True(result.IsSuccess);
        Assert.Equal(80, item.OnHand);
    }

    [Fact]
    public void Adjust_调整到负数应失败()
    {
        var item = MakeItem(100);
        var result = item.Adjust(-1, "差异");
        Assert.True(result.IsFailure);
    }

    [Fact]
    public void Reserve_触发低库存时发出低库存事件()
    {
        // 初始 15，阈值 10。预占 10 后可用 = 5 ≤ 10 → 触发低库存
        var item = InventoryItem.Create(
            productId: Guid.NewGuid(), sku: "SKU-002",
            initialOnHand: 15, warehouse: "WH01", lowStockThreshold: 10).Value;

        var result = item.Reserve(10, "ORD-1");
        Assert.True(result.IsSuccess);
        Assert.True(item.IsLowStock);
        Assert.Contains(item.DomainEvents, e => e is StockLowEvent);
    }
}
