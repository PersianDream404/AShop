using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Modules.Article.Domain.Entities;
using Modules.Article.Domain.Interface;
using Modules.Article.Persistence.Context;

namespace Modules.Article.Persistence.Repositories;

public sealed class ArticleCommandRepository(ArticleWriteDbContext context)
    : CommandRepository<ArticleEntity>(context), IArticleCommandRepository
{
    public Task<ArticleEntity?> GetTrackedByIdAsync(
        long id,
        CancellationToken cancellationToken)
    {
        return context.Articles
            .Include(article => article.ArticleCategories)
            .SingleOrDefaultAsync(
            article => article.Id == id,
            cancellationToken);
    }

    public Task<bool> SlugExistsAsync(
        string slug,
        long? excludedArticleId,
        CancellationToken cancellationToken)
    {
        return context.Articles
            .IgnoreQueryFilters()
            .AnyAsync(
            article => article.Slug == slug
                && (!excludedArticleId.HasValue || article.Id != excludedArticleId.Value),
            cancellationToken);
    }

    public async Task<bool> CategoriesExistAsync(
        IReadOnlyCollection<long> categoryIds,
        CancellationToken cancellationToken)
    {
        if (categoryIds.Count == 0 || categoryIds.Distinct().Count() != categoryIds.Count)
            return false;

        var existingCategoryCount = await context.ProductCategories.CountAsync(
            category => categoryIds.Contains(category.Id)
                && category.Status
                && !category.Deleted,
            cancellationToken);

        return existingCategoryCount == categoryIds.Count;
    }
}
