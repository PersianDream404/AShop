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
        return context.Articles.SingleOrDefaultAsync(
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

    public Task<bool> CategoryExistsAsync(long categoryId, CancellationToken cancellationToken)
    {
        return context.ProductCategories.AnyAsync(
            category => category.Id == categoryId && category.Status && !category.Deleted,
            cancellationToken);
    }
}
