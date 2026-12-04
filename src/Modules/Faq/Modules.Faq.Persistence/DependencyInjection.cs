using Infrastructure.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Faq.Application.Contract.Interface;
using Modules.Faq.Domain.Interface;
using Modules.Faq.Persistence.Context;
using Modules.Faq.Persistence.Repositories;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Faq.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddFaqInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(AppSetting.ConnectionString);

        services.AddDbContext<FaqWriteDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddDbContext<FaqReadDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IModuleMigration, DbContextMigration<FaqWriteDbContext>>();
        services.AddScoped<IFaqCommandRepository, FaqCommandRepository>();
        services.AddScoped<IFaqQueryRepository, FaqQueryRepository>();

        return services;
    }
}
