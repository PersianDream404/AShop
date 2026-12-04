using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Article.Domain.Entities;
using Modules.Article.Persistence.ReadModels;

namespace Modules.Article.Persistence.Context;

public sealed class ArticleWriteDbContext(DbContextOptions<BaseDbContext> options)
    : BaseDbContext(options)
{
    public DbSet<ArticleEntity> Articles => Set<ArticleEntity>();
    public DbSet<ArticleCategoryEntity> ArticleCategories => Set<ArticleCategoryEntity>();
    public DbSet<ProductCategoryReadModel> ProductCategories => Set<ProductCategoryReadModel>();

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


    }
}
