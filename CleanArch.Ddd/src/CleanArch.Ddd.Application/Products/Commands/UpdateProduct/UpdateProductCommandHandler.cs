using CleanArch.Ddd.Application.Common;
using CleanArch.Ddd.Domain.Products;

namespace CleanArch.Ddd.Application.Products.Commands.UpdateProduct;

internal sealed class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.FindByIdAsync(new ProductId(request.Id), cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        if (product.ConcurrencyStamp != request.ConcurrencyStamp)
        {
            throw new ConflictException("商品已被其他人修改，请刷新后重试");
        }

        product.UpdateBasicInfo(request.Name, request.Description);

        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok(message: "更新成功");
    }
}
