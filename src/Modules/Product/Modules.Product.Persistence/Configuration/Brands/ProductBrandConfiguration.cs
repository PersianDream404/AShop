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

        builder.HasData(
            new Brand { Id = 9101, Title = "سامسونگ", UrlName = "samsung", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9102, Title = "اپل", UrlName = "apple", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9103, Title = "شیائومی", UrlName = "xiaomi", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9104, Title = "هواوی", UrlName = "huawei", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9105, Title = "لنوو", UrlName = "lenovo", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9106, Title = "ایسوس", UrlName = "asus", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9107, Title = "اچ‌پی", UrlName = "hp", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9108, Title = "دل", UrlName = "dell", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9109, Title = "سونی", UrlName = "sony", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9110, Title = "ال‌جی", UrlName = "lg", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9111, Title = "نایک", UrlName = "nike", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9112, Title = "آدیداس", UrlName = "adidas", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9113, Title = "پوما", UrlName = "puma", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9114, Title = "بوش", UrlName = "bosch", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9115, Title = "فیلیپس", UrlName = "philips", IsActive = true, Status = true, Deleted = false },
            new Brand { Id = 9116, Title = "لورآل", UrlName = "loreal", IsActive = true, Status = true, Deleted = false });
    }
}
