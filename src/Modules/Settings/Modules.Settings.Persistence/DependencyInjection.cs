using Infrastructure.Migrations;
using Infrastructure.FileReferences;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Domain.Interface;
using Modules.Settings.Persistence.Context;
using Modules.Settings.Persistence.Repositories;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Settings.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddSettingsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(AppSetting.ConnectionString);

        services.AddDbContext<SettingsWriteDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddDbContext<SettingsReadDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IModuleMigration, DbContextMigration<SettingsWriteDbContext>>();
        services.AddScoped<IFileReferenceScanner, EfFileReferenceScanner<SettingsWriteDbContext>>();
        services.AddScoped<IAboutUsSettingsCommandRepository, AboutUsSettingsCommandRepository>();
        services.AddScoped<IAboutUsSettingsQueryRepository, AboutUsSettingsQueryRepository>();
        services.AddScoped<IGeneralSettingsCommandRepository, GeneralSettingsCommandRepository>();
        services.AddScoped<IGeneralSettingsQueryRepository, GeneralSettingsQueryRepository>();
        services.AddScoped<IFooterSettingsCommandRepository, FooterSettingsCommandRepository>();
        services.AddScoped<IFooterSettingsQueryRepository, FooterSettingsQueryRepository>();

        return services;
    }
}
