using DDDJNet.Api.Common;
using DDDJNet.Application.Ordering.Orders.Commands;
using DDDJNet.Application.Ordering.Orders.DTOs;
using DDDJNet.Application.Ordering.Orders.Queries;
using DDDJNet.Shared.Common;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace DDDJNet.Api.Endpoints;

/// <summary>
/// 订单端点。用 Minimal API 的"端点扩展方法"风格组织，每个业务模块自管自的路由——
/// 比 Controller 更轻量，又能保持分层清晰。
/// </summary>
public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/orders")
            .WithTags("Orders")
            .WithOpenApi();

        // 创建订单
        group.MapPost("/", async (ISender sender, [FromBody] CreateOrderRequest req, CancellationToken ct) =>
        {
            var command = new CreateOrderCommand(req.CustomerId, req.Currency,
                req.Lines.Select(l => new CreateOrderLine(l.ProductId, l.Quantity)).ToList());

            var result = await sender.Send(command, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/orders/{result.Value.Id}", result.Value)
                : MapError(result.Error);
        })
        .WithName("CreateOrder")
        .Produces<OrderDto>(201)
        .Produces<ErrorResponse>(400);

        // 查询订单详情
        group.MapGet("/{orderId:guid}", async (ISender sender, Guid orderId, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetOrderByIdQuery(orderId), ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        })
        .WithName("GetOrderById")
        .Produces<OrderDto>(200)
        .Produces<ErrorResponse>(404);

        // 分页查询订单列表
        group.MapGet("/", async (ISender sender, [AsParameters] GetOrdersRequest req, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetOrdersQuery(req.Page, req.PageSize, req.Status), ct);
            return Results.Ok(result);
        })
        .WithName("GetOrders")
        .Produces<PagedResult<OrderDto>>(200);

        // 更新订单状态
        group.MapPost("/{orderId:guid}/actions", async (
            ISender sender, Guid orderId, [FromBody] UpdateOrderStatusRequest req, CancellationToken ct) =>
        {
            var result = await sender.Send(new UpdateOrderStatusCommand(orderId, req.Action, req.Reason), ct);
            return result.IsSuccess
                ? Results.NoContent()
                : MapError(result.Error);
        })
        .WithName("UpdateOrderStatus")
        .Produces(204)
        .Produces<ErrorResponse>(409);

        return app;
    }

    /// <summary>把 <see cref="Error"/> 映射到对应的 HTTP 结果。</summary>
    internal static IResult MapError(Error error) => error.Type switch
    {
        ErrorType.NotFound => Results.NotFound(new ErrorResponse(error.Code, error.Description, 404)),
        ErrorType.Conflict => Results.Conflict(new ErrorResponse(error.Code, error.Description, 409)),
        ErrorType.Validation => Results.BadRequest(new ErrorResponse(error.Code, error.Description, 400)),
        ErrorType.Unauthorized => Results.Json(new ErrorResponse(error.Code, error.Description, 401), statusCode: 401),
        ErrorType.Forbidden => Results.Json(new ErrorResponse(error.Code, error.Description, 403), statusCode: 403),
        _ => Results.BadRequest(new ErrorResponse(error.Code, error.Description, 400)),
    };

    // —— 请求 DTO ——
    public sealed record CreateOrderRequest(Guid CustomerId, string Currency, List<CreateOrderLineRequest> Lines);
    public sealed record CreateOrderLineRequest(Guid ProductId, int Quantity);
    public sealed record UpdateOrderStatusRequest(string Action, string? Reason = null);
    public sealed record GetOrdersRequest(int Page = 1, int PageSize = 20, string? Status = null);
}
