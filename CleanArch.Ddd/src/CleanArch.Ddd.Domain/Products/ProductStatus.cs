namespace CleanArch.Ddd.Domain.Products;

/// <summary>
/// 产品状态。状态机由聚合根自身控制，不允许外部直接修改。
/// </summary>
public enum ProductStatus
{
    /// <summary>草稿。</summary>
    Draft = 0,

    /// <summary>已上架。</summary>
    Available = 1,

    /// <summary>已下架。</summary>
    Discontinued = 2
}
