using DDDJNet.Application.Common.Exceptions;
using DDDJNet.Application.Common.Interfaces;
using DDDJNet.Application.Ordering.Orders.DTOs;
using DDDJNet.Domain.Ordering;
using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Ordering.Products;
using DDDJNet.Domain.Ordering.Shared;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using FluentValidation;
using Mapster;
using MediatR;

namespace DDDJNet.Application.Ordering.Orders.Commands;

/// <summary>
/// 创建订单命令（CQRS 的 Command）。一个命令代表"要做一件事"，返回创建后的订单 Id。
/// </summary>
public sealed record CreateOrderCommand(
    Guid CustomerId,
    string Currency,
    IReadOnlyList<CreateOrderLine> Lines) : IRequest<Result<OrderDto>>;

/// <summary>订单明细入参。</summary>
public sealed record CreateOrderLine(Guid ProductId, int Quantity);

/// <summary>创建订单的校验规则。FluentValidation 写起来像自然语言，可读性拉满。</summary>
public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("客户 Id 不能为空。");
        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("币种不能为空。")
            .Length(3).WithMessage("币种必须是 3 位 ISO 4217 代码。");
        RuleFor(x => x.Lines).NotEmpty().WithMessage("订单至少需要一个明细行。");
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.ProductId).NotEmpty().WithMessage("商品 Id 不能为空。");
            line.RuleFor(l => l.Quantity).GreaterThan(0).WithMessage("购买数量必须大于 0。");
        });
    }
}

/// <summary>
/// 创建订单处理器。编排"加载商品→校验库存→扣减库存→创建订单→保存"的业务流程。
/// 注意它只做编排，真正的业务规则都在领域实体里——应用层是"指挥官"，领域层是"士兵"。
/// </summary>
public sealed class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderHandler(
        IProductRepository productRepository,
        ICustomerRepository customerRepository,
        IOrderRepository orderRepository)
    {
        _productRepository = productRepository;
        _customerRepository = customerRepository;
        _orderRepository = orderRepository;
        _unitOfWork = orderRepository.UnitOfWork;
    }

    public async Task<Result<OrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. 客户必须存在。
        var customer = await _customerRepository.GetByIdAsync(CustomerId.From(request.CustomerId), cancellationToken);
        if (customer is null)
            return Error.NotFound("customer.not_found", $"客户 {request.CustomerId} 不存在。");

        // 2. 逐行加载商品、校验库存、扣减库存。任何一步失败都整体回滚（Result 短路）。
        var lineItems = new List<(ProductId, string, Money, int)>();
        foreach (var line in request.Lines)
        {
            var product = await _productRepository.GetByIdAsync(ProductId.From(line.ProductId), cancellationToken);
            if (product is null)
                return Error.NotFound("product.not_found", $"商品 {line.ProductId} 不存在。");
            if (!product.IsActive)
                return Error.Conflict("product.inactive", $"商品 {product.Name} 已下架。");

            // 扣减库存——领域方法自带校验，库存不足会返回失败 Result。
            var deduct = product.DeductStock(line.Quantity);
            if (deduct.IsFailure)
                return deduct.Error;

            lineItems.Add((product.Id, product.Name, product.Price, line.Quantity));
        }

        // 3. 调用聚合根工厂方法创建订单（领域不变量校验在这里）。
        var placeResult = Order.Place(
            customer.Id,
            request.Currency,
            lineItems.Select(i => (i.Item1, i.Item2, i.Item3, i.Item4)));

        if (placeResult.IsFailure)
            return placeResult.Error;

        var order = placeResult.Value;
        await _orderRepository.AddAsync(order, cancellationToken);

        // 4. 一次性提交所有变更（库存扣减 + 订单创建 在同一事务）。
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return order.Adapt<OrderDto>();
    }
}
