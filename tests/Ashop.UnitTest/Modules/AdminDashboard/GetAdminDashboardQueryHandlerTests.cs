using Ardalis.Result;
using FluentAssertions;
using Framwork.Bus.Query;
using Modules.AdminDashboard.Application.Contract.DTOs;
using Modules.AdminDashboard.Application.Contract.UseCase;
using Modules.AdminDashboard.Application.UseCase;
using Modules.Order.Application.Contract.DTOs.Dashboard;
using Modules.Order.Application.Contract.UseCase.Orders.Queries;
using Modules.Order.Domain.Enums;
using Modules.Product.Application.Contract.DTOs.Dashboard;
using Modules.Product.Application.Contract.UseCase.Products.Queries;
using Moq;

namespace Ashop.UnitTest.Modules.AdminDashboard;

public sealed class GetAdminDashboardQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsProductAndOrderDashboardData()
    {
        var currentMonth = DateTime.UtcNow;
        var firstMonth = new DateTime(currentMonth.Year, currentMonth.Month, 1, 0, 0, 0, DateTimeKind.Utc)
            .AddMonths(-5);
        var monthlyRevenue = Enumerable.Range(0, 6)
            .Select(offset =>
            {
                var month = firstMonth.AddMonths(offset);
                var revenue = month.Year == currentMonth.Year && month.Month == currentMonth.Month ? 100m : 0m;
                return new OrderMonthlyRevenueDto(month.Year, month.Month, revenue);
            })
            .ToArray();
        var orderData = new OrderDashboardDataDto(
            1250m,
            100m,
            4,
            monthlyRevenue,
            [new DashboardTopSellingProductDto(7, 3, 90m)],
            [new DashboardRecentOrderDto(42, 100m, OrderStatus.Paid, DateTime.UtcNow)]);
        var queryBus = new Mock<IQueryBus>();
        queryBus
            .Setup(bus => bus.Send<GetOrderDashboardDataQuery, OrderDashboardDataDto>(
                It.IsAny<GetOrderDashboardDataQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(orderData));
        queryBus
            .Setup(bus => bus.Send<GetDashboardProductCountQuery, int>(
                It.IsAny<GetDashboardProductCountQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(12));
        queryBus
            .Setup(bus => bus.Send<GetDashboardProductsQuery, IReadOnlyList<ProductDashboardItemDto>>(
                It.IsAny<GetDashboardProductsQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success<IReadOnlyList<ProductDashboardItemDto>>(
                [new ProductDashboardItemDto(7, "نمونه")]));

        var handler = new GetAdminDashboardQueryHandler(queryBus.Object);
        var result = await handler.Handle(
            new GetAdminDashboardQuery(new AdminDashboardRequestDto { Months = 6, RecentOrders = 5 }),
            CancellationToken.None);

        result.Status.Should().Be(ResultStatus.Ok);
        result.Value.TotalProducts.Should().Be(12);
        result.Value.TotalRevenue.Should().Be(1250m);
        result.Value.MonthlyRevenue.Should().HaveCount(6);
        result.Value.MonthlyRevenue
            .Single(month => month.Year == currentMonth.Year && month.Month == currentMonth.Month)
            .Revenue.Should().Be(100m);
        result.Value.BestSellingProducts.Should().ContainSingle(product =>
            product.ProductId == 7 && product.Title == "نمونه" && product.QuantitySold == 3);
        result.Value.RecentOrders.Should().ContainSingle(order => order.Id == 42);
    }
}
