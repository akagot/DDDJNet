using DDDJNet.Application.Common.Exceptions;
using DDDJNet.Domain.Ordering;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using FluentValidation;
using MediatR;

namespace DDDJNet.Application.Ordering.Orders.Commands;

/// <summary>更新订单状态命令。支持：paid / shipped / completed / cancelled。</summary>
public sealed record UpdateOrderStatusCommand(Guid OrderId, string Action, string? Reason = null)
    : IRequest<Result>;

/// <summary>状态更新校验。</summary>
public sealed class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
{
    public UpdateOrderStatusCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().WithMessage("订单 Id 不能为空。");
        RuleFor(x => x.Action)
            .NotEmpty().WithMessage("操作类型不能为空。")
            .Must(a => a is "paid" or "shipped" or "completed" or "cancelled")
            .WithMessage("操作类型只能是 paid / shipped / completed / cancelled 之一。");
    }
}

/// <summary>更新订单状态处理器。委托给订单聚合根的状态机方法。</summary>
public sealed class UpdateOrderStatusHandler : IRequestHandler<UpdateOrderStatusCommand, Result>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderStatusHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
        _unitOfWork = orderRepository.UnitOfWork;
    }

    public async Task<Result> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(OrderId.From(request.OrderId), cancellationToken);
        if (order is null)
            return Error.NotFound("order.not_found", $"订单 {request.OrderId} 不存在。");

        // 把字符串 action 路由到对应的领域方法——状态机规则全在领域层。
        Result result = request.Action switch
        {
            "paid" => order.MarkAsPaid(),
            "shipped" => order.Ship(),
            "completed" => order.Complete(),
            "cancelled" => order.Cancel(request.Reason),
            _ => Error.Validation("order.unknown_action", $"未知操作：{request.Action}。"),
        };

        if (result.IsFailure)
            return result.Error;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
