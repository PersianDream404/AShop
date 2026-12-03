using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.UseCase.Articles.Queries;
using SharedKernel.Interface;

namespace Modules.Article.Presentation.Endpoints.Articles.Read;

public static class GetArticleBySlugEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet($"{ApiInfo.Prefix}/{{slug}}", async (
                string slug,
                [FromServices] IQueryBus queryBus,
                CancellationToken cancellationToken) =>
            {
                var result = await queryBus.Send<GetArticleBySlugQuery, ArticleResponseDto>(
                    new GetArticleBySlugQuery(slug, IncludeUnpublished: false),
                    cancellationToken);

                if (result.Status == ResultStatus.NotFound)
                    return NotFound(result.GetErrorMessage());

                if (!result.IsSuccess)
                    return InternalServerError(result.GetErrorMessage());

                return Ok(result.Value);
            })
            .WithTags(ApiInfo.Tag);
        }
    }
}
