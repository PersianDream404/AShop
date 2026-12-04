using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Article.Persistence.ReadModels;

namespace Modules.Article.Persistence.Configuration;

public sealed class ProductCategoryReadModelConfiguration
    : IEntityTypeConfiguration<ProductCategoryReadModel>
{
    public void Configure(EntityTypeBuilder<ProductCategoryReadModel> builder)
    {
        builder.ToTable("ProductCategories", "Product", table => table.ExcludeFromMigrations());
        builder.HasKey(category => category.Id);

        builder.Property(category => category.Title)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(category => category.UrlName)
            .IsRequired()
            .HasMaxLength(250);
    }
}
