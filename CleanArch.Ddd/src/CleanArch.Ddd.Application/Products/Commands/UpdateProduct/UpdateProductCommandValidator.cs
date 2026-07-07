using FluentValidation;

namespace CleanArch.Ddd.Application.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id 不能为空");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("商品名不能为空")
            .MaximumLength(200).WithMessage("商品名不能超过 200 字");
        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("描述不能超过 2000 字");
        RuleFor(x => x.ConcurrencyStamp).NotEmpty().WithMessage("并发令牌不能为空");
    }
}
