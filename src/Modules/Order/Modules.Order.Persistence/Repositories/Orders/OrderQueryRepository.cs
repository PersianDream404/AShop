using Infrastructure.Repositories;
using Infrastructure.Extensions;
using Framwork.PagedList;
using Microsoft.EntityFrameworkCore;
using Modules.Order.Application.Contract.DTOs;
using Modules.Order.Application.Contract.DTOs.Dashboard;
using Modules.Order.Application.Contract.Interface.Orders;
using Modules.Order.Domain.Entities;
using Modules.Order.Domain.Enums;
using Modules.Order.Persistence.Context;
using Modules.Order.Persistence.Mapper.Orders;

namespace Modules.Order.Persistence.Repositories.Orders;

public class OrderQueryRepository : QueryRepository<OrderEntity>, IOrderQueryRepository
{
    private readonly OrderReadDbContext _context;

    public OrderQueryRepository(OrderReadDbContext context) : base(context)
    {
        _context = context;
    }


    public async Task<IEnumerable<OrderEntity>> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(
            _context.Orders
                .Where(o => o.ShoppingCart.UserId == userId &&o.OrderStatus==OrderStatus.PendingPayment)
                .ToList()
        );
    }

    public async Task<IEnumerable<OrderEntity>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(
            _context.Orders
                .Where(o => o.ShoppingCart.SessionId == sessionId)
                .ToList()
        );
    }

    public async Task<IEnumerable<OrderDto>> GetAllProjectedAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .Select(OrderMapper.ToGetAllDto())
            .ToListAsync(cancellationToken);
    }

    public async Task<OrderDashboardDataDto> GetDashboardDataAsync(
        int months,
        int recentOrders,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var today = now.Date;
        var tomorrow = today.AddDays(1);
        var currentMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var firstMonth = currentMonth.AddMonths(1 - months);
        var nextMonth = currentMonth.AddMonths(1);

        var revenueOrders = _context.Orders
            .AsNoTracking()
            .Where(order =>
                order.OrderStatus == OrderStatus.Paid ||
                order.OrderStatus == OrderStatus.Processing ||
                order.OrderStatus == OrderStatus.Shipped ||
                order.OrderStatus == OrderStatus.Completed);

        var totalRevenue = await revenueOrders
            .SumAsync(order => (decimal?)order.TotalAmount, cancellationToken) ?? 0m;

        var todayRevenue = await revenueOrders
            .Where(order => order.CreatedAt >= today && order.CreatedAt < tomorrow)
            .SumAsync(order => (decimal?)order.TotalAmount, cancellationToken) ?? 0m;

        var ordersToday = await _context.Orders
            .AsNoTracking()
            .CountAsync(order => order.CreatedAt >= today && order.CreatedAt < tomorrow, cancellationToken);

        var monthlyRevenueByMonth = await revenueOrders
            .Where(order => order.CreatedAt >= firstMonth && order.CreatedAt < nextMonth)
            .GroupBy(order => new { order.CreatedAt.Year, order.CreatedAt.Month })
            .Select(group => new OrderMonthlyRevenueDto(
                group.Key.Year,
                group.Key.Month,
                group.Sum(order => order.TotalAmount)))
            .ToDictionaryAsync(
                item => (item.Year, item.Month),
                item => item.Revenue,
                cancellationToken);

        var monthlyRevenue = Enumerable.Range(0, months)
            .Select(offset =>
            {
                var month = firstMonth.AddMonths(offset);
                var revenue = monthlyRevenueByMonth.TryGetValue((month.Year, month.Month), out var amount)
                    ? amount
                    : 0m;

                return new OrderMonthlyRevenueDto(month.Year, month.Month, revenue);
            })
            .ToArray();

        var topSellingProducts = await _context.OrderItems
            .AsNoTracking()
            .Where(item =>
                item.Order.OrderStatus == OrderStatus.Paid ||
                item.Order.OrderStatus == OrderStatus.Processing ||
                item.Order.OrderStatus == OrderStatus.Shipped ||
                item.Order.OrderStatus == OrderStatus.Completed)
            .GroupBy(item => item.ProductId)
            .Select(group => new
            {
                ProductId = group.Key,
                QuantitySold = group.Sum(item => item.Quantity),
                Revenue = group.Sum(item => item.TotalPrice)
            })
            .OrderByDescending(product => product.QuantitySold)
            .ThenByDescending(product => product.Revenue)
            .Take(5)
            .ToListAsync(cancellationToken);
        var topSellingProductDtos = topSellingProducts
            .Select(product => new DashboardTopSellingProductDto(
                product.ProductId,
                product.QuantitySold,
                product.Revenue))
            .ToArray();

        var latestOrders = await _context.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.CreatedAt)
            .ThenByDescending(order => order.Id)
            .Take(recentOrders)
            .Select(order => new DashboardRecentOrderDto(
                order.Id,
                order.TotalAmount,
                order.OrderStatus,
                order.CreatedAt))
            .ToListAsync(cancellationToken);

        return new OrderDashboardDataDto(
            totalRevenue,
            todayRevenue,
            ordersToday,
            monthlyRevenue,
            topSellingProductDtos,
            latestOrders);
    }

    public async Task<OrderDto?> GetByIdProjectedAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == id && o.OrderStatus == OrderStatus.PendingPayment)
            .Select(OrderMapper.ToGetByIdDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<OrderDto?> GetByUserAndOrderIdProjectedAsync(long userId, long orderId, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId && o.ShoppingCart.UserId == userId)
            .Select(OrderMapper.ToGetByIdDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedList<OrderListItemDto>> GetByUserIdPagedAsync(
        long userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Orders
            .AsNoTracking()
            .Where(o => o.ShoppingCart.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id);

        return await query.ToPagedListAsync(
            OrderMapper.ToGetUserListItemDto(),
            pageNumber,
            pageSize,
            cancellationToken);
    }

    public async Task<GetPaymentSummaryOrderDto?> GetPaymentSummaryByIdProjectedAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == id && o.OrderStatus == OrderStatus.PendingPayment)
            .Select(OrderMapper.ToGetPaymentSummaryByIdDto())
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<OrderDto?> GetByUserIdProjectedAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.ShoppingCart.UserId == id && o.OrderStatus == OrderStatus.PendingPayment)
            .Select(OrderMapper.ToGetByIdDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<OrderDto?> GetBySessionIdProjectedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.ShoppingCart.SessionId == id && o.OrderStatus == OrderStatus.PendingPayment)
            .Select(OrderMapper.ToGetByIdDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<OrderEntity?> GetByCartIdAsync(long cartId, CancellationToken cancellationToken = default)
    {
        return await
            _context.Orders
                .Where(o => o.ShoppingCartId == cartId && o.OrderStatus == OrderStatus.PendingPayment)
                .FirstOrDefaultAsync(cancellationToken);
        
    }

    public async Task<OrderDto?> GetActiveOrderByCartIdProjectedAsync(
        long cartId,
        long userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(order =>
                order.ShoppingCartId == cartId &&
                order.ShoppingCart.UserId == userId &&
                order.OrderStatus == OrderStatus.PendingPayment)
            .OrderByDescending(order => order.CreatedAt)
            .ThenByDescending(order => order.Id)
            .Select(OrderMapper.ToGetByIdDto())
            .FirstOrDefaultAsync(cancellationToken);
    }


    public async Task<decimal> GetTotalAmountByItemsAsync(long orderId)
    {
        var orderItems = await _context.OrderItems
            .Where(oi => oi.OrderId == orderId)
            .AsNoTracking()
            .Select(oi => new
            {
                oi.Quantity,
                oi.UnitPrice,
                //oi.DiscountAmount,
                //oi.DiscountPercent,
                //oi.DiscountType
            })
            .ToListAsync();

        return orderItems.Sum(item =>
        {
            decimal originalPrice = item.Quantity * item.UnitPrice;

            //if (!item.DiscountAmount.HasValue && !item.DiscountPercent.HasValue)
            //    return originalPrice;

            //if (item.DiscountType == DiscountType.Fixed)
            //    return Math.Max(0, originalPrice - item.DiscountValue.Value);

            //if (item.DiscountType == DiscountType.Percentage)
            //{
            //    var discountAmount = originalPrice * (item.DiscountValue.Value / 100m);
            // return Math.Max(0, originalPrice - discountAmount);
            //}
          //  return Math.Max(0, originalPrice - item.DiscountAmount!.Value);
              return originalPrice;
        });
    }

    public async Task<OrderTransaction?> GetOrderTransactionByIdAsync(long TransactionId, CancellationToken cancellationToken = default)
    {
        return await _context.OrderTransactions
                .AsNoTracking()
                .Where(o => o.Id == TransactionId )
                
                .FirstOrDefaultAsync(cancellationToken);
    }
}
