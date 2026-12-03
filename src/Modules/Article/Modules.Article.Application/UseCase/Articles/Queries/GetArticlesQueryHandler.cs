using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.PagedList;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.Interface;
using Modules.Article.Application.Contract.UseCase.Articles.Queries;

namespace Modules.Article.Application.UseCase.Articles.Queries;

public sealed class GetArticlesQueryHandler(IArticleQueryRepository queryRepository)
    : IQueryHandler<GetArticlesQuery, PagedList<ArticleListItemDto>>
{
    public async Task<Result<PagedList<ArticleListItemDto>>> Handle(
        GetArticlesQuery query,
        CancellationToken cancellationToken)
    {
        var articles = await queryRepository.GetAllAsync(
            query.Request,
            query.IncludeUnpublished,
            cancellationToken);

        return Result.Success(articles);
    }
}
