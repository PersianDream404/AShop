using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.UseCase.Articles.Queries;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Article.Presentation.Endpoints.Articles.Read;

public static class GetAdminArticleByIdEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet($"{ApiInfo.Prefix}/Admin/{{id:long}}", async (
                long id,
                [FromServices] IQueryBus queryBus,
                CancellationToken cancellationToken) =>
            {
                var result = await queryBus.Send<GetArticleByIdQuery, ArticleResponseDto>(
                    new GetArticleByIdQuery(id),
                    cancellationToken);

                if (result.Status == ResultStatus.NotFound)
                    return NotFound(result.GetErrorMessage());

                if (!result.IsSuccess)
                    return InternalServerError(result.GetErrorMessage());

                return Ok(result.Value);
            })
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin))
            .WithTags(ApiInfo.Tag);
        }
    }
}
