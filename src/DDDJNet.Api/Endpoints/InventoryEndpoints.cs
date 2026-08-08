using DDDJNet.Api.Common;
using DDDJNet.Application.Inventory.Items;
using DDDJNet.Shared.Common;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace DDDJNet.Api.Endpoints;

/// <summary>库存端点。</summary>
public static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/inventory")
            .WithTags("Inventory")
            .WithOpenApi();

        // 初始化库存项
        group.MapPost("/items", async (ISender sender, [FromBody] CreateInventoryRequest req, CancellationToken ct) =>
        {
            var result = await sender.Send(new CreateInventoryItemCommand(req.ProductId, req.Sku, req.InitialOnHand, req.Warehouse ?? "DEFAULT", req.LowStockThreshold), ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/inventory/items/{result.Value.Id}", result.Value)
                : OrderEndpoints.MapError(result.Error);
        })
        .WithName("CreateInventoryItem")
        .Produces<InventoryItemDto>(201)
        .Produces<ErrorResponse>(400);

        // 按 SKU 查询
        group.MapGet("/items/by-sku/{sku}", async (ISender sender, string sku, [FromQuery] string? warehouse, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetInventoryBySkuQuery(sku, warehouse ?? "DEFAULT"), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : OrderEndpoints.MapError(result.Error);
        })
        .WithName("GetInventoryBySku")
        .Produces<InventoryItemDto>(200)
        .Produces<ErrorResponse>(404);

        // 预占
        group.MapPost("/items/{id:guid}/reserve", async (ISender sender, Guid id, [FromBody] ReserveRequest req, CancellationToken ct) =>
        {
            var result = await sender.Send(new ReserveStockCommand(id, req.Quantity, req.OrderReference), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : OrderEndpoints.MapError(result.Error);
        })
        .WithName("ReserveStock")
        .Produces<InventoryItemDto>(200)
        .Produces<ErrorResponse>(409);

        // 释放
        group.MapPost("/items/{id:guid}/release", async (ISender sender, Guid id, [FromBody] ReserveRequest req, CancellationToken ct) =>
        {
            var result = await sender.Send(new ReleaseStockCommand(id, req.Quantity, req.OrderReference), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : OrderEndpoints.MapError(result.Error);
        })
        .WithName("ReleaseStock")
        .Produces<InventoryItemDto>(200)
        .Produces<ErrorResponse>(409);

        // 采购入库
        group.MapPost("/items/{id:guid}/replenish", async (ISender sender, Guid id, [FromBody] ReplenishRequest req, CancellationToken ct) =>
        {
            var result = await sender.Send(new ReplenishStockCommand(id, req.Quantity, req.PurchaseOrderRef), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : OrderEndpoints.MapError(result.Error);
        })
        .WithName("ReplenishStock")
        .Produces<InventoryItemDto>(200)
        .Produces<ErrorResponse>(400);

        // 低库存清单
        group.MapGet("/items/low-stock", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetLowStockQuery(), ct);
            return Results.Ok(result.Value);
        })
        .WithName("GetLowStock")
        .Produces<IReadOnlyList<InventoryItemDto>>(200);

        return app;
    }

    public sealed record CreateInventoryRequest(Guid ProductId, string Sku, int InitialOnHand, string? Warehouse = null, int LowStockThreshold = 10);
    public sealed record ReserveRequest(int Quantity, string OrderReference);
    public sealed record ReplenishRequest(int Quantity, string PurchaseOrderRef);
}
