using Modules.Product.Application.Contract.DTOs.Products.GetAll;

namespace Modules.Product.Application.Contract.Interface.Products;

public interface IProductFavoriteQueryRepository
{
    Task<IReadOnlyList<GetAllProductResponseDto>> GetByUserIdAsync(
        long userId,
        CancellationToken cancellationToken = default);
}
