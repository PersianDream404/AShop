using Modules.Product.Application.Contract.DTOs.Products.GetAll;
using Modules.Product.Domain.Entities.Products;

namespace Modules.Product.Application.Contract.Interface.Products;

public interface IProductFavoriteQueryRepository
{
    Task<IReadOnlyList<GetAllProductResponseDto>> GetByUserIdAsync(
        long userId,
        CancellationToken cancellationToken = default);

    Task<ProductFavorite?> GetByUserAndProductAsync(
        long userId,
        long productId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GetAllProductResponseDto>> GetBySessionIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);

    Task<ProductFavorite?> GetBySessionAndProductAsync(
        Guid sessionId,
        long productId,
        CancellationToken cancellationToken = default);
}
