using CleanArch.Ddd.Application.Common;
using CleanArch.Ddd.Application.Products.Commands.ChangeProductPrice;
using CleanArch.Ddd.Application.Products.Commands.CreateProduct;
using CleanArch.Ddd.Application.Products.Commands.Lifecycle;
using CleanArch.Ddd.Application.Products.Commands.UpdateProduct;
using CleanArch.Ddd.Application.Products.Dtos;
using CleanArch.Ddd.Application.Products.Queries;
using CleanArch.Ddd.Domain.Products;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.Ddd.Web.Api.Controllers;

/// <summary>
/// 商品接口。控制器极薄，只做参数传递与结果包装，所有逻辑交给 MediatR Handler。
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public ProductsController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    /// <summary>
    /// 创建商品。
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var command = _mapper.Map<CreateProductCommand>(request);
        var result = await _sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Data }, result);
    }

    /// <summary>
    /// 修改商品基本信息。
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        var command = new UpdateProductCommand(id, request.Name, request.Description, request.ConcurrencyStamp);
        var result = await _sender.Send(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// 修改商品价格。
    /// </summary>
    [HttpPatch("{id:guid}/price")]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangePrice(Guid id, [FromBody] ChangePriceRequest request, CancellationToken ct)
    {
        var command = new ChangeProductPriceCommand(id, request.NewPriceAmount, request.NewPriceCurrency, request.ConcurrencyStamp);
        var result = await _sender.Send(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// 上架商品。
    /// </summary>
    [HttpPost("{id:guid}/publish")]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    public async Task<IActionResult> Publish(Guid id, [FromBody] PublishRequest request, CancellationToken ct)
    {
        var command = new PublishProductCommand(id, request.ConcurrencyStamp);
        var result = await _sender.Send(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// 下架商品。
    /// </summary>
    [HttpPost("{id:guid}/discontinue")]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    public async Task<IActionResult> Discontinue(Guid id, [FromBody] DiscontinueRequest request, CancellationToken ct)
    {
        var command = new DiscontinueProductCommand(id, request.Reason, request.ConcurrencyStamp);
        var result = await _sender.Send(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// 删除商品（软删除）。
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new DeleteProductCommand(id), ct);
        return Ok(result);
    }

    /// <summary>
    /// 按 Id 查询商品。
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetProductByIdQuery(id), ct);
        return Ok(result);
    }

    /// <summary>
    /// 分页搜索商品。
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<PagedResult<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] string? keyword,
        [FromQuery] ProductStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _sender.Send(new SearchProductsQuery(keyword, status, page, pageSize), ct);
        return Ok(result);
    }
}

// 请求 DTO（也可放在 Application 层；这里贴近 Controller 便于阅读）

public sealed record CreateProductRequest(
    string Name,
    string Description,
    string Sku,
    decimal PriceAmount,
    string PriceCurrency,
    int Stock);

public sealed record UpdateProductRequest(string Name, string Description, string ConcurrencyStamp);
public sealed record ChangePriceRequest(decimal NewPriceAmount, string NewPriceCurrency, string ConcurrencyStamp);
public sealed record PublishRequest(string ConcurrencyStamp);
public sealed record DiscontinueRequest(string Reason, string ConcurrencyStamp);
