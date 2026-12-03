using Framwork.PagedList;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.Interface;
using Modules.Article.Domain.Entities;
using Modules.Article.Persistence.Context;
using Modules.Article.Persistence.Mapper.Articles;

namespace Modules.Article.Persistence.Repositories;

public sealed class ArticleQueryRepository(ArticleReadDbContext context)
    : IArticleQueryRepository
{
    public async Task<PagedList<ArticleListItemDto>> GetAllAsync(
        ArticleListRequestDto request,
        bool includeUnpublished,
        CancellationToken cancellationToken)
    {
        var query = BuildQuery()
            .WhereIf(request.CategoryId.HasValue,
                row => row.Article.CategoryId == request.CategoryId!.Value)
            .WhereIf(!string.IsNullOrWhiteSpace(request.Q),
                row => row.Article.Title.Contains(request.Q!)
                    || row.Article.ShortDescription.Contains(request.Q!)
                    || row.Article.Slug.Contains(request.Q!))
            .WhereIf(!includeUnpublished,
                row => row.Article.IsPublish
                    && row.Article.PublishedAt.HasValue
                    && row.Article.PublishedAt.Value <= DateTime.UtcNow)
            .OrderByDescending(row => row.Article.PublishedAt ?? row.Article.CreatedAt)
            .ThenByDescending(row => row.Article.Id);

        return await query.ToPagedListAsync(
            ArticleMapper.ToListItemDto(),
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }

    public Task<ArticleResponseDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        return BuildQuery()
            .Where(row => row.Article.Id == id)
            .Select(ArticleMapper.ToDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<ArticleResponseDto?> GetBySlugAsync(
        string slug,
        bool includeUnpublished,
        CancellationToken cancellationToken)
    {
        var query = BuildQuery()
            .Where(row => row.Article.Slug == slug)
            .WhereIf(!includeUnpublished,
                row => row.Article.IsPublish
                    && row.Article.PublishedAt.HasValue
                    && row.Article.PublishedAt.Value <= DateTime.UtcNow);

        return query
            .Select(ArticleMapper.ToDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    private IQueryable<ArticleReadModel> BuildQuery()
    {
        return from article in context.Articles.AsNoTracking()
               join category in context.ProductCategories.AsNoTracking()
                   on article.CategoryId equals category.Id
               select new ArticleReadModel
               {
                   Article = article,
                   CategoryTitle = category.Title,
                   CategorySlug = category.UrlName
               };
    }
}
