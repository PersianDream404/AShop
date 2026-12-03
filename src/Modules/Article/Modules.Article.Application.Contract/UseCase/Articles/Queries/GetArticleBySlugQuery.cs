using Framwork.Bus.Query;
using Modules.Article.Application.Contract.DTOs.Articles;

namespace Modules.Article.Application.Contract.UseCase.Articles.Queries;

public sealed record GetArticleBySlugQuery(
    string Slug,
    bool IncludeUnpublished) : IQuery<ArticleResponseDto>;
