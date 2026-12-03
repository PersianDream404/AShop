using Ardalis.Result;
using Framwork.Bus.Command;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Article.Presentation.Endpoints.Articles.Write;

public static class UpdateArticleEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut($"{ApiInfo.Prefix}/Admin/{{id:long}}", async (
                long id,
                [FromBody] ArticleRequestDto request,
                [FromServices] ICommandBus commandBus,
                CancellationToken cancellationToken) =>
            {
                var result = await commandBus.Send<UpdateArticleCommand, bool>(
                    new UpdateArticleCommand(id, request),
                    cancellationToken);

                if (!result.IsSuccess)
                {
                    if (result.Status == ResultStatus.Invalid)
                        return BadRequest(result.GetErrorMessage());
                    if (result.Status == ResultStatus.NotFound)
                        return NotFound(result.GetErrorMessage());

                    return InternalServerError(result.GetErrorMessage());
                }

                return Ok(result.Value, "مقاله با موفقیت ویرایش شد.");
            })
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin))
            .WithTags(ApiInfo.Tag);
        }
    }
}
