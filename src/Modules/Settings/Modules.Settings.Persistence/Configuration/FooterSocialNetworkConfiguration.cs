using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Configuration;

public sealed class FooterSocialNetworkConfiguration : IEntityTypeConfiguration<FooterSocialNetworkEntity>
{
    public void Configure(EntityTypeBuilder<FooterSocialNetworkEntity> builder)
    {
        builder.ToTable("FooterSocialNetworks");
        builder.HasKey(network => network.Id);

        builder.Property(network => network.Type)
            .IsRequired()
            .HasMaxLength(50);

        builder.OwnsOne(network => network.Logo, logo =>
        {
            logo.Property(file => file.Url)
                .HasColumnName("LogoAddress")
                .HasMaxLength(1000);
            logo.Property(file => file.FileId)
                .HasColumnName("FileId");
        });

        builder.Property(network => network.Address)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasIndex(network => new { network.FooterSettingsId, network.Order });
    }
}
