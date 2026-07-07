using CleanArch.Ddd.Application.Common;
using CleanArch.Ddd.Domain.Abstractions;
using CleanArch.Ddd.Domain.Products;

namespace CleanArch.Ddd.Application.Products.Commands.CreateProduct;

/// <summary>
/// 创建商品命令处理器。
/// 通过仓储 + 工作单元完成聚合创建与持久化，所有领域规则在 Product.Create 中执行。
/// </summary>
internal sealed class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (await _productRepository.ExistsBySkuAsync(request.Sku, cancellationToken))
        {
            throw new ConflictException($"SKU 已存在：{request.Sku}");
        }

        var price = Money.Create(request.PriceAmount, request.PriceCurrency);
        var product = Product.Create(
            request.Name,
            request.Description,
            request.Sku,
            price,
            request.Stock,
            _dateTimeProvider);

        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Ok(product.Id.Value);
    }
}
