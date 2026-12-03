using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Context;

public sealed class SettingsWriteDbContext(DbContextOptions<BaseDbContext> options)
    : BaseDbContext(options)
{
    public DbSet<AboutUsSettingsEntity> AboutUsSettings => Set<AboutUsSettingsEntity>();
    public DbSet<GeneralSettingsEntity> GeneralSettings => Set<GeneralSettingsEntity>();
    public DbSet<FooterSettingsEntity> FooterSettings => Set<FooterSettingsEntity>();
    public DbSet<FooterQuickLinkEntity> FooterQuickLinks => Set<FooterQuickLinkEntity>();
    public DbSet<FooterSocialNetworkEntity> FooterSocialNetworks => Set<FooterSocialNetworkEntity>();
    public DbSet<FooterCompanyDocumentEntity> FooterCompanyDocuments => Set<FooterCompanyDocumentEntity>();
    public DbSet<FooterStoreBenefitEntity> FooterStoreBenefits => Set<FooterStoreBenefitEntity>();
}
