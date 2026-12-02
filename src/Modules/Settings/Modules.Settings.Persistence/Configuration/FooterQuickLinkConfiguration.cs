using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Configuration;

public sealed class FooterQuickLinkConfiguration : IEntityTypeConfiguration<FooterQuickLinkEntity>
{
    public void Configure(EntityTypeBuilder<FooterQuickLinkEntity> builder)
    {
        builder.ToTable("FooterQuickLinks");
        builder.HasKey(link => link.Id);

        builder.Property(link => link.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(link => link.Address)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasIndex(link => new { link.FooterSettingsId, link.Order });
    }
}
