using CleanArch.Ddd.Domain.Repositories;
using CleanArch.Ddd.Domain.SeedWork;

namespace CleanArch.Ddd.Domain.Products;

/// <summary>
/// 商品仓储。除通用能力外，封装需要按业务键查询的方法。
/// 仓储返回的是聚合根，不应泄露底层 EF Core 的 IQueryable。
/// </summary>
public interface IProductRepository : IRepository<Product, ProductId>
{
    /// <summary>按 SKU 查询，用于唯一性校验。</summary>
    Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default);

    /// <summary>按 SKU 查询商品。</summary>
    Task<Product?> FindBySkuAsync(string sku, CancellationToken cancellationToken = default);

    /// <summary>分页查询。</summary>
    Task<(IReadOnlyList<Product> Items, int Total)> SearchAsync(
        string? keyword,
        ProductStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
