using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Inventory.Items;

/// <summary>库存变更的集成事件(同步下游报表 / 推荐 / 搜索等)。</summary>
public sealed record InventoryAdjustedIntegrationEvent(
    Guid EventId,
    DateTime OccurredOn,
    string Sku,
    int OnHandDelta,
    int ReservedDelta,
    int NewOnHand,
    int NewReserved,
    string Reason) : IntegrationEvent;
