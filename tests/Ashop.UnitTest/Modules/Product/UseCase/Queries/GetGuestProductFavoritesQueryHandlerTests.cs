using FluentAssertions;
using Moq;
using Modules.Product.Application.Contract.DTOs.Products.GetAll;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Queries;
using Modules.Product.Application.UseCase.Products.Queries;

namespace Ashop.UnitTest.Modules.Product.UseCase.Queries;

public sealed class GetGuestProductFavoritesQueryHandlerTests
{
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
}
