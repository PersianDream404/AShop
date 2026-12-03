using System.Linq.Expressions;
using Modules.Article.Application.Contract.DTOs.Articles;

namespace Modules.Article.Persistence.Mapper.Articles;

public static class ArticleMapper
{
    public static Expression<Func<ArticleReadModel, ArticleResponseDto>> ToDto()
    {
        return row => new ArticleResponseDto
        {
            Id = row.Article.Id,
            Title = row.Article.Title,
            Slug = row.Article.Slug,
            ShortDescription = row.Article.ShortDescription,
            Content = row.Article.Content,
            ImageUrl = row.Article.ImageUrl,
            CategoryId = row.Article.CategoryId,
            CategoryTitle = row.CategoryTitle,
            CategorySlug = row.CategorySlug,
            CreatedAt = row.Article.CreatedAt,
            PublishedAt = row.Article.PublishedAt,
            IsPublish = row.Article.IsPublish,
            AuthorName = row.Article.AuthorName
        };
    }

    public static Expression<Func<ArticleReadModel, ArticleListItemDto>> ToListItemDto()
    {
        return row => new ArticleListItemDto
        {
            Id = row.Article.Id,
            Title = row.Article.Title,
            Slug = row.Article.Slug,
            ShortDescription = row.Article.ShortDescription,
            ImageUrl = row.Article.ImageUrl,
            CategoryId = row.Article.CategoryId,
            CategoryTitle = row.CategoryTitle,
            CategorySlug = row.CategorySlug,
            CreatedAt = row.Article.CreatedAt,
            PublishedAt = row.Article.PublishedAt,
            IsPublish = row.Article.IsPublish,
            AuthorName = row.Article.AuthorName
        };
    }
}
