using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Ordering.Products;
using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering;

/// <summary>
/// 订单仓储接口。领域层只定义"我需要这些能力"，至于用 EF Core 还是 Mongo 实现，
/// 是基础设施层的事——依赖倒置，领域不依赖基础设施。
/// </summary>
public interface IOrderRepository : IRepository<Order, OrderId>
{
    /// <summary>按客户分页查询订单。</summary>
    Task<(IReadOnlyList<Order> Items, long Total)> GetByCustomerAsync(
        CustomerId customerId, int page, int pageSize, CancellationToken cancellationToken = default);
}

/// <summary>商品仓储接口。</summary>
public interface IProductRepository : IRepository<Product, ProductId>
{
    /// <summary>按 SKU 查商品（SKU 唯一）。</summary>
    Task<Product?> GetBySkuAsync(Sku sku, CancellationToken cancellationToken = default);
}

/// <summary>客户仓储接口。</summary>
public interface ICustomerRepository : IRepository<Customer, CustomerId>
{
    /// <summary>按邮箱查客户。</summary>
    Task<Customer?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);
}
