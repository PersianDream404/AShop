using Ardalis.Result;
using Framwork.Bus.Command;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Settings.Application.Contract.DTOs.General;
using Modules.Settings.Application.Contract.UseCase.General.Commands;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Settings.Presentation.Endpoints.General.Write;

public static class UpdateGeneralSettingsEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut($"{ApiInfo.Prefix}/Admin/General", async (
                [FromBody] GeneralSettingsDto settings,
                [FromServices] ICommandBus commandBus,
                CancellationToken cancellationToken) =>
            {
                var result = await commandBus.Send<UpdateGeneralSettingsCommand, GeneralSettingsDto>(
                    new UpdateGeneralSettingsCommand(settings),
                    cancellationToken);

                if (!result.IsSuccess)
                {
                    if (result.Status == ResultStatus.Invalid)
                        return BadRequest(result.GetErrorMessage());

                    return InternalServerError(result.GetErrorMessage());
                }

                return Ok(result.Value, "تنظیمات عمومی سایت با موفقیت ذخیره شد.");
            })
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin))
            .WithTags(ApiInfo.Tag);
        }
    }
}
