using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Product.Application.Contract.DTOs.Products.GetAll;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Queries;

namespace Modules.Product.Application.UseCase.Products.Queries;

public sealed class GetGuestProductFavoritesQueryHandler(
    IProductFavoriteQueryRepository favoriteQueryRepository)
    : IQueryHandler<GetGuestProductFavoritesQuery, IReadOnlyList<GetAllProductResponseDto>>
{
    public async Task<Result<IReadOnlyList<GetAllProductResponseDto>>> Handle(
        GetGuestProductFavoritesQuery query,
        CancellationToken cancellationToken)
    {
        var favorites = await favoriteQueryRepository.GetBySessionIdAsync(
            query.SessionId,
            cancellationToken);

        return Result.Success(favorites);
    }
}
