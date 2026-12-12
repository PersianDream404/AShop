namespace Modules.Product.Persistence.Configuration.Products;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Product.Domain.Entities.Products;

public sealed class ProductSelectedCategoryConfiguration
    : IEntityTypeConfiguration<ProductSelectedCategory>
{
    public void Configure(EntityTypeBuilder<ProductSelectedCategory> builder)
    {
        builder.ToTable("ProductSelectedCategories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductId)
            .IsRequired();

        builder.Property(x => x.ProductCategoryId)
            .IsRequired();

        // Product relation
        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductSelectedCategories)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Category relation
        builder.HasOne(x => x.ProductCategory)
            .WithMany(x => x.ProductSelectedCategories)
            .HasForeignKey(x => x.ProductCategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        // جلوگیری از ثبت تکراری
        builder.HasIndex(x => new { x.ProductId, x.ProductCategoryId })
            .IsUnique();

        builder.HasData(
            new ProductSelectedCategory { Id = 9701, ProductId = 9601, ProductCategoryId = 9001, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9702, ProductId = 9601, ProductCategoryId = 9011, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9703, ProductId = 9602, ProductCategoryId = 9001, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9704, ProductId = 9602, ProductCategoryId = 9011, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9705, ProductId = 9603, ProductCategoryId = 9001, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9706, ProductId = 9603, ProductCategoryId = 9012, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9707, ProductId = 9604, ProductCategoryId = 9001, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9708, ProductId = 9604, ProductCategoryId = 9013, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9709, ProductId = 9605, ProductCategoryId = 9002, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9710, ProductId = 9605, ProductCategoryId = 9022, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9711, ProductId = 9606, ProductCategoryId = 9003, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9712, ProductId = 9606, ProductCategoryId = 9032, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9713, ProductId = 9607, ProductCategoryId = 9004, Status = true, Deleted = false },
            new ProductSelectedCategory { Id = 9714, ProductId = 9607, ProductCategoryId = 9041, Status = true, Deleted = false });
    }
}
