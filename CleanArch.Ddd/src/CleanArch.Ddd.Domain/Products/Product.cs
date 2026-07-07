using CleanArch.Ddd.Domain.Abstractions;
using CleanArch.Ddd.Domain.Products.Events;
using CleanArch.Ddd.Domain.SeedWork;

namespace CleanArch.Ddd.Domain.Products;

/// <summary>
/// 商品聚合根。
/// 一致性边界：商品名、SKU、价格、库存、状态均需通过本类方法修改，外部不能直接 set。
/// 所有变更通过领域事件对外广播。
/// </summary>
public sealed class Product : AggregateRoot<ProductId>, IAuditable, ISoftDeletable, IHasConcurrencyStamp
{
    // 用于 EF Core 的私有/受保护构造器
    private Product() { }

    private Product(
        ProductId id,
        string name,
        string description,
        string sku,
        Money price,
        int stock,
        ProductStatus status) : base(id)
    {
        Name = name;
        Description = description;
        Sku = sku;
        Price = price;
        Stock = stock;
        Status = status;
        ConcurrencyStamp = Guid.NewGuid().ToString("N");
    }

    /// <summary>商品名。</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>商品描述。</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>库存单位编码（SKU），全局唯一。</summary>
    public string Sku { get; private set; } = string.Empty;

    /// <summary>商品价格。</summary>
    public Money Price { get; private set; } = null!;

    /// <summary>库存数量。</summary>
    public int Stock { get; private set; }

    /// <summary>商品状态。</summary>
    public ProductStatus Status { get; private set; }

    // 审计字段
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    // 软删除
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    // 并发控制
    public string ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString("N");

    /// <summary>
    /// 工厂方法：创建一个处于草稿状态的商品。
    /// </summary>
    public static Product Create(
        string name,
        string description,
        string sku,
        Money price,
        int stock,
        IDateTimeProvider dateTimeProvider)
    {
        ValidateName(name);
        ValidateSku(sku);
        if (price is null)
        {
            throw new DomainException("价格不能为空", "PRODUCT_PRICE_EMPTY");
        }
        DomainException.When(stock < 0, "库存不能为负", "PRODUCT_STOCK_NEGATIVE");

        var product = new Product(
            ProductId.New(),
            name.Trim(),
            description?.Trim() ?? string.Empty,
            sku.Trim().ToUpperInvariant(),
            price,
            stock,
            ProductStatus.Draft);

        product.AddDomainEvent(new ProductCreatedEvent(
            product.Id.Value,
            product.Name,
            product.Sku,
            product.Price.Amount,
            product.Price.Currency,
            dateTimeProvider.UtcNow));

        return product;
    }

    /// <summary>
    /// 修改基本信息。
    /// </summary>
    public void UpdateBasicInfo(string name, string description)
    {
        ValidateName(name);
        DomainException.When(Status == ProductStatus.Discontinued, "已下架商品不能修改信息", "PRODUCT_DISCONTINUED");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// 修改价格。仅处于草稿/上架状态可调整。
    /// </summary>
    public void ChangePrice(Money newPrice, IDateTimeProvider dateTimeProvider)
    {
        if (newPrice is null)
        {
            throw new DomainException("新价格不能为空", "PRODUCT_PRICE_EMPTY");
        }
        DomainException.When(Status == ProductStatus.Discontinued, "已下架商品不能改价", "PRODUCT_DISCONTINUED");

        if (Price.Amount == newPrice.Amount && Price.Currency == newPrice.Currency)
        {
            return;
        }

        var oldAmount = Price.Amount;
        Price = newPrice;

        AddDomainEvent(new ProductPriceChangedEvent(
            Id.Value,
            oldAmount,
            newPrice.Amount,
            newPrice.Currency,
            dateTimeProvider.UtcNow));
    }

    /// <summary>
    /// 上架。仅草稿可上架。
    /// </summary>
    public void Publish(IDateTimeProvider dateTimeProvider)
    {
        DomainException.When(Status != ProductStatus.Draft, "仅草稿商品可上架", "PRODUCT_NOT_DRAFT");
        DomainException.When(Stock <= 0, "库存为 0 不能上架", "PRODUCT_NO_STOCK");

        Status = ProductStatus.Available;

        AddDomainEvent(new ProductPublishedEvent(Id.Value, Name, dateTimeProvider.UtcNow));
    }

    /// <summary>
    /// 下架。
    /// </summary>
    public void Discontinue(string reason, IDateTimeProvider dateTimeProvider)
    {
        DomainException.When(Status == ProductStatus.Discontinued, "商品已下架", "PRODUCT_ALREADY_DISCONTINUED");
        DomainException.When(string.IsNullOrWhiteSpace(reason), "下架原因不能为空", "PRODUCT_REASON_EMPTY");

        Status = ProductStatus.Discontinued;

        AddDomainEvent(new ProductDiscontinuedEvent(Id.Value, reason.Trim(), dateTimeProvider.UtcNow));
    }

    /// <summary>
    /// 调整库存。负值表示出库。
    /// </summary>
    public void AdjustStock(int delta)
    {
        DomainException.When(Status != ProductStatus.Available, "仅上架商品可调整库存", "PRODUCT_NOT_AVAILABLE");
        var newStock = Stock + delta;
        DomainException.When(newStock < 0, "库存不足", "PRODUCT_STOCK_INSUFFICIENT");

        Stock = newStock;
    }

    private static void ValidateName(string name)
    {
        DomainException.When(string.IsNullOrWhiteSpace(name), "商品名不能为空", "PRODUCT_NAME_EMPTY");
        DomainException.When(name.Length > 200, "商品名不能超过 200 字", "PRODUCT_NAME_TOO_LONG");
    }

    private static void ValidateSku(string sku)
    {
        DomainException.When(string.IsNullOrWhiteSpace(sku), "SKU 不能为空", "PRODUCT_SKU_EMPTY");
        DomainException.When(sku.Length is < 3 or > 32, "SKU 长度需在 3-32 之间", "PRODUCT_SKU_LENGTH");
    }
}
