using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.Extensions;
using Framwork.PagedList;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.UseCase.Articles.Queries;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Article.Presentation.Endpoints.Articles.Read;

public static class GetAdminArticlesEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet($"{ApiInfo.Prefix}/Admin", async (
                [AsParameters] ArticleListRequestDto request,
                [FromServices] IQueryBus queryBus,
                CancellationToken cancellationToken) =>
            {
                var result = await queryBus.Send<
                    GetArticlesQuery,
                    PagedList<ArticleListItemDto>>(
                        new GetArticlesQuery(request, IncludeUnpublished: true),
                        cancellationToken);

                if (!result.IsSuccess)
                    return InternalServerError(result.GetErrorMessage());

                return Ok(result.Value);
            })
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin))
            .WithTags(ApiInfo.Tag);
        }
    }
}
