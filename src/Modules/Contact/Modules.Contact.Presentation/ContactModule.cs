using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Contact.Application;
using Modules.Contact.Persistence;
using Modules.Contact.Presentation.Endpoints;
using SharedKernel.Interface;

namespace Modules.Contact.Presentation;

public sealed class ContactModule : IModule
{
    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddContactInfrastructure(configuration);
        services.AddContactApplicationServices();

        services.Scan(scan => scan
            .FromAssemblyOf<CreateContactEndpoint.EndPoint>()
            .AddClasses(classes => classes.AssignableTo<IEndpoint>())
            .AsImplementedInterfaces()
            .WithSingletonLifetime());
    }
}
