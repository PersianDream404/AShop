using FluentAssertions;
using Moq;
using Modules.Product.Application.Contract.DTOs.Products.Get;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Commands;
using Modules.Product.Application.UseCase.Products.Commands;
using Modules.Product.Domain.Entities.Products;
using Modules.Product.Domain.Interface.Products;

namespace Ashop.UnitTest.Modules.Product.UseCase.Commands;

public sealed class AddGuestProductFavoriteCommandHandlerTests
{
    [Fact]
    public async Task AddGuestFavorite_WhenProductExistsAndFavoriteIsNew_AddsFavorite()
    {
        var sessionId = Guid.NewGuid();
        var productId = 42;
        var favoriteCommandRepository = new Mock<IProductFavoriteCommandRepository>();
        var favoriteQueryRepository = new Mock<IProductFavoriteQueryRepository>();
        var productQueryRepository = new Mock<IProductQueryRepository>();

        productQueryRepository
            .Setup(repository => repository.GetByIdProjectedAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetByIdProductResponseDto { Id = productId, Title = "محصول تست" });
        favoriteQueryRepository
            .Setup(repository => repository.GetBySessionAndProductAsync(
                sessionId,
                productId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductFavorite?)null);

        var handler = new AddGuestProductFavoriteCommandHandler(
            favoriteCommandRepository.Object,
            favoriteQueryRepository.Object,
            productQueryRepository.Object);

        var result = await handler.Handle(
            new AddGuestProductFavoriteCommand(sessionId, productId),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
        favoriteCommandRepository.Verify(
            repository => repository.AddAsync(
                It.Is<ProductFavorite>(favorite =>
                    favorite.SessionId == sessionId && favorite.ProductId == productId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AddGuestFavorite_WhenProductDoesNotExist_ReturnsNotFound()
    {
        var favoriteCommandRepository = new Mock<IProductFavoriteCommandRepository>();
        var favoriteQueryRepository = new Mock<IProductFavoriteQueryRepository>();
        var productQueryRepository = new Mock<IProductQueryRepository>();
        productQueryRepository
            .Setup(repository => repository.GetByIdProjectedAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((GetByIdProductResponseDto?)null);

        var handler = new AddGuestProductFavoriteCommandHandler(
            favoriteCommandRepository.Object,
            favoriteQueryRepository.Object,
            productQueryRepository.Object);

        var result = await handler.Handle(
            new AddGuestProductFavoriteCommand(Guid.NewGuid(), 99),
            CancellationToken.None);

        result.Status.Should().Be(Ardalis.Result.ResultStatus.NotFound);
        favoriteCommandRepository.Verify(
            repository => repository.AddAsync(It.IsAny<ProductFavorite>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task AddGuestFavorite_WhenFavoriteAlreadyExists_DoesNotAddAgain()
    {
        var sessionId = Guid.NewGuid();
        var productId = 42;
        var existingFavorite = ProductFavorite.CreateForSession(sessionId, productId).Value;
        var favoriteCommandRepository = new Mock<IProductFavoriteCommandRepository>();
        var favoriteQueryRepository = new Mock<IProductFavoriteQueryRepository>();
        var productQueryRepository = new Mock<IProductQueryRepository>();

        productQueryRepository
            .Setup(repository => repository.GetByIdProjectedAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetByIdProductResponseDto { Id = productId, Title = "محصول تست" });
        favoriteQueryRepository
            .Setup(repository => repository.GetBySessionAndProductAsync(
                sessionId,
                productId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingFavorite);

        var handler = new AddGuestProductFavoriteCommandHandler(
            favoriteCommandRepository.Object,
            favoriteQueryRepository.Object,
            productQueryRepository.Object);

        var result = await handler.Handle(
            new AddGuestProductFavoriteCommand(sessionId, productId),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        favoriteCommandRepository.Verify(
            repository => repository.AddAsync(It.IsAny<ProductFavorite>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

}
