using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Configuration;

public sealed class FooterSettingsConfiguration : IEntityTypeConfiguration<FooterSettingsEntity>
{
    public void Configure(EntityTypeBuilder<FooterSettingsEntity> builder)
    {
        builder.ToTable("FooterSettings");
        builder.HasKey(settings => settings.Id);
        builder.Property(settings => settings.Id).ValueGeneratedNever();

        builder.OwnsOne(settings => settings.Logo, logo =>
        {
            logo.Property(file => file.Url)
                .HasColumnName("LogoAddress")
                .HasMaxLength(1000);
            logo.Property(file => file.FileId)
                .HasColumnName("FileId");
        });
        builder.Property(settings => settings.Title).HasMaxLength(200);
        builder.Property(settings => settings.LandlinePhone).HasMaxLength(30);
        builder.Property(settings => settings.MobilePhone).HasMaxLength(30);
        builder.Property(settings => settings.CompanyAddress).HasMaxLength(1000);
        builder.Property(settings => settings.QuickLinksTitle).HasMaxLength(200);
        builder.Property(settings => settings.SocialNetworksTitle).HasMaxLength(200);

        builder.HasMany(settings => settings.QuickLinks)
            .WithOne(link => link.FooterSettings)
            .HasForeignKey(link => link.FooterSettingsId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(settings => settings.SocialNetworks)
            .WithOne(network => network.FooterSettings)
            .HasForeignKey(network => network.FooterSettingsId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(settings => settings.CompanyDocuments)
            .WithOne(document => document.FooterSettings)
            .HasForeignKey(document => document.FooterSettingsId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(settings => settings.StoreBenefits)
            .WithOne(benefit => benefit.FooterSettings)
            .HasForeignKey(benefit => benefit.FooterSettingsId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(new FooterSettingsEntity
        {
            Id = FooterSettingsEntity.SingletonId,
            Deleted = false,
            Status = true
        });
    }
}
