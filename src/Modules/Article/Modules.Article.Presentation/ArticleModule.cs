using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Article.Application;
using Modules.Article.Persistence;
using Modules.Article.Presentation.Endpoints.Articles.Write;
using SharedKernel.Interface;

namespace Modules.Article.Presentation;

public sealed class ArticleModule : IModule
{
    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddArticleInfrastructure(configuration);
        services.AddArticleApplicationServices();

        services.Scan(scan => scan
            .FromAssemblyOf<CreateArticleEndpoint.EndPoint>()
            .AddClasses(classes => classes.AssignableTo<IEndpoint>())
            .AsImplementedInterfaces()
            .WithSingletonLifetime());
    }
}
