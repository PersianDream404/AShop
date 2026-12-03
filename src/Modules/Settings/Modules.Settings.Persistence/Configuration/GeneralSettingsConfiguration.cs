using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Configuration;

public sealed class GeneralSettingsConfiguration : IEntityTypeConfiguration<GeneralSettingsEntity>
{
    public void Configure(EntityTypeBuilder<GeneralSettingsEntity> builder)
    {
        builder.ToTable("GeneralSettings");
        builder.HasKey(settings => settings.Id);
        builder.Property(settings => settings.Id).ValueGeneratedNever();

        builder.Property(settings => settings.LogoAddress).HasMaxLength(1000);
        builder.Property(settings => settings.SiteTitle)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(settings => settings.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasData(new GeneralSettingsEntity
        {
            Id = GeneralSettingsEntity.SingletonId,
            Deleted = false,
            Status = true,
            SiteTitle = string.Empty,
            Description = string.Empty
        });
    }
}
