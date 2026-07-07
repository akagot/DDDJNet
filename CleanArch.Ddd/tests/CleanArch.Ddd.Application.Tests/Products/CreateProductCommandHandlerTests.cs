using CleanArch.Ddd.Application.Common;
using CleanArch.Ddd.Application.Products.Commands.CreateProduct;
using CleanArch.Ddd.Domain.Abstractions;
using CleanArch.Ddd.Domain.Products;
using FluentAssertions;
using NSubstitute;

namespace CleanArch.Ddd.Application.Tests.Products;

public class CreateProductCommandHandlerTests
{
    private readonly IProductRepository _productRepository = Substitute.For<IProductRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IDateTimeProvider _dateTime = Substitute.For<IDateTimeProvider>();

    [Fact]
    public async Task Handle_WithValidCommand_ShouldCreateProductAndReturnId()
    {
        // Arrange
        _dateTime.UtcNow.Returns(DateTimeOffset.UtcNow);
        _productRepository.ExistsBySkuAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var handler = new CreateProductCommandHandler(_productRepository, _unitOfWork, _dateTime);
        var command = new CreateProductCommand("iPhone", "Apple", "IP16", 999m, "CNY", 50);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().NotBe(Guid.Empty);
        await _productRepository.Received(1).AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithDuplicatedSku_ShouldThrowConflictException()
    {
        _productRepository.ExistsBySkuAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(true);

        var handler = new CreateProductCommandHandler(_productRepository, _unitOfWork, _dateTime);
        var command = new CreateProductCommand("iPhone", "Apple", "IP16", 999m, "CNY", 50);

        var act = async () => await handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>();
    }
}
