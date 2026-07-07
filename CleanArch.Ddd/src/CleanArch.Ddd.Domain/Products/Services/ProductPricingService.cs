using CleanArch.Ddd.Domain.Abstractions;
using CleanArch.Ddd.Domain.SeedWork;

namespace CleanArch.Ddd.Domain.Products.Services;

/// <summary>
/// 领域服务：商品定价策略。
/// 当某个领域规则需要跨多个聚合或依赖外部抽象（如时间）时，封装为领域服务，
/// 而不是塞进单个聚合根。这是 DDD 区别于"贫血模型"的关键。
/// </summary>
public sealed class ProductPricingService
{
    private readonly IDateTimeProvider _dateTimeProvider;

    public ProductPricingService(IDateTimeProvider dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
    }

    /// <summary>
    /// 批量折扣计算。返回折扣后价格。
    /// </summary>
    public Money ApplyBulkDiscount(Money original, int quantity, decimal discountRate)
    {
        DomainException.When(quantity <= 0, "数量必须大于 0", "PRICING_QTY_INVALID");
        DomainException.When(discountRate is < 0 or > 1, "折扣率应在 [0, 1] 区间", "PRICING_RATE_INVALID");

        if (quantity < 10)
        {
            return original;
        }

        var discounted = original.Amount * (1 - discountRate);
        return Money.Create(discounted, original.Currency);
    }

    /// <summary>
    /// 计算订单总价（商品 × 数量）。
    /// </summary>
    public Money CalculateTotal(Money unitPrice, int quantity)
    {
        DomainException.When(quantity <= 0, "数量必须大于 0", "PRICING_QTY_INVALID");
        return unitPrice.Multiply(quantity);
    }
}
