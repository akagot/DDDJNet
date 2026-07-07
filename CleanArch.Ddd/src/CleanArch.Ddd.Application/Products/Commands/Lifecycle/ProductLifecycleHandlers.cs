using CleanArch.Ddd.Application.Common;
using CleanArch.Ddd.Domain.Abstractions;
using CleanArch.Ddd.Domain.Products;

namespace CleanArch.Ddd.Application.Products.Commands.Lifecycle;

internal sealed class PublishProductCommandHandler : IRequestHandler<PublishProductCommand, Result>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public PublishProductCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result> Handle(PublishProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.FindByIdAsync(new ProductId(request.Id), cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        if (product.ConcurrencyStamp != request.ConcurrencyStamp)
        {
            throw new ConflictException("商品已被其他人修改，请刷新后重试");
        }

        product.Publish(_dateTimeProvider);

        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok(message: "上架成功");
    }
}

internal sealed class DiscontinueProductCommandHandler : IRequestHandler<DiscontinueProductCommand, Result>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DiscontinueProductCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result> Handle(DiscontinueProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.FindByIdAsync(new ProductId(request.Id), cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        if (product.ConcurrencyStamp != request.ConcurrencyStamp)
        {
            throw new ConflictException("商品已被其他人修改，请刷新后重试");
        }

        product.Discontinue(request.Reason, _dateTimeProvider);

        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok(message: "下架成功");
    }
}

internal sealed class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.FindByIdAsync(new ProductId(request.Id), cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        _productRepository.Remove(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok(message: "删除成功");
    }
}
