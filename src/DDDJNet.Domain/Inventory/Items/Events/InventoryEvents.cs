using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Inventory.Items.Events;

/// <summary>领域事件：库存已预占（订单创建后同步触达 Inventory）。</summary>
public sealed record StockReservedEvent(
    Guid InventoryItemId, Guid ProductId, string Sku, int Quantity, int AvailableAfter, string OrderReference)
    : DomainEvent;

/// <summary>领域事件：库存预占已释放（订单取消/超时）。</summary>
public sealed record StockReleasedEvent(
    Guid InventoryItemId, Guid ProductId, string Sku, int Quantity, int AvailableAfter, string OrderReference)
    : DomainEvent;

/// <summary>领域事件：库存已发货出库。</summary>
public sealed record StockShippedEvent(
    Guid InventoryItemId, Guid ProductId, string Sku, int Quantity, int AvailableAfter, string OrderReference)
    : DomainEvent;

/// <summary>领域事件：库存低于阈值（需要补货）。</summary>
public sealed record StockLowEvent(
    Guid InventoryItemId, Guid ProductId, string Sku, int Available, int Threshold)
    : DomainEvent;
