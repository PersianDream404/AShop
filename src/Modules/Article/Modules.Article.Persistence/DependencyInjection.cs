using Infrastructure.Migrations;
using Infrastructure.FileReferences;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Article.Application.Contract.Interface;
using Modules.Article.Domain.Interface;
using Modules.Article.Persistence.Context;
using Modules.Article.Persistence.Repositories;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Article.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddArticleInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(AppSetting.ConnectionString);

        services.AddDbContext<ArticleWriteDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddDbContext<ArticleReadDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IModuleMigration, DbContextMigration<ArticleWriteDbContext>>();
        services.AddScoped<IFileReferenceScanner, EfFileReferenceScanner<ArticleWriteDbContext>>();
        services.AddScoped<IArticleCommandRepository, ArticleCommandRepository>();
        services.AddScoped<IArticleQueryRepository, ArticleQueryRepository>();

        return services;
    }
}
