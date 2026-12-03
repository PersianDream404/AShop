namespace Modules.Article.Persistence.ReadModels;

public sealed class ArticleCategoryReadModel
{
    public long ArticleId { get; set; }
    public long CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}
