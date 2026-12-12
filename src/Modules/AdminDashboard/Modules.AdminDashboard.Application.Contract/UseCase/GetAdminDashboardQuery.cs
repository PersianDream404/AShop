using Framwork.Bus.Query;
using Modules.AdminDashboard.Application.Contract.DTOs;

namespace Modules.AdminDashboard.Application.Contract.UseCase;

public sealed record GetAdminDashboardQuery(AdminDashboardRequestDto Request)
    : IQuery<AdminDashboardDto>;
