using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Configuration;

public sealed class AboutUsSettingsConfiguration : IEntityTypeConfiguration<AboutUsSettingsEntity>
{
    public void Configure(EntityTypeBuilder<AboutUsSettingsEntity> builder)
    {
        builder.ToTable("AboutUsSettings");
        builder.HasKey(settings => settings.Id);
        builder.Property(settings => settings.Id).ValueGeneratedNever();

        builder.Property(settings => settings.Title)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(settings => settings.Content)
            .IsRequired()
            .HasColumnType("nvarchar(max)");
        builder.OwnsOne(settings => settings.Image, image =>
        {
            image.Property(file => file.Url)
                .HasColumnName("ImageAddress")
                .HasMaxLength(1000);
            image.Property(file => file.FileId)
                .HasColumnName("FileId");
        });

        builder.HasData(new AboutUsSettingsEntity
        {
            Id = AboutUsSettingsEntity.SingletonId,
            Deleted = false,
            Status = true,
            Title = string.Empty,
            Content = string.Empty
        });
    }
}
