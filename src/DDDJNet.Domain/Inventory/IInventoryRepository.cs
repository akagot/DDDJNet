using DDDJNet.Domain.Inventory.Items;
using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Inventory;

/// <summary>库存仓储接口。</summary>
public interface IInventoryRepository : IRepository<InventoryItem, InventoryItemId>
{
    /// <summary>按商品 Id 查库存项。</summary>
    Task<InventoryItem?> GetByProductIdAsync(Guid productId, string warehouse = "DEFAULT", CancellationToken cancellationToken = default);

    /// <summary>按 SKU 查库存项。</summary>
    Task<InventoryItem?> GetBySkuAsync(string sku, string warehouse = "DEFAULT", CancellationToken cancellationToken = default);

    /// <summary>查询低库存清单。</summary>
    Task<IReadOnlyList<InventoryItem>> GetLowStockAsync(CancellationToken cancellationToken = default);
}
