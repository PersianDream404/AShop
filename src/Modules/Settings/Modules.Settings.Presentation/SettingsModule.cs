using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Settings.Application;
using Modules.Settings.Persistence;
using Modules.Settings.Presentation.Endpoints.Footer.Read;
using SharedKernel.Interface;

namespace Modules.Settings.Presentation;

public sealed class SettingsModule : IModule
{
    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSettingsInfrastructure(configuration);
        services.AddSettingsApplicationServices();

        services.Scan(scan => scan
            .FromAssemblyOf<GetFooterSettingsPublicEndpoint.EndPoint>()
            .AddClasses(classes => classes.AssignableTo<IEndpoint>())
            .AsImplementedInterfaces()
            .WithSingletonLifetime());
    }
}
