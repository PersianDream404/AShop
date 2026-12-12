using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.AdminDashboard.Application.Contract.DTOs;
using Modules.AdminDashboard.Application.Contract.UseCase;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.AdminDashboard.Presentation.Endpoints;

public static class GetAdminDashboardEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(ApiInfo.Prefix, async (
                    [AsParameters] AdminDashboardRequestDto request,
                    [FromServices] IQueryBus queryBus,
                    CancellationToken cancellationToken) =>
                {
                    var result = await queryBus.Send<GetAdminDashboardQuery, AdminDashboardDto>(
                        new GetAdminDashboardQuery(request),
                        cancellationToken);

                    if (result.Status == ResultStatus.Invalid)
                        return BadRequest(result.GetErrorMessage());

                    if (!result.IsSuccess)
                        return InternalServerError(result.GetErrorMessage());

                    return Ok(result.Value);
                })
                .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin))
                .WithTags(ApiInfo.Tag);
        }
    }
}
