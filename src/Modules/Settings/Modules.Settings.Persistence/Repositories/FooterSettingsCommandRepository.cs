using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;
using Modules.Settings.Persistence.Context;

namespace Modules.Settings.Persistence.Repositories;

public sealed class FooterSettingsCommandRepository(SettingsWriteDbContext context)
    : CommandRepository<FooterSettingsEntity>(context), IFooterSettingsCommandRepository
{
    public async Task ReplaceAsync(
        FooterSettingsEntity settings,
        CancellationToken cancellationToken)
    {
        var existing = await context.FooterSettings
            .Include(item => item.QuickLinks)
            .Include(item => item.SocialNetworks)
            .Include(item => item.CompanyDocuments)
            .Include(item => item.StoreBenefits)
            .SingleOrDefaultAsync(
                item => item.Id == FooterSettingsEntity.SingletonId,
                cancellationToken);

        if (existing is null)
        {
            settings.Active();
            await context.FooterSettings.AddAsync(settings, cancellationToken);
        }
        else
        {
            existing.UpdateFrom(settings);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
