using DDDJNet.Domain.Ordering;
using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Ordering.Products;
using Microsoft.EntityFrameworkCore;

namespace DDDJNet.Infrastructure.Persistence.Repositories;

/// <summary>订单仓储实现。</summary>
internal sealed class OrderRepository : Repository<Domain.Ordering.Orders.Order, OrderId>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context) { }

    /// <inheritdoc/>
    public async Task<(IReadOnlyList<Domain.Ordering.Orders.Order> Items, long Total)> GetByCustomerAsync(
        CustomerId customerId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking()
            .Include(o => o)
            .AsQueryable();

        // customerId.Value == Guid.Empty 视为"不限客户"（供分页全量查询复用）。
        if (customerId.Value != Guid.Empty)
            query = query.Where(o => o.CustomerId.Value == customerId.Value);

        var total = await query.LongCountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(o => o.PlacedOn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }
}

/// <summary>商品仓储实现。</summary>
internal sealed class ProductRepository : Repository<Product, ProductId>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    /// <inheritdoc/>
    public Task<Product?> GetBySkuAsync(Sku sku, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(p => p.Sku.Value == sku.Value, cancellationToken);
}

/// <summary>客户仓储实现。</summary>
internal sealed class CustomerRepository : Repository<Customer, CustomerId>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext context) : base(context) { }

    /// <inheritdoc/>
    public Task<Customer?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(c => c.Email.Value == email.Value, cancellationToken);
}
