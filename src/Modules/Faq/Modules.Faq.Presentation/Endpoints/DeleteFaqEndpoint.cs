using Ardalis.Result;
using Framwork.Bus.Command;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Faq.Application.Contract.UseCase.Faq.Commands;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Faq.Presentation.Endpoints;

public static class DeleteFaqEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete($"{ApiInfo.Prefix}/Admin/{{id:long}}", async (
                long id,
                [FromServices] ICommandBus commandBus,
                CancellationToken cancellationToken) =>
            {
                var result = await commandBus.Send<DeleteFaqCommand, bool>(
                    new DeleteFaqCommand(id),
                    cancellationToken);

                if (result.Status == ResultStatus.NotFound)
                    return NotFound(result.GetErrorMessage());

                if (!result.IsSuccess)
                    return InternalServerError("حذف سؤال متداول با خطا مواجه شد.");

                return Ok("سؤال متداول با موفقیت حذف شد.");
            })
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin))
            .WithTags(ApiInfo.Tag);
        }
    }
}
