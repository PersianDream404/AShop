using Infrastructure.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Contact.Application.Contract.Interface;
using Modules.Contact.Domain.Interface;
using Modules.Contact.Persistence.Context;
using Modules.Contact.Persistence.Repositories;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Contact.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddContactInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(AppSetting.ConnectionString);

        services.AddDbContext<ContactWriteDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddDbContext<ContactReadDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IModuleMigration, DbContextMigration<ContactWriteDbContext>>();
        services.AddScoped<IContactCommandRepository, ContactCommandRepository>();
        services.AddScoped<IContactQueryRepository, ContactQueryRepository>();

        return services;
    }
}
