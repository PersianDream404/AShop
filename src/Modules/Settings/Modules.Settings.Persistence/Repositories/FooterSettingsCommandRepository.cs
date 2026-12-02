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
            .SingleOrDefaultAsync(
                item => item.Id == FooterSettingsEntity.SingletonId,
                cancellationToken);

        if (existing is null)
        {
            await context.FooterSettings.AddAsync(settings, cancellationToken);
        }
        else
        {
            existing.LogoAddress = settings.LogoAddress;
            existing.Title = settings.Title;
            existing.LandlinePhone = settings.LandlinePhone;
            existing.MobilePhone = settings.MobilePhone;
            existing.Status = settings.Status;

            foreach (var link in existing.QuickLinks)
                link.Deleted = true;
            foreach (var network in existing.SocialNetworks)
                network.Deleted = true;

            foreach (var link in settings.QuickLinks)
                existing.QuickLinks.Add(link);
            foreach (var network in settings.SocialNetworks)
                existing.SocialNetworks.Add(network);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
