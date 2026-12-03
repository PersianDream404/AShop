using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Article.Domain.Entities;

namespace Modules.Article.Persistence.Configuration;

public sealed class ArticleCategoryConfiguration : IEntityTypeConfiguration<ArticleCategoryEntity>
{
    public void Configure(EntityTypeBuilder<ArticleCategoryEntity> builder)
    {
        builder.ToTable("ArticleCategories");
        builder.HasKey(category => new { category.ArticleId, category.CategoryId });

        builder.HasIndex(category => category.CategoryId);
    }
}
