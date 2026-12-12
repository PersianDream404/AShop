using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.AdminDashboard.Application;
using Modules.AdminDashboard.Presentation.Endpoints;
using SharedKernel.Interface;

namespace Modules.AdminDashboard.Presentation;

public sealed class AdminDashboardModule : IModule
{
    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAdminDashboardApplication();
        services.Scan(scan => scan
            .FromAssemblyOf<GetAdminDashboardEndpoint.EndPoint>()
            .AddClasses(classes => classes.AssignableTo<IEndpoint>())
            .AsImplementedInterfaces()
            .WithSingletonLifetime());
    }
}
