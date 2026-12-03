using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;
using Modules.Settings.Persistence.Context;

namespace Modules.Settings.Persistence.Repositories;

public sealed class AboutUsSettingsCommandRepository(SettingsWriteDbContext context)
    : CommandRepository<AboutUsSettingsEntity>(context), IAboutUsSettingsCommandRepository
{
    public async Task ReplaceAsync(
        AboutUsSettingsEntity settings,
        CancellationToken cancellationToken)
    {
        var existing = await context.AboutUsSettings
            .SingleOrDefaultAsync(
                item => item.Id == AboutUsSettingsEntity.SingletonId,
                cancellationToken);

        if (existing is null)
            await context.AboutUsSettings.AddAsync(settings, cancellationToken);
        else
            existing.UpdateFrom(settings);

        await context.SaveChangesAsync(cancellationToken);
    }
}
