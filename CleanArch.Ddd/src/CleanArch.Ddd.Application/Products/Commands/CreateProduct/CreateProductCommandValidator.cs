using FluentValidation;

namespace CleanArch.Ddd.Application.Products.Commands.CreateProduct;

/// <summary>
/// 创建商品命令校验器。所有校验规则集中在一处，便于维护与单元测试。
/// </summary>
public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("商品名不能为空")
            .MaximumLength(200).WithMessage("商品名不能超过 200 字");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("SKU 不能为空")
            .Length(3, 32).WithMessage("SKU 长度需在 3-32 之间")
            .Matches("^[A-Za-z0-9_-]+$").WithMessage("SKU 仅允许字母、数字、下划线、连字符");

        RuleFor(x => x.PriceAmount)
            .GreaterThanOrEqualTo(0).WithMessage("价格不能为负");

        RuleFor(x => x.PriceCurrency)
            .NotEmpty().WithMessage("货币代码不能为空")
            .Length(3).WithMessage("货币代码必须为 3 位 ISO 4217");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("库存不能为负");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("描述不能超过 2000 字");
    }
}
