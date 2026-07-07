using CleanArch.Ddd.Domain.SeedWork;

namespace CleanArch.Ddd.Domain.Products;

/// <summary>
/// 产品标识。强类型 Id，避免与其它聚合 Guid 混用。
/// </summary>
public sealed class ProductId : StronglyTypedId<Guid>, IEquatable<ProductId>
{
    public ProductId(Guid value) : base(value) { }

    /// <summary>
    /// 创建一个新的产品 Id。
    /// </summary>
    public static ProductId New() => new(Guid.NewGuid());

    public static ProductId From(Guid value)
    {
        DomainException.When(value == Guid.Empty, "ProductId 不能为空 Guid", "PRODUCT_ID_EMPTY");
        return new ProductId(value);
    }

    public bool Equals(ProductId? other) => other is not null && Value.Equals(other.Value);
}
