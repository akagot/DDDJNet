using CleanArch.Ddd.Domain.Products;
using CleanArch.Ddd.Domain.Repositories;
using CleanArch.Ddd.Domain.SeedWork;
using CleanArch.Ddd.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Ddd.Infrastructure.Persistence.Repositories;

/// <summary>
/// 通用仓储实现。基于 EF Core DbSet。
/// 所有聚合仓储都继承此类，避免重复代码。
/// </summary>
internal abstract class RepositoryBase<TAggregate, TId> : IRepository<TAggregate, TId>
    where TAggregate : AggregateRoot<TId>
    where TId : notnull
{
    protected AppDbContext Context { get; }

    protected DbSet<TAggregate> Set => Context.Set<TAggregate>();

    protected RepositoryBase(AppDbContext context)
    {
        Context = context;
    }

    public virtual async Task<TAggregate?> FindByIdAsync(TId id, CancellationToken cancellationToken = default)
    {
        return await Set.FindAsync([id], cancellationToken).ConfigureAwait(false);
    }

    public virtual async Task<IReadOnlyList<TAggregate>> FindAllAsync(CancellationToken cancellationToken = default)
    {
        return await Set.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public virtual async Task AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default)
    {
        await Set.AddAsync(aggregate, cancellationToken).ConfigureAwait(false);
    }

    public virtual void Update(TAggregate aggregate)
    {
        Set.Update(aggregate);
    }

    public virtual void Remove(TAggregate aggregate)
    {
        Set.Remove(aggregate);
    }

    public virtual async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await Set.CountAsync(cancellationToken).ConfigureAwait(false);
    }
}

/// <summary>
/// 商品仓储实现。
/// </summary>
internal sealed class ProductRepository : RepositoryBase<Product, ProductId>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        var normalized = sku.Trim().ToUpperInvariant();
        return Set.AnyAsync(p => p.Sku == normalized, cancellationToken);
    }

    public async Task<Product?> FindBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        var normalized = sku.Trim().ToUpperInvariant();
        return await Set.FirstOrDefaultAsync(p => p.Sku == normalized, cancellationToken);
    }

    public async Task<(IReadOnlyList<Product> Items, int Total)> SearchAsync(
        string? keyword,
        ProductStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var normalizedKeyword = keyword?.Trim();
        var query = Set.AsNoTracking();

        if (!string.IsNullOrEmpty(normalizedKeyword))
        {
            query = query.Where(p =>
                p.Name.Contains(normalizedKeyword) ||
                p.Sku.Contains(normalizedKeyword));
        }

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        var total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken).ConfigureAwait(false);

        return (items, total);
    }
}
