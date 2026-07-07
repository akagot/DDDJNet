using CleanArch.Ddd.Application.Common;
using CleanArch.Ddd.Application.Products.Dtos;
using CleanArch.Ddd.Domain.Products;
using MapsterMapper;
using MediatR;

namespace CleanArch.Ddd.Application.Products.Queries;

internal sealed class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Result<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductByIdQueryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<Result<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.FindByIdAsync(new ProductId(request.Id), cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        return Result<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
    }
}

internal sealed class GetProductBySkuQueryHandler : IRequestHandler<GetProductBySkuQuery, Result<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductBySkuQueryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<Result<ProductDto>> Handle(GetProductBySkuQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.FindBySkuAsync(request.Sku, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Sku);

        return Result<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
    }
}

internal sealed class SearchProductsQueryHandler : IRequestHandler<SearchProductsQuery, Result<PagedResult<ProductDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public SearchProductsQueryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<ProductDto>>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _productRepository.SearchAsync(
            request.Keyword,
            request.Status,
            request.Page,
            request.PageSize,
            cancellationToken);

        var dtos = _mapper.Map<List<ProductDto>>(items);
        return Result<PagedResult<ProductDto>>.Ok(PagedResult<ProductDto>.Create(dtos, total, request.Page, request.PageSize));
    }
}
