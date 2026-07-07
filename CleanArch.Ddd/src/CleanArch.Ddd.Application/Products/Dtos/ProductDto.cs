using CleanArch.Ddd.Domain.Products;

namespace CleanArch.Ddd.Application.Products.Dtos;

/// <summary>
/// 商品 DTO。专供应用/接口层使用，与领域实体解耦。
/// </summary>
public sealed record ProductDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Sku { get; init; } = string.Empty;

    public decimal PriceAmount { get; init; }

    public string PriceCurrency { get; init; } = string.Empty;

    public int Stock { get; init; }

    public ProductStatus Status { get; init; }

    public string StatusText => Status.ToString();

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }

    public string? ConcurrencyStamp { get; init; }
}
