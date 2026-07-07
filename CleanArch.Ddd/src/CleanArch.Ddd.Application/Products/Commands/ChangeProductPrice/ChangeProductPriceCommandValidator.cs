using FluentValidation;

namespace CleanArch.Ddd.Application.Products.Commands.ChangeProductPrice;

public sealed class ChangeProductPriceCommandValidator : AbstractValidator<ChangeProductPriceCommand>
{
    public ChangeProductPriceCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id 不能为空");
        RuleFor(x => x.NewPriceAmount).GreaterThan(0).WithMessage("价格必须大于 0");
        RuleFor(x => x.NewPriceCurrency)
            .NotEmpty().Length(3).WithMessage("货币代码必须为 3 位");
        RuleFor(x => x.ConcurrencyStamp).NotEmpty();
    }
}
