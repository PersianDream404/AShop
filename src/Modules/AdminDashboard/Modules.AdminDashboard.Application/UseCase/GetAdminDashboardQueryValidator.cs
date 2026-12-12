using FluentValidation;
using Modules.AdminDashboard.Application.Contract.UseCase;

namespace Modules.AdminDashboard.Application.UseCase;

public sealed class GetAdminDashboardQueryValidator : AbstractValidator<GetAdminDashboardQuery>
{
    public GetAdminDashboardQueryValidator()
    {
        RuleFor(query => query.Request.Months)
            .InclusiveBetween(1, 24)
            .WithMessage("بازهٔ نمودار باید بین ۱ تا ۲۴ ماه باشد.");

        RuleFor(query => query.Request.RecentOrders)
            .InclusiveBetween(1, 20)
            .WithMessage("تعداد سفارش‌های اخیر باید بین ۱ تا ۲۰ باشد.");
    }
}
