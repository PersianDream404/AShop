namespace Modules.Article.Application.Contract.DTOs.Articles;

public sealed class ArticleCategoryDto
{
    public long CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}
