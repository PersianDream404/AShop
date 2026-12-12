using Modules.Order.Domain.Enums;

namespace Modules.Order.Application.Contract.DTOs.Dashboard;

public sealed record OrderDashboardDataDto(
    decimal TotalRevenue,
    decimal TodayRevenue,
    int OrdersToday,
    IReadOnlyList<OrderMonthlyRevenueDto> MonthlyRevenue,
    IReadOnlyList<DashboardTopSellingProductDto> TopSellingProducts,
    IReadOnlyList<DashboardRecentOrderDto> RecentOrders);

public sealed record OrderMonthlyRevenueDto(int Year, int Month, decimal Revenue);

public sealed record DashboardTopSellingProductDto(
    long ProductId,
    int QuantitySold,
    decimal Revenue);

public sealed record DashboardRecentOrderDto(
    long Id,
    decimal TotalAmount,
    OrderStatus Status,
    DateTime CreatedAt);
