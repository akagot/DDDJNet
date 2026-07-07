using DDDJNet.Api.Common;
using DDDJNet.Application.Ordering.Products;
using DDDJNet.Shared.Common;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace DDDJNet.Api.Endpoints;

/// <summary>商品端点。</summary>
public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/products")
            .WithTags("Products")
            .WithOpenApi();

        // 创建商品
        group.MapPost("/", async (ISender sender, [FromBody] CreateProductRequest req, CancellationToken ct) =>
        {
            var command = new CreateProductCommand(req.Name, req.Sku, req.Price, req.Currency, req.InitialStock);
            var result = await sender.Send(command, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/products/{result.Value.Id}", result.Value)
                : OrderEndpoints.MapError(result.Error);
        })
        .WithName("CreateProduct")
        .Produces<ProductDto>(201)
        .Produces<ErrorResponse>(400);

        // 分页查询商品
        group.MapGet("/", async (ISender sender, [AsParameters] GetProductsRequest req, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetProductsQuery(req.Page, req.PageSize), ct);
            return Results.Ok(result);
        })
        .WithName("GetProducts")
        .Produces<PagedResult<ProductDto>>(200);

        return app;
    }

    public sealed record CreateProductRequest(string Name, string Sku, decimal Price, string Currency, int InitialStock);
    public sealed record GetProductsRequest(int Page = 1, int PageSize = 20);
}
