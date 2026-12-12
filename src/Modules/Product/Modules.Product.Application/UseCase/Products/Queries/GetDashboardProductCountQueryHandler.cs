using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Queries;

namespace Modules.Product.Application.UseCase.Products.Queries;

public sealed class GetDashboardProductCountQueryHandler(IProductQueryRepository queryRepository)
    : IQueryHandler<GetDashboardProductCountQuery, int>
{
    public async Task<Result<int>> Handle(
        GetDashboardProductCountQuery query,
        CancellationToken cancellationToken)
    {
        var count = await queryRepository.GetDashboardProductCountAsync(cancellationToken);
        return Result.Success(count);
    }
}
