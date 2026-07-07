using CleanArch.Ddd.Application.Products.Dtos;
using MediatR;

namespace CleanArch.Ddd.Application.Products.Queries;

/// <summary>
/// 按 Id 查询商品。
/// </summary>
public sealed record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductDto>>;

/// <summary>
/// 按 SKU 查询商品。
/// </summary>
public sealed record GetProductBySkuQuery(string Sku) : IRequest<Result<ProductDto>>;

/// <summary>
/// 分页搜索商品。
/// </summary>
public sealed record SearchProductsQuery(
    string? Keyword,
    Domain.Products.ProductStatus? Status,
    int Page = 1,
    int PageSize = 20) : IRequest<Result<PagedResult<ProductDto>>>;
