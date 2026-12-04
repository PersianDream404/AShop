using SharedKernel.Base;
using SharedKernel.Models;

namespace Modules.Article.Domain.Entities;

public sealed class ArticleEntity : BaseEntityIdentity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public FileReference? Image { get; set; }
    public ICollection<ArticleCategoryEntity> ArticleCategories { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public bool IsPublish { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public long? AuthorId { get; set; }

    public void SetCategories(IEnumerable<long> categoryIds)
    {
        ArticleCategories.Clear();
        foreach (var categoryId in categoryIds.Distinct())
            ArticleCategories.Add(new ArticleCategoryEntity { CategoryId = categoryId });
    }

    public void UpdateFrom(ArticleEntity article)
    {
        Title = article.Title;
        Slug = article.Slug;
        ShortDescription = article.ShortDescription;
        Content = article.Content;
        Image = article.Image;
        SetCategories(article.ArticleCategories.Select(category => category.CategoryId));
        PublishedAt = article.PublishedAt;
        IsPublish = article.IsPublish;
        AuthorName = article.AuthorName;
    }

    public void SoftDelete() => Deleted = true;
}
