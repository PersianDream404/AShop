using SharedKernel.Base;

namespace Modules.Article.Domain.Entities;

public sealed class ArticleEntity : BaseEntityIdentity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public long CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public bool IsPublish { get; set; }
    public string AuthorName { get; set; } = string.Empty;

    public void UpdateFrom(ArticleEntity article)
    {
        Title = article.Title;
        Slug = article.Slug;
        ShortDescription = article.ShortDescription;
        Content = article.Content;
        ImageUrl = article.ImageUrl;
        CategoryId = article.CategoryId;
        PublishedAt = article.PublishedAt;
        IsPublish = article.IsPublish;
        AuthorName = article.AuthorName;
    }

    public void SoftDelete() => Deleted = true;
}
