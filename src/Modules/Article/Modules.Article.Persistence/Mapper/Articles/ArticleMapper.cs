using System.Linq.Expressions;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Domain.Entities;
using Modules.Article.Persistence.ReadModels;

namespace Modules.Article.Persistence.Mapper.Articles;

public static class ArticleMapper
{
    public static Expression<Func<ArticleEntity, ArticleResponseDto>> ToDto()
    {
        return row => new ArticleResponseDto
        {
            Id = row.Id,
            Title = row.Title,
            Slug = row.Slug,
            ShortDescription = row.ShortDescription,
            Content = row.Content,
            ImageUrl = row.ImageUrl,
            CreatedAt = row.CreatedAt,
            PublishedAt = row.PublishedAt,
            IsPublish = row.IsPublish,
            AuthorName = row.AuthorName,
            AuthorId = row.AuthorId
        };
    }

    public static Expression<Func<ArticleEntity, ArticleListItemDto>> ToListItemDto()
    {
        return row => new ArticleListItemDto
        {
            Id = row.Id,
            Title = row.Title,
            Slug = row.Slug,
            ShortDescription = row.ShortDescription,
            ImageUrl = row.ImageUrl,
            CreatedAt = row.CreatedAt,
            PublishedAt = row.PublishedAt,
            IsPublish = row.IsPublish,
            AuthorName = row.AuthorName,
            AuthorId = row.AuthorId
        };
    }

    public static Expression<Func<ArticleCategoryReadModel, ArticleCategoryDto>> ToCategoryDto()
    {
        return row => new ArticleCategoryDto
        {
            CategoryId = row.CategoryId,
            Title = row.Title,
            Slug = row.Slug
        };
    }
}
