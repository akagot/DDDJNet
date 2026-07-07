using CleanArch.Ddd.Domain.Abstractions;
using CleanArch.Ddd.Domain.Products;
using CleanArch.Ddd.Domain.SeedWork;
using FluentAssertions;

namespace CleanArch.Ddd.Domain.Tests.Products;

public class ProductAggregateTests
{
    private static IDateTimeProvider UtcNow => new FixedDateTimeProvider(DateTimeOffset.UtcNow);

    [Fact]
    public void Create_WithValidInputs_ShouldProduceDraftProductAndEvent()
    {
        // Arrange
        var price = Money.Create(99.9m, "CNY");

        // Act
        var product = Product.Create("iPhone 16", "Apple 新机", "IP16-128", price, 100, UtcNow);

        // Assert
        product.Name.Should().Be("iPhone 16");
        product.Sku.Should().Be("IP16-128");
        product.Status.Should().Be(ProductStatus.Draft);
        product.Stock.Should().Be(100);
        product.DomainEvents.Should().ContainSingle(e => e.GetType().Name == "ProductCreatedEvent");
    }

    [Theory]
    [InlineData("", "SKU 不能为空")]
    [InlineData("AB", "SKU 长度需在 3-32 之间")]
    [InlineData("THIS_SKU_IS_WAY_TOO_LONG_FOR_THE_LIMIT", "SKU 长度需在 3-32 之间")]
    public void Create_WithInvalidSku_ShouldThrow(string sku, string expectedMessage)
    {
        var act = () => Product.Create("name", "desc", sku, Money.Create(1, "CNY"), 1, UtcNow);
        act.Should().Throw<DomainException>().WithMessage(expectedMessage);
    }

    [Fact]
    public void Create_WithNegativeStock_ShouldThrow()
    {
        var act = () => Product.Create("name", "desc", "SKU123", Money.Create(1, "CNY"), -1, UtcNow);
        act.Should().Throw<DomainException>().WithMessage("库存不能为负");
    }

    [Fact]
    public void Publish_FromDraft_ShouldEmitEventAndChangeStatus()
    {
        var product = NewDraftProduct(stock: 10);
        product.Publish(UtcNow);
        product.Status.Should().Be(ProductStatus.Available);
        product.DomainEvents.Should().Contain(e => e.GetType().Name == "ProductPublishedEvent");
    }

    [Fact]
    public void Publish_WithZeroStock_ShouldThrow()
    {
        var product = NewDraftProduct(stock: 0);
        var act = () => product.Publish(UtcNow);
        act.Should().Throw<DomainException>().WithMessage("库存为 0 不能上架");
    }

    [Fact]
    public void ChangePrice_ShouldEmitPriceChangedEvent()
    {
        var product = NewDraftProduct();
        var oldAmount = product.Price.Amount;

        product.ChangePrice(Money.Create(oldAmount + 10, product.Price.Currency), UtcNow);

        product.Price.Amount.Should().Be(oldAmount + 10);
        product.DomainEvents.Should().Contain(e => e.GetType().Name == "ProductPriceChangedEvent");
    }

    [Fact]
    public void Discontinue_AlreadyDiscontinued_ShouldThrow()
    {
        var product = NewDraftProduct();
        product.Publish(UtcNow);
        product.Discontinue("清仓", UtcNow);

        var act = () => product.Discontinue("再清仓", UtcNow);
        act.Should().Throw<DomainException>().WithMessage("商品已下架");
    }

    [Fact]
    public void AdjustStock_NegativeDelta_WhenInsufficient_ShouldThrow()
    {
        var product = NewDraftProduct(stock: 5);
        product.Publish(UtcNow);

        var act = () => product.AdjustStock(-10);
        act.Should().Throw<DomainException>().WithMessage("库存不足");
    }

    private static Product NewDraftProduct(int stock = 100) =>
        Product.Create("测试商品", "描述", "TEST001", Money.Create(10m, "CNY"), stock, UtcNow);
}

internal sealed class FixedDateTimeProvider : IDateTimeProvider
{
    public FixedDateTimeProvider(DateTimeOffset now) => UtcNow = now;
    public DateTimeOffset UtcNow { get; }
}
