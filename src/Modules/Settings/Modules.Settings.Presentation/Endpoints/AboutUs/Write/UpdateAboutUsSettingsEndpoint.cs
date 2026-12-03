using Ardalis.Result;
using Framwork.Bus.Command;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Settings.Application.Contract.DTOs.AboutUs;
using Modules.Settings.Application.Contract.UseCase.AboutUs.Commands;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Settings.Presentation.Endpoints.AboutUs.Write;

public static class UpdateAboutUsSettingsEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut($"{ApiInfo.Prefix}/Admin/AboutUs", async (
                [FromBody] AboutUsSettingsDto settings,
                [FromServices] ICommandBus commandBus,
                CancellationToken cancellationToken) =>
            {
                var result = await commandBus.Send<UpdateAboutUsSettingsCommand, AboutUsSettingsDto>(
                    new UpdateAboutUsSettingsCommand(settings),
                    cancellationToken);

                if (!result.IsSuccess)
                {
                    if (result.Status == ResultStatus.Invalid)
                        return BadRequest(result.GetErrorMessage());

                    return InternalServerError(result.GetErrorMessage());
                }

                return Ok(result.Value, "صفحه درباره ما با موفقیت ذخیره شد.");
            })
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin))
            .WithTags(ApiInfo.Tag);
        }
    }
}
