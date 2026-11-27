using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Product.Application.Contract.DTOs.Products.GetAll;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Queries;

namespace Modules.Product.Application.UseCase.Products.Queries;

public sealed class GetProductFavoritesQueryHandler(
    IProductFavoriteQueryRepository favoriteQueryRepository)
    : IQueryHandler<GetProductFavoritesQuery, IReadOnlyList<GetAllProductResponseDto>>
{
    public async Task<Result<IReadOnlyList<GetAllProductResponseDto>>> Handle(
        GetProductFavoritesQuery query,
        CancellationToken cancellationToken)
    {
        var favorites = await favoriteQueryRepository.GetByUserIdAsync(
            query.UserId,
            cancellationToken);

        return Result.Success(favorites);
    }
}
