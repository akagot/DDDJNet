using DDDJNet.Domain.Ordering;
using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using FluentValidation;
using Mapster;
using MediatR;

namespace DDDJNet.Application.Ordering.Customers;

/// <summary>客户 DTO。</summary>
public sealed record CustomerDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string? ShippingAddress { get; init; }
}

public sealed class CustomerMappingConfig : IMapFrom<Customer>
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Customer, CustomerDto>()
            .Map(d => d.Id, s => s.Id.Value)
            .Map(d => d.Email, s => s.Email.Value)
            .Map(d => d.ShippingAddress, s => s.ShippingAddress != null ? s.ShippingAddress.ToString() : null);
    }
}

/// <summary>创建客户命令。</summary>
public sealed record CreateCustomerCommand(
    string Name, string Email, string? Province, string? City, string? Street)
    : IRequest<Result<CustomerDto>>;

public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100).WithMessage("姓名不能为空且不超过 100 字。");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("邮箱格式不合法。");
    }
}

public sealed class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, Result<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
        _unitOfWork = customerRepository.UnitOfWork;
    }

    public async Task<Result<CustomerDto>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        // 邮箱唯一性：先查重。
        var emailResult = TryCreateEmail(request.Email);
        if (emailResult.IsFailure) return emailResult.Error;

        if (await _customerRepository.GetByEmailAsync(emailResult.Value, cancellationToken) is not null)
            return Error.Conflict("customer.duplicate_email", $"邮箱 {request.Email} 已注册。");

        // 地址可选：传了省/市/街道才构造。
        Address? address = null;
        if (!string.IsNullOrWhiteSpace(request.Province)
            && !string.IsNullOrWhiteSpace(request.City)
            && !string.IsNullOrWhiteSpace(request.Street))
        {
            address = Address.Create(request.Province!, request.City!, request.Street!);
        }

        var createResult = Customer.Create(request.Name, emailResult.Value, address);
        if (createResult.IsFailure) return createResult.Error;

        await _customerRepository.AddAsync(createResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return createResult.Value.Adapt<CustomerDto>();
    }

    private static Result<Email> TryCreateEmail(string email)
    {
        try { return Email.Create(email); }
        catch (ArgumentException ex) { return Error.Validation("customer.invalid_email", ex.Message); }
    }
}
