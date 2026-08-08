using DDDJNet.Domain.Inventory;
using DDDJNet.Domain.Inventory.Items;
using DDDJNet.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;

namespace DDDJNet.Infrastructure.Persistence.Repositories;

/// <summary>
/// 库存仓储实现。专属方法：按商品 Id / SKU / 低库存查询。
/// </summary>
internal sealed class InventoryRepository(ApplicationDbContext context)
    : Repository<InventoryItem, InventoryItemId>(context), IInventoryRepository
{
    public Task<InventoryItem?> GetByProductIdAsync(Guid productId, string warehouse = "DEFAULT", CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(
            x => x.ProductId == productId && x.Warehouse == warehouse,
            cancellationToken);

    public Task<InventoryItem?> GetBySkuAsync(string sku, string warehouse = "DEFAULT", CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(
            x => x.Sku == sku.ToUpperInvariant() && x.Warehouse == warehouse,
            cancellationToken);

    public async Task<IReadOnlyList<InventoryItem>> GetLowStockAsync(CancellationToken cancellationToken = default)
    {
        var list = await DbSet
            .Where(x => (x.OnHand - x.Reserved) <= x.LowStockThreshold)
            .OrderBy(x => x.OnHand - x.Reserved)
            .ToListAsync(cancellationToken);
        return list;
    }
}
