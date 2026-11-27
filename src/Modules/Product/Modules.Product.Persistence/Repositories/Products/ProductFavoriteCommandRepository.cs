using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Modules.Product.Domain.Entities.Products;
using Modules.Product.Domain.Interface.Products;
using Modules.Product.Persistence.Context;

namespace Modules.Product.Persistence.Repositories.Products;

public sealed class ProductFavoriteCommandRepository
    : CommandRepository<ProductFavorite>, IProductFavoriteCommandRepository
{
    private readonly ProductWriteDbContext _productContext;

    public ProductFavoriteCommandRepository(ProductWriteDbContext context) : base(context)
    {
        _productContext = context;
    }

    public Task<ProductFavorite?> GetByUserAndProductAsync(
        long userId,
        long productId,
        CancellationToken cancellationToken = default)
    {
        return _productContext.Set<ProductFavorite>()
            .FirstOrDefaultAsync(
                favorite => favorite.UserId == userId && favorite.ProductId == productId,
                cancellationToken);
    }
}
