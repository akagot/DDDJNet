using MediatR;

namespace CleanArch.Ddd.Application.Products.Commands.ChangeProductPrice;

public sealed record ChangeProductPriceCommand(
    Guid Id,
    decimal NewPriceAmount,
    string NewPriceCurrency,
    string ConcurrencyStamp) : IRequest<Result>;
