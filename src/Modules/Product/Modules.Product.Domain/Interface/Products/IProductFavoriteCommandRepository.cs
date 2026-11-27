using Modules.Product.Domain.Entities.Products;
using SharedKernel.Interface.Repositories;

namespace Modules.Product.Domain.Interface.Products;

public interface IProductFavoriteCommandRepository : ICommandRepository<ProductFavorite>
{

}
