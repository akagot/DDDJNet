using DDDJNet.Domain.Ordering.Shared;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Ordering.Products;

/// <summary>
/// 商品聚合根。负责管理商品的基础信息与库存，以及库存扣减/回滚的不变量。
/// </summary>
public class Product : AggregateRoot<ProductId>, IAuditableEntity
{
    /// <summary>商品名。</summary>
    public string Name { get; private set; } = default!;

    /// <summary>商品 SKU（唯一编码）。</summary>
    public Sku Sku { get; private set; } = default!;

    /// <summary>售价。</summary>
    public Money Price { get; private set; } = default!;

    /// <summary>库存数量。</summary>
    public int Stock { get; private set; }

    /// <summary>是否上架。</summary>
    public bool IsActive { get; private set; }

    protected Product() { }

    /// <summary>工厂方法：上架一个新商品。</summary>
    public static Result<Product> Create(string name, Sku sku, Money price, int initialStock)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Error.Validation("product.empty_name", "商品名不能为空。");
        if (initialStock < 0)
            return Error.Validation("product.negative_stock", "初始库存不能为负。");

        var product = new Product
        {
            Id = ProductId.New(),
            Name = name.Trim(),
            Sku = sku,
            Price = price,
            Stock = initialStock,
            IsActive = true,
        };
        return product;
    }

    /// <summary>扣减库存。库存不足时返回业务错误，而不是抛异常——调用方能优雅处理。</summary>
    public Result DeductStock(int quantity)
    {
        if (quantity <= 0)
            return Error.Validation("product.invalid_quantity", "扣减数量必须大于 0。");
        if (Stock < quantity)
            return Error.Conflict("product.insufficient_stock", $"商品 {Name} 库存不足：现有 {Stock}，需要 {quantity}。");

        Stock -= quantity;
        UpdatedOn = DateTime.UtcNow;
        return Result.Success();
    }

    /// <summary>回滚库存（订单取消时调用）。</summary>
    public Result RestoreStock(int quantity)
    {
        if (quantity <= 0)
            return Error.Validation("product.invalid_quantity", "回滚数量必须大于 0。");

        Stock += quantity;
        UpdatedOn = DateTime.UtcNow;
        return Result.Success();
    }

    /// <summary>调价。</summary>
    public Result ChangePrice(Money newPrice)
    {
        if (newPrice.Amount < 0)
            return Error.Validation("product.negative_price", "价格不能为负。");
        if (!string.Equals(newPrice.Currency, Price.Currency, StringComparison.OrdinalIgnoreCase))
            return Error.Validation("product.currency_mismatch", "调价币种与原币种不一致。");

        Price = newPrice;
        UpdatedOn = DateTime.UtcNow;
        return Result.Success();
    }

    /// <summary>下架。</summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedOn = DateTime.UtcNow;
    }
}
