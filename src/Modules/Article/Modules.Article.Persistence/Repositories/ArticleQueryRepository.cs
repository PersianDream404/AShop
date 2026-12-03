using Framwork.PagedList;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.Interface;
using Modules.Article.Persistence.Context;
using Modules.Article.Persistence.Mapper.Articles;
using Modules.Article.Persistence.ReadModels;

namespace Modules.Article.Persistence.Repositories;

public sealed class ArticleQueryRepository(ArticleReadDbContext context)
    : IArticleQueryRepository
{
    public async Task<PagedList<ArticleListItemDto>> GetAllAsync(
        ArticleListRequestDto request,
        bool includeUnpublished,
        CancellationToken cancellationToken)
    {
        var query = context.Articles.AsNoTracking()
            .WhereIf(request.CategoryId.HasValue,
                article => article.ArticleCategories.Any(category =>
                    category.CategoryId == request.CategoryId!.Value))
            .WhereIf(!string.IsNullOrWhiteSpace(request.Q),
                article => article.Title.Contains(request.Q!)
                    || article.ShortDescription.Contains(request.Q!)
                    || article.Slug.Contains(request.Q!))
            .WhereIf(!includeUnpublished,
                article => article.IsPublish
                    && article.PublishedAt.HasValue
                    && article.PublishedAt.Value <= DateTime.UtcNow)
            .OrderByDescending(article => article.PublishedAt ?? article.CreatedAt)
            .ThenByDescending(article => article.Id);

        var result = await query.ToPagedListAsync(
            ArticleMapper.ToListItemDto(),
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        if (result.List.Count == 0)
            return result;

        var articlesById = result.List.ToDictionary(article => article.Id);
        var articleIds = articlesById.Keys.ToArray();
        var categories = await QueryCategories(articleIds).ToListAsync(cancellationToken);
        var mapCategory = ArticleMapper.ToCategoryDto().Compile();

        foreach (var category in categories)
            articlesById[category.ArticleId].Categories.Add(mapCategory(category));

        return result;
    }

    public async Task<ArticleResponseDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var article = await context.Articles.AsNoTracking()
            .Where(row => row.Id == id)
            .Select(ArticleMapper.ToDto())
            .FirstOrDefaultAsync(cancellationToken);

        if (article is null)
            return null;

        article.Categories = await QueryCategories([id])
            .Select(ArticleMapper.ToCategoryDto())
            .ToListAsync(cancellationToken);

        return article;
    }

    public async Task<ArticleResponseDto?> GetBySlugAsync(
        string slug,
        bool includeUnpublished,
        CancellationToken cancellationToken)
    {
        var query = context.Articles.AsNoTracking()
            .Where(row => row.Slug == slug)
            .WhereIf(!includeUnpublished,
                row => row.IsPublish
                    && row.PublishedAt.HasValue
                    && row.PublishedAt.Value <= DateTime.UtcNow);

        var article = await query
            .Select(ArticleMapper.ToDto())
            .FirstOrDefaultAsync(cancellationToken);

        if (article is null)
            return null;

        article.Categories = await QueryCategories([article.Id])
            .Select(ArticleMapper.ToCategoryDto())
            .ToListAsync(cancellationToken);

        return article;
    }

    private IQueryable<ArticleCategoryReadModel> QueryCategories(long[] articleIds)
    {
        return from articleCategory in context.ArticleCategories.AsNoTracking()
               join category in context.ProductCategories.AsNoTracking()
                   on articleCategory.CategoryId equals category.Id
               where articleIds.Contains(articleCategory.ArticleId)
               orderby category.Title
               select new ArticleCategoryReadModel
               {
                   ArticleId = articleCategory.ArticleId,
                   CategoryId = category.Id,
                   Title = category.Title,
                   Slug = category.UrlName
               };
    }
}
