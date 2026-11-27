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


}
