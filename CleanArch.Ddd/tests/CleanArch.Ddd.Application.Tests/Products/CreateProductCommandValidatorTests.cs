using FluentAssertions;
using CleanArch.Ddd.Application.Products.Commands.CreateProduct;

namespace CleanArch.Ddd.Application.Tests.Products;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldPass()
    {
        var command = new CreateProductCommand("iPhone", "Apple", "IP16-128", 999m, "CNY", 50);
        var result = _validator.Validate(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithInvalidSku_ShouldFail()
    {
        var command = new CreateProductCommand("iPhone", "Apple", "中文字符SKU", 999m, "CNY", 50);
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("SKU"));
    }

    [Fact]
    public void Validate_WithNegativePrice_ShouldFail()
    {
        var command = new CreateProductCommand("iPhone", "Apple", "IP16", -1m, "CNY", 50);
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
    }
}
