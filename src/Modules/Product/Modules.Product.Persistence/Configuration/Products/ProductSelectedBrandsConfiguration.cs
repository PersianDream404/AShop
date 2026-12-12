namespace Modules.Product.Persistence.Configuration.Products;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Product.Domain.Entities.Products;

public sealed class ProductSelectedBrandsConfiguration
    : IEntityTypeConfiguration<ProductSelectedBrands>
{
    public void Configure(EntityTypeBuilder<ProductSelectedBrands> builder)
    {
        builder.ToTable("ProductSelectedBrands");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductId)
            .IsRequired();

        builder.Property(x => x.ProductBrandId)
            .IsRequired();

        // Product relation
        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductSelectedBrands)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Brand relation
        builder.HasOne(x => x.ProductBrand)
            .WithMany(x => x.ProductSelectedBrands)
            .HasForeignKey(x => x.ProductBrandId)
            .OnDelete(DeleteBehavior.Cascade);

        // جلوگیری از تکرار برند برای یک محصول
        builder.HasIndex(x => new { x.ProductId, x.ProductBrandId })
            .IsUnique();

        builder.HasData(
            new ProductSelectedBrands { Id = 9801, ProductId = 9601, ProductBrandId = 9102, Status = true, Deleted = false },
            new ProductSelectedBrands { Id = 9802, ProductId = 9602, ProductBrandId = 9101, Status = true, Deleted = false },
            new ProductSelectedBrands { Id = 9803, ProductId = 9603, ProductBrandId = 9106, Status = true, Deleted = false },
            new ProductSelectedBrands { Id = 9804, ProductId = 9604, ProductBrandId = 9109, Status = true, Deleted = false },
            new ProductSelectedBrands { Id = 9805, ProductId = 9605, ProductBrandId = 9111, Status = true, Deleted = false },
            new ProductSelectedBrands { Id = 9806, ProductId = 9606, ProductBrandId = 9115, Status = true, Deleted = false },
            new ProductSelectedBrands { Id = 9807, ProductId = 9607, ProductBrandId = 9116, Status = true, Deleted = false });
    }
}

public sealed class ProductSelectedColorsConfiguration
    : IEntityTypeConfiguration<ProductSelectedColors>
{
    public void Configure(EntityTypeBuilder<ProductSelectedColors> builder)
    {
        builder.ToTable("ProductSelectedColors");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductId)
            .IsRequired();

        builder.Property(x => x.ProductColorId)
            .IsRequired();

        // Product relation
        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductSelectedColors)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Color relation
        builder.HasOne(x => x.ProductColor)
            .WithMany(x => x.ProductSelectedColors)
            .HasForeignKey(x => x.ProductColorId)
            .OnDelete(DeleteBehavior.Cascade);

        // جلوگیری از تکرار برند برای یک محصول
        builder.HasIndex(x => new { x.ProductId, x.ProductColorId })
            .IsUnique();

        builder.HasData(
            new ProductSelectedColors { Id = 9901, ProductId = 9601, ProductColorId = 9201, Status = true, Deleted = false },
            new ProductSelectedColors { Id = 9902, ProductId = 9601, ProductColorId = 9202, Status = true, Deleted = false },
            new ProductSelectedColors { Id = 9903, ProductId = 9602, ProductColorId = 9201, Status = true, Deleted = false },
            new ProductSelectedColors { Id = 9904, ProductId = 9602, ProductColorId = 9206, Status = true, Deleted = false },
            new ProductSelectedColors { Id = 9905, ProductId = 9603, ProductColorId = 9204, Status = true, Deleted = false },
            new ProductSelectedColors { Id = 9906, ProductId = 9604, ProductColorId = 9201, Status = true, Deleted = false },
            new ProductSelectedColors { Id = 9907, ProductId = 9605, ProductColorId = 9201, Status = true, Deleted = false },
            new ProductSelectedColors { Id = 9908, ProductId = 9606, ProductColorId = 9202, Status = true, Deleted = false },
            new ProductSelectedColors { Id = 9909, ProductId = 9607, ProductColorId = 9202, Status = true, Deleted = false });
    }
}

public sealed class ProductSelectedFeaturesConfiguration
    : IEntityTypeConfiguration<ProductSelectedFeatures>
{
    public void Configure(EntityTypeBuilder<ProductSelectedFeatures> builder)
    {
        builder.ToTable("ProductSelectedFeatures");

        builder.HasKey(x => x.Id);

        //builder.Property(x => x.ProductId)
        //    .IsRequired();

        //builder.Property(x => x.ProductColorId)
        //    .IsRequired();

        // Product relation
        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductFeatures)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Color relation
        builder.HasOne(x => x.ProductFeaturesCategory)
            .WithMany(x => x.ProductFeatures)
            .HasForeignKey(x => x.ProductFeaturesCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ProductFeatures)
            .WithMany(x => x.ProductSelectedFeatures)
            .HasForeignKey(x => x.ProductFeaturesId)
            .OnDelete(DeleteBehavior.Restrict);

        // جلوگیری از تکرار برند برای یک محصول
        //builder.HasIndex(x => new { x.ProductId, x.ProductColorId })
        //    .IsUnique();

        builder.HasData(
            new ProductSelectedFeatures { Id = 10001, ProductId = 9601, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9403, FeatureValue = "128 گیگابایت", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10002, ProductId = 9601, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9404, FeatureValue = "iOS", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10003, ProductId = 9601, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9405, FeatureValue = "6.1 اینچ", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10004, ProductId = 9602, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9402, FeatureValue = "8 گیگابایت", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10005, ProductId = 9602, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9403, FeatureValue = "256 گیگابایت", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10006, ProductId = 9602, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9404, FeatureValue = "Android", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10007, ProductId = 9603, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9401, FeatureValue = "Intel Core i5", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10008, ProductId = 9603, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9402, FeatureValue = "16 گیگابایت", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10009, ProductId = 9603, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9403, FeatureValue = "512 گیگابایت", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10010, ProductId = 9603, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9405, FeatureValue = "15.6 اینچ", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10011, ProductId = 9603, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9406, FeatureValue = "Full HD", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10012, ProductId = 9604, ProductFeaturesCategoryId = 9303, ProductFeaturesId = 9408, FeatureValue = "Bluetooth", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10013, ProductId = 9605, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9409, FeatureValue = "L", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10014, ProductId = 9605, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9410, FeatureValue = "پنبه", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10015, ProductId = 9605, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9411, FeatureValue = "مردانه", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10016, ProductId = 9606, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9412, FeatureValue = "1500 وات", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10017, ProductId = 9606, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9413, FeatureValue = "1.5 لیتر", Status = true, Deleted = false },
            new ProductSelectedFeatures { Id = 10018, ProductId = 9607, ProductFeaturesCategoryId = 9306, ProductFeaturesId = 9414, FeatureValue = "خشک", Status = true, Deleted = false });
    }
}