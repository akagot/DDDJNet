using DDDJNet.Api.Common;
using DDDJNet.Application.Ordering.Customers;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace DDDJNet.Api.Endpoints;

/// <summary>客户端点。</summary>
public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/customers")
            .WithTags("Customers")
            .WithOpenApi();

        // 创建客户
        group.MapPost("/", async (ISender sender, [FromBody] CreateCustomerRequest req, CancellationToken ct) =>
        {
            var command = new CreateCustomerCommand(req.Name, req.Email, req.Province, req.City, req.Street);
            var result = await sender.Send(command, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/customers/{result.Value.Id}", result.Value)
                : OrderEndpoints.MapError(result.Error);
        })
        .WithName("CreateCustomer")
        .Produces<CustomerDto>(201)
        .Produces<ErrorResponse>(400);

        return app;
    }

    public sealed record CreateCustomerRequest(string Name, string Email, string? Province, string? City, string? Street);
}
