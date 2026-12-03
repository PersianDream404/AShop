using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.Interface;
using Modules.Article.Application.Contract.UseCase.Articles.Queries;

namespace Modules.Article.Application.UseCase.Articles.Queries;

public sealed class GetArticleBySlugQueryHandler(IArticleQueryRepository queryRepository)
    : IQueryHandler<GetArticleBySlugQuery, ArticleResponseDto>
{
    public async Task<Result<ArticleResponseDto>> Handle(
        GetArticleBySlugQuery query,
        CancellationToken cancellationToken)
    {
        var article = await queryRepository.GetBySlugAsync(
            query.Slug,
            query.IncludeUnpublished,
            cancellationToken);

        return article is null
            ? Result<ArticleResponseDto>.NotFound("مقاله موردنظر پیدا نشد.")
            : Result.Success(article);
    }
}
