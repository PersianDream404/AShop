using Modules.Article.Domain.Entities;

namespace Modules.Article.Persistence.Mapper.Articles;

public sealed class ArticleReadModel
{
    public ArticleEntity Article { get; set; } = null!;
    public string CategoryTitle { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
}
