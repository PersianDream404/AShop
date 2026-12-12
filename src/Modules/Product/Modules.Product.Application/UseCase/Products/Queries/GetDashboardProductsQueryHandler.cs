using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Product.Application.Contract.DTOs.Dashboard;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Queries;

namespace Modules.Product.Application.UseCase.Products.Queries;

public sealed class GetDashboardProductsQueryHandler(IProductQueryRepository queryRepository)
    : IQueryHandler<GetDashboardProductsQuery, IReadOnlyList<ProductDashboardItemDto>>
{
    public async Task<Result<IReadOnlyList<ProductDashboardItemDto>>> Handle(
        GetDashboardProductsQuery query,
        CancellationToken cancellationToken)
    {
        var products = await queryRepository.GetDashboardProductsByIdsAsync(
            query.ProductIds,
            cancellationToken);

        return Result.Success(products);
    }
}
