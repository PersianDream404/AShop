using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Configuration;

public sealed class FooterCompanyDocumentConfiguration : IEntityTypeConfiguration<FooterCompanyDocumentEntity>
{
    public void Configure(EntityTypeBuilder<FooterCompanyDocumentEntity> builder)
    {
        builder.ToTable("FooterCompanyDocuments");
        builder.HasKey(document => document.Id);

        builder.Property(document => document.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(document => document.ImageAddress)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(document => document.Link)
            .IsRequired()
            .HasMaxLength(1000);
    }
}
