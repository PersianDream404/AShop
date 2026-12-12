using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.AdminDashboard.Application.Contract.DTOs;
using Modules.AdminDashboard.Application.Contract.UseCase;
using Modules.Order.Application.Contract.DTOs.Dashboard;
using Modules.Order.Application.Contract.UseCase.Orders.Queries;
using Modules.Product.Application.Contract.DTOs.Dashboard;
using Modules.Product.Application.Contract.UseCase.Products.Queries;

namespace Modules.AdminDashboard.Application.UseCase;

public sealed class GetAdminDashboardQueryHandler(IQueryBus queryBus)
    : IQueryHandler<GetAdminDashboardQuery, AdminDashboardDto>
{
    public async Task<Result<AdminDashboardDto>> Handle(
        GetAdminDashboardQuery query,
        CancellationToken cancellationToken)
    {
        var orderDataTask = queryBus.Send<
            GetOrderDashboardDataQuery,
            OrderDashboardDataDto>(
                new GetOrderDashboardDataQuery(
                    query.Request.Months,
                    query.Request.RecentOrders),
                cancellationToken);

        var productCountTask = queryBus.Send<GetDashboardProductCountQuery, int>(
            new GetDashboardProductCountQuery(),
            cancellationToken);

        await Task.WhenAll(orderDataTask, productCountTask);

        var orderDataResult = await orderDataTask;
        if (!orderDataResult.IsSuccess)
            return Result.Error(orderDataResult.Errors.FirstOrDefault() ?? "دریافت آمار سفارش‌ها ناموفق بود.");

        var productCountResult = await productCountTask;
        if (!productCountResult.IsSuccess)
            return Result.Error(productCountResult.Errors.FirstOrDefault() ?? "دریافت تعداد محصولات ناموفق بود.");

        var orderData = orderDataResult.Value;
        var productDetailsResult = await queryBus.Send<
            GetDashboardProductsQuery,
            IReadOnlyList<ProductDashboardItemDto>>(
                new GetDashboardProductsQuery(
                    orderData.TopSellingProducts.Select(product => product.ProductId).ToArray()),
                cancellationToken);

        if (!productDetailsResult.IsSuccess)
            return Result.Error(productDetailsResult.Errors.FirstOrDefault() ?? "دریافت اطلاعات محصولات پرفروش ناموفق بود.");

        var productTitles = productDetailsResult.Value.ToDictionary(product => product.Id, product => product.Title);
        var monthlyRevenue = orderData.MonthlyRevenue
            .Select(item => new MonthlyRevenueDto(item.Year, item.Month, item.Revenue))
            .ToArray();

        return Result.Success(new AdminDashboardDto(
            productCountResult.Value,
            orderData.TotalRevenue,
            orderData.TodayRevenue,
            orderData.OrdersToday,
            monthlyRevenue,
            orderData.TopSellingProducts
                .Select(product => new BestSellingProductDto(
                    product.ProductId,
                    productTitles.TryGetValue(product.ProductId, out var title) ? title : null,
                    product.QuantitySold,
                    product.Revenue))
                .ToArray(),
            orderData.RecentOrders
                .Select(order => new RecentOrderDto(
                    order.Id,
                    order.TotalAmount,
                    (int)order.Status,
                    order.CreatedAt))
                .ToArray()));
    }
}
