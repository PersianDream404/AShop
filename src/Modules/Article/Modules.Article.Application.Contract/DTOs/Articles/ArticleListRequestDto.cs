using Framwork.PagedList;

namespace Modules.Article.Application.Contract.DTOs.Articles;

public sealed class ArticleListRequestDto : PagedParamData
{
    public string? Q { get; set; }
    public long? CategoryId { get; set; }
}
