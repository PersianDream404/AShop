namespace Modules.Product.Persistence.Configuration.Brands;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Product.Domain.Entities.Brands;

public sealed class ProductBrandConfiguration
    : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("ProductBrands");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.UrlName)
            .IsRequired()
            .HasMaxLength(250);

        builder.OwnsOne(x => x.Image, image =>
        {
            image.Property(file => file.Url)
                .HasColumnName("Image")
                .HasMaxLength(250);
            image.Property(file => file.FileId)
                .HasColumnName("FileId");
        });

        builder.Property(x => x.Icon)
            .HasMaxLength(250);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Title);

        builder.HasIndex(x => x.UrlName)
            .IsUnique();

        builder.HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.ProductSelectedBrands)
            .WithOne(x => x.ProductBrand)
            .HasForeignKey(x => x.ProductBrandId);
    }
}
