using DDDJNet.Application.Ordering.Orders.DTOs;
using DDDJNet.Domain.Ordering;
using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using Mapster;
using MediatR;

namespace DDDJNet.Application.Ordering.Orders.Queries;

/// <summary>按 Id 查询订单详情（CQRS 的 Query，只读不改）。</summary>
public sealed record GetOrderByIdQuery(Guid OrderId) : IRequest<Result<OrderDto>>;

/// <summary>按 Id 查订单处理器。</summary>
public sealed class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderByIdHandler(IOrderRepository orderRepository) => _orderRepository = orderRepository;

    public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(OrderId.From(request.OrderId), cancellationToken);
        if (order is null)
            return Error.NotFound("order.not_found", $"订单 {request.OrderId} 不存在。");

        return order.Adapt<OrderDto>();
    }
}

/// <summary>分页查询订单列表。</summary>
public sealed record GetOrdersQuery(int Page = 1, int PageSize = 20, string? Status = null)
    : IRequest<PagedResult<OrderDto>>;

/// <summary>分页查订单处理器。</summary>
public sealed class GetOrdersHandler : IRequestHandler<GetOrdersQuery, PagedResult<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersHandler(IOrderRepository orderRepository) => _orderRepository = orderRepository;

    public async Task<PagedResult<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        // 这里简化为全量分页；实际项目可结合 Specification 按状态过滤。
        var (items, total) = await _orderRepository.GetByCustomerAsync(
            CustomerId.From(Guid.Empty), // 0 表示不限客户（仓储实现里会特判）
            Math.Max(request.Page, 1),
            Math.Clamp(request.PageSize, 1, 100),
            cancellationToken);

        var dtos = items.Adapt<List<OrderDto>>();
        return new PagedResult<OrderDto>(dtos, total, Math.Max(request.Page, 1), Math.Clamp(request.PageSize, 1, 100));
    }
}
