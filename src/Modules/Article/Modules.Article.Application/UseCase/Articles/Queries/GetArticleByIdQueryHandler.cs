using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.Interface;
using Modules.Article.Application.Contract.UseCase.Articles.Queries;

namespace Modules.Article.Application.UseCase.Articles.Queries;

public sealed class GetArticleByIdQueryHandler(IArticleQueryRepository queryRepository)
    : IQueryHandler<GetArticleByIdQuery, ArticleResponseDto>
{
    public async Task<Result<ArticleResponseDto>> Handle(
        GetArticleByIdQuery query,
        CancellationToken cancellationToken)
    {
        var article = await queryRepository.GetByIdAsync(query.Id, cancellationToken);
        return article is null
            ? Result<ArticleResponseDto>.NotFound("مقاله موردنظر پیدا نشد.")
            : Result.Success(article);
    }
}
