using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Settings.Application.Contract.DTOs.Footer;
using Modules.Settings.Application.Contract.UseCase.Footer.Queries;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Settings.Presentation.Endpoints.Footer.Read;

public static class GetFooterSettingsAdminEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet($"{ApiInfo.Prefix}/Admin/Footer", async (
                [FromServices] IQueryBus queryBus,
                CancellationToken cancellationToken) =>
            {
                var result = await queryBus.Send<GetFooterSettingsQuery, FooterSettingsDto>(
                    new GetFooterSettingsQuery(IncludeInactive: true),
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
