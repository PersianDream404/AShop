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

        builder.HasData(
            new ArticleCategoryEntity { ArticleId = 3101, CategoryId = 9001 },
            new ArticleCategoryEntity { ArticleId = 3101, CategoryId = 9011 },
            new ArticleCategoryEntity { ArticleId = 3102, CategoryId = 9001 },
            new ArticleCategoryEntity { ArticleId = 3102, CategoryId = 9011 },
            new ArticleCategoryEntity { ArticleId = 3103, CategoryId = 9001 },
            new ArticleCategoryEntity { ArticleId = 3103, CategoryId = 9012 },
            new ArticleCategoryEntity { ArticleId = 3104, CategoryId = 9002 },
            new ArticleCategoryEntity { ArticleId = 3104, CategoryId = 9022 },
            new ArticleCategoryEntity { ArticleId = 3105, CategoryId = 9003 },
            new ArticleCategoryEntity { ArticleId = 3105, CategoryId = 9032 });
    }
}
