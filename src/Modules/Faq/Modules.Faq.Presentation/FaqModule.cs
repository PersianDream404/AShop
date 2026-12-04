using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Faq.Application;
using Modules.Faq.Persistence;
using Modules.Faq.Presentation.Endpoints;
using SharedKernel.Interface;

namespace Modules.Faq.Presentation;

public sealed class FaqModule : IModule
{
    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddFaqInfrastructure(configuration);
        services.AddFaqApplicationServices();

        services.Scan(scan => scan
            .FromAssemblyOf<GetFaqsEndpoint.EndPoint>()
            .AddClasses(classes => classes.AssignableTo<IEndpoint>())
            .AsImplementedInterfaces()
            .WithSingletonLifetime());
    }
}
