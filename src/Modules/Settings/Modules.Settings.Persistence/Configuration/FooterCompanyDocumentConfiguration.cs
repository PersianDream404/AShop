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

        builder.OwnsOne(document => document.Image, image =>
        {
            image.Property(file => file.Url)
                .HasColumnName("ImageAddress")
                .IsRequired()
                .HasMaxLength(1000);
            image.Property(file => file.FileId)
                .HasColumnName("FileId");
        });
        builder.Navigation(document => document.Image).IsRequired();

        builder.Property(document => document.Link)
            .IsRequired()
            .HasMaxLength(1000);
    }
}
