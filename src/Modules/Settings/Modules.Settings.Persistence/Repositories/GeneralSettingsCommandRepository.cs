using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;
using Modules.Settings.Persistence.Context;

namespace Modules.Settings.Persistence.Repositories;

public sealed class GeneralSettingsCommandRepository(SettingsWriteDbContext context)
    : CommandRepository<GeneralSettingsEntity>(context), IGeneralSettingsCommandRepository
{
    public async Task ReplaceAsync(
        GeneralSettingsEntity settings,
        CancellationToken cancellationToken)
    {
        var existing = await context.GeneralSettings
            .SingleOrDefaultAsync(
                item => item.Id == GeneralSettingsEntity.SingletonId,
                cancellationToken);

        if (existing is null)
            await context.GeneralSettings.AddAsync(settings, cancellationToken);
        else
            existing.UpdateFrom(settings);

        await context.SaveChangesAsync(cancellationToken);
    }
}
