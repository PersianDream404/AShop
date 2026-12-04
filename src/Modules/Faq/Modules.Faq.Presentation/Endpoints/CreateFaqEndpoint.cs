using Ardalis.Result;
using Framwork.Bus.Command;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Faq.Application.Contract.DTOs.Faq;
using Modules.Faq.Application.Contract.UseCase.Faq.Commands;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Faq.Presentation.Endpoints;

public static class CreateFaqEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost($"{ApiInfo.Prefix}/Admin", async (
                [FromBody] FaqRequestDto request,
                [FromServices] ICommandBus commandBus,
                CancellationToken cancellationToken) =>
            {
                var result = await commandBus.Send<CreateFaqCommand, long>(
                    new CreateFaqCommand(request),
                    cancellationToken);

                if (!result.IsSuccess)
                {
                    if (result.Status == ResultStatus.Invalid)
                        return BadRequest(result.GetErrorMessage());

                    return InternalServerError("ثبت سؤال متداول با خطا مواجه شد.");
                }

                return Ok(result.Value, "سؤال متداول با موفقیت ثبت شد.");
            })
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin))
            .WithTags(ApiInfo.Tag);
        }
    }
}
