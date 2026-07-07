using MediatR;

namespace CleanArch.Ddd.Application.Products.Commands.CreateProduct;

/// <summary>
/// 创建商品命令。
/// </summary>
public sealed record CreateProductCommand(
    string Name,
    string Description,
    string Sku,
    decimal PriceAmount,
    string PriceCurrency,
    int Stock) : IRequest<Result<Guid>>;
