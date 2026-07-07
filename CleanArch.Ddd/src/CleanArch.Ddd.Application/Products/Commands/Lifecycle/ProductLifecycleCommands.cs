using MediatR;

namespace CleanArch.Ddd.Application.Products.Commands.Lifecycle;

public sealed record PublishProductCommand(Guid Id, string ConcurrencyStamp) : IRequest<Result>;

public sealed record DiscontinueProductCommand(Guid Id, string Reason, string ConcurrencyStamp) : IRequest<Result>;

public sealed record DeleteProductCommand(Guid Id) : IRequest<Result>;
