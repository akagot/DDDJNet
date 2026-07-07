using MediatR;

namespace CleanArch.Ddd.Application.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    string ConcurrencyStamp) : IRequest<Result>;
