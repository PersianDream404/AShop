using FluentAssertions;
using Moq;
using Modules.Product.Application.Contract.DTOs.Products.Get;
using Modules.Product.Application.Contract.DTOs.Products.GetAll;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Commands;
using Modules.Product.Application.Contract.UseCase.Products.Queries;
using Modules.Product.Application.UseCase.Products.Commands;
using Modules.Product.Application.UseCase.Products.Queries;
using Modules.Product.Domain.Entities.Products;
using Modules.Product.Domain.Interface.Products;

namespace Ashop.UnitTest;

public sealed class ProductFavoriteTests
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

    [Fact]
    public async Task RemoveGuestFavorite_WhenFavoriteExists_DeletesFavorite()
    {
        var sessionId = Guid.NewGuid();
        var productId = 42;
        var favorite = ProductFavorite.CreateForSession(sessionId, productId).Value;
        var favoriteCommandRepository = new Mock<IProductFavoriteCommandRepository>();
        var favoriteQueryRepository = new Mock<IProductFavoriteQueryRepository>();
        favoriteQueryRepository
            .Setup(repository => repository.GetBySessionAndProductAsync(
                sessionId,
                productId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(favorite);

        var handler = new RemoveGuestProductFavoriteCommandHandler(
            favoriteCommandRepository.Object,
            favoriteQueryRepository.Object);

        var result = await handler.Handle(
            new RemoveGuestProductFavoriteCommand(sessionId, productId),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        favoriteCommandRepository.Verify(
            repository => repository.DeleteAsync(favorite, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RemoveGuestFavorite_WhenFavoriteDoesNotExist_ReturnsSuccess()
    {
        var favoriteCommandRepository = new Mock<IProductFavoriteCommandRepository>();
        var favoriteQueryRepository = new Mock<IProductFavoriteQueryRepository>();
        favoriteQueryRepository
            .Setup(repository => repository.GetBySessionAndProductAsync(
                It.IsAny<Guid>(),
                It.IsAny<long>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductFavorite?)null);

        var handler = new RemoveGuestProductFavoriteCommandHandler(
            favoriteCommandRepository.Object,
            favoriteQueryRepository.Object);

        var result = await handler.Handle(
            new RemoveGuestProductFavoriteCommand(Guid.NewGuid(), 42),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        favoriteCommandRepository.Verify(
            repository => repository.DeleteAsync(It.IsAny<ProductFavorite>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetGuestFavorites_ReturnsRepositoryProducts()
    {
        var sessionId = Guid.NewGuid();
        var products = new[]
        {
            new GetAllProductResponseDto { Id = 1, Title = "محصول اول" },
            new GetAllProductResponseDto { Id = 2, Title = "محصول دوم" }
        };
        var favoriteQueryRepository = new Mock<IProductFavoriteQueryRepository>();
        favoriteQueryRepository
            .Setup(repository => repository.GetBySessionIdAsync(
                sessionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var handler = new GetGuestProductFavoritesQueryHandler(favoriteQueryRepository.Object);

        var result = await handler.Handle(
            new GetGuestProductFavoritesQuery(sessionId),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(products);
    }

    [Fact]
    public void CreateForSession_WithInvalidSessionId_ReturnsInvalid()
    {
        var result = ProductFavorite.CreateForSession(Guid.Empty, 42);

        result.Status.Should().Be(Ardalis.Result.ResultStatus.Invalid);
    }

    [Fact]
    public void CreateForSession_WithValidValues_CreatesSessionFavorite()
    {
        var sessionId = Guid.NewGuid();

        var result = ProductFavorite.CreateForSession(sessionId, 42);

        result.IsSuccess.Should().BeTrue();
        result.Value.SessionId.Should().Be(sessionId);
        result.Value.UserId.Should().BeNull();
        result.Value.ProductId.Should().Be(42);
    }
}
