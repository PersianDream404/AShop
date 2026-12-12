using Framwork.Bus.Query;
using Modules.Order.Application.Contract.DTOs.Dashboard;

namespace Modules.Order.Application.Contract.UseCase.Orders.Queries;

public sealed record GetOrderDashboardDataQuery(int Months, int RecentOrders)
    : IQuery<OrderDashboardDataDto>;
