using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Configuration;

public sealed class FooterStoreBenefitConfiguration : IEntityTypeConfiguration<FooterStoreBenefitEntity>
{
    public void Configure(EntityTypeBuilder<FooterStoreBenefitEntity> builder)
    {
        builder.ToTable("FooterStoreBenefits");
        builder.HasKey(benefit => benefit.Id);

        builder.Property(benefit => benefit.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(benefit => benefit.IconName)
            .IsRequired()
            .HasMaxLength(100);
    }
}
