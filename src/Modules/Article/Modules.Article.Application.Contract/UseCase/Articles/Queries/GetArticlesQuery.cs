using Framwork.Bus.Query;
using Framwork.PagedList;
using Modules.Article.Application.Contract.DTOs.Articles;

namespace Modules.Article.Application.Contract.UseCase.Articles.Queries;

public sealed record GetArticlesQuery(
    ArticleListRequestDto Request,
    bool IncludeUnpublished) : IQuery<PagedList<ArticleListItemDto>>;
