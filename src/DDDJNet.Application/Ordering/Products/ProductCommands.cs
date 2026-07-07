using DDDJNet.Domain.Ordering;
using DDDJNet.Domain.Ordering.Products;
using DDDJNet.Domain.Ordering.Shared;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using FluentValidation;
using Mapster;
using MediatR;

namespace DDDJNet.Application.Ordering.Products;

/// <summary>商品 DTO。</summary>
public sealed record ProductDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string Sku { get; init; } = default!;
    public decimal Price { get; init; }
    public string Currency { get; init; } = default!;
    public int Stock { get; init; }
    public bool IsActive { get; init; }
}

public sealed class ProductMappingConfig : IMapFrom<Product>
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Product, ProductDto>()
            .Map(d => d.Id, s => s.Id.Value)
            .Map(d => d.Sku, s => s.Sku.Value)
            .Map(d => d.Price, s => s.Price.Amount)
            .Map(d => d.Currency, s => s.Price.Currency);
    }
}

/// <summary>创建商品命令。</summary>
public sealed record CreateProductCommand(
    string Name, string Sku, decimal Price, string Currency, int InitialStock)
    : IRequest<Result<ProductDto>>;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200).WithMessage("商品名不能为空且不超过 200 字。");
        RuleFor(x => x.Sku).NotEmpty().WithMessage("SKU 不能为空。");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("价格必须大于 0。");
        RuleFor(x => x.Currency).Length(3).WithMessage("币种必须是 3 位代码。");
        RuleFor(x => x.InitialStock).GreaterThanOrEqualTo(0).WithMessage("初始库存不能为负。");
    }
}

public sealed class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
        _unitOfWork = productRepository.UnitOfWork;
    }

    public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // SKU 唯一性校验：值对象的合法性 + 仓储查重。
        var skuResult = TryCreateSku(request.Sku);
        if (skuResult.IsFailure) return skuResult.Error;

        if (await _productRepository.GetBySkuAsync(skuResult.Value, cancellationToken) is not null)
            return Error.Conflict("product.duplicate_sku", $"SKU '{request.Sku}' 已存在。");

        var price = Money.Of(request.Price, request.Currency);
        var createResult = Product.Create(request.Name, skuResult.Value, price, request.InitialStock);
        if (createResult.IsFailure) return createResult.Error;

        await _productRepository.AddAsync(createResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return createResult.Value.Adapt<ProductDto>();
    }

    // Sku.Create 失败抛异常，这里包一层转成 Result。
    private static Result<Sku> TryCreateSku(string sku)
    {
        try { return Sku.Create(sku); }
        catch (ArgumentException ex) { return Error.Validation("product.invalid_sku", ex.Message); }
    }
}

/// <summary>分页查询商品。</summary>
public sealed record GetProductsQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<ProductDto>>;

public sealed class GetProductsHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        // 演示用 Specification 查询"上架中"商品。
        var spec = DDDJNet.Shared.Specifications.Specification
            .For<Product>(p => p.IsActive);

        var items = await productRepository.FindAsync(spec, cancellationToken);
        var all = items.Adapt<List<ProductDto>>();

        // 内存分页（小数据量演示）；生产环境应在仓储层做数据库分页。
        var page = Math.Max(request.Page, 1);
        var size = Math.Clamp(request.PageSize, 1, 100);
        var paged = all.Skip((page - 1) * size).Take(size).ToList();

        return new PagedResult<ProductDto>(paged, all.Count, page, size);
    }
}
