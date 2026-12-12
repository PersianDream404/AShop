using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Order.Application.Contract.DTOs.Dashboard;
using Modules.Order.Application.Contract.Interface.Orders;
using Modules.Order.Application.Contract.UseCase.Orders.Queries;

namespace Modules.Order.Application.UseCase.Orders.Queries;

public sealed class GetOrderDashboardDataQueryHandler(IOrderQueryRepository queryRepository)
    : IQueryHandler<GetOrderDashboardDataQuery, OrderDashboardDataDto>
{
    public async Task<Result<OrderDashboardDataDto>> Handle(
        GetOrderDashboardDataQuery query,
        CancellationToken cancellationToken)
    {
        var data = await queryRepository.GetDashboardDataAsync(
            query.Months,
            query.RecentOrders,
            cancellationToken);

        return Result.Success(data);
    }
}
