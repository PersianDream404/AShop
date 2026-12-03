using Framwork.PagedList;
using Modules.Article.Application.Contract.DTOs.Articles;

namespace Modules.Article.Application.Contract.Interface;

public interface IArticleQueryRepository
{
    Task<PagedList<ArticleListItemDto>> GetAllAsync(
        ArticleListRequestDto request,
        bool includeUnpublished,
        CancellationToken cancellationToken);
    Task<ArticleResponseDto?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<ArticleResponseDto?> GetBySlugAsync(
        string slug,
        bool includeUnpublished,
        CancellationToken cancellationToken);
}
