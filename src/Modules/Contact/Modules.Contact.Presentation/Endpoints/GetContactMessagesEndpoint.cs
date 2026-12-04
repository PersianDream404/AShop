using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.Extensions;
using Framwork.PagedList;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Contact.Application.Contract.DTOs.Contact;
using Modules.Contact.Application.Contract.UseCase.Contact.Queries;
using SharedKernel.Constants;
using SharedKernel.Interface;

namespace Modules.Contact.Presentation.Endpoints;

public static class GetContactMessagesEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet($"{ApiInfo.Prefix}/Admin", async (
                [AsParameters] ContactMessagesRequestDto request,
                [FromServices] IQueryBus queryBus,
                CancellationToken cancellationToken) =>
            {
                var result = await queryBus.Send<
                    GetContactMessagesQuery,
                    PagedList<ContactMessageDto>>(
                        new GetContactMessagesQuery(request),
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
