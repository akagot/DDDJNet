using CleanArch.Ddd.Application.Common;
using CleanArch.Ddd.Domain.Abstractions;
using CleanArch.Ddd.Domain.Products;

namespace CleanArch.Ddd.Application.Products.Commands.ChangeProductPrice;

internal sealed class ChangeProductPriceCommandHandler : IRequestHandler<ChangeProductPriceCommand, Result>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ChangeProductPriceCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result> Handle(ChangeProductPriceCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.FindByIdAsync(new ProductId(request.Id), cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        if (product.ConcurrencyStamp != request.ConcurrencyStamp)
        {
            throw new ConflictException("商品已被其他人修改，请刷新后重试");
        }

        var newPrice = Money.Create(request.NewPriceAmount, request.NewPriceCurrency);
        product.ChangePrice(newPrice, _dateTimeProvider);

        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok(message: "改价成功");
    }
}
