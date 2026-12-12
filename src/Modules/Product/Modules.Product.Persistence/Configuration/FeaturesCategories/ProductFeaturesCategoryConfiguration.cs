namespace Modules.Product.Persistence.Configuration.FeaturesCategories;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Product.Domain.Entities.FeaturesCategories;

public sealed class ProductFeaturesCategoryConfiguration
    : IEntityTypeConfiguration<FeaturesCategory>
{
    public void Configure(EntityTypeBuilder<FeaturesCategory> builder)
    {
        builder.ToTable("ProductFeaturesCategories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.HasIndex(x => x.Title);

        builder.HasMany(x => x.ProductFeatures)
            .WithOne(x => x.ProductFeaturesCategory)
            .HasForeignKey(x => x.ProductFeaturesCategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new FeaturesCategory { Id = 9301, Title = "سخت‌افزار و پردازنده", Status = true, Deleted = false },
            new FeaturesCategory { Id = 9302, Title = "نمایشگر", Status = true, Deleted = false },
            new FeaturesCategory { Id = 9303, Title = "اتصال و شبکه", Status = true, Deleted = false },
            new FeaturesCategory { Id = 9304, Title = "پوشاک", Status = true, Deleted = false },
            new FeaturesCategory { Id = 9305, Title = "لوازم خانگی", Status = true, Deleted = false },
            new FeaturesCategory { Id = 9306, Title = "زیبایی و سلامت", Status = true, Deleted = false });
    }
}
