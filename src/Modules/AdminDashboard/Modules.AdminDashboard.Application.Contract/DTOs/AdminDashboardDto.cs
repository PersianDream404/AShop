namespace Modules.AdminDashboard.Application.Contract.DTOs;

public sealed record AdminDashboardDto(
    int TotalProducts,
    decimal TotalRevenue,
    decimal TodayRevenue,
    int OrdersToday,
    IReadOnlyList<MonthlyRevenueDto> MonthlyRevenue,
    IReadOnlyList<BestSellingProductDto> BestSellingProducts,
    IReadOnlyList<RecentOrderDto> RecentOrders);

public sealed record MonthlyRevenueDto(int Year, int Month, decimal Revenue);

public sealed record BestSellingProductDto(
    long ProductId,
    string? Title,
    int QuantitySold,
    decimal Revenue);

public sealed record RecentOrderDto(
    long Id,
    decimal TotalAmount,
    int Status,
    DateTime CreatedAt);

public sealed class AdminDashboardRequestDto
{
    public int Months { get; set; } = 6;
    public int RecentOrders { get; set; } = 5;
}
