using FluentAssertions;
using Moq;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Commands;
using Modules.Product.Application.UseCase.Products.Commands;
using Modules.Product.Domain.Entities.Products;
using Modules.Product.Domain.Interface.Products;

namespace Ashop.UnitTest.Modules.Product.UseCase.Commands;

public sealed class RemoveGuestProductFavoriteCommandHandlerTests
{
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
}
