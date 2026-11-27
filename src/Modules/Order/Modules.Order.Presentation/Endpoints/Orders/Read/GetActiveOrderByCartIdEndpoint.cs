using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Order.Application.Contract.DTOs;
using Modules.Order.Application.Contract.UseCase.Orders.Queries;
using SharedKernel.Interface;

namespace Modules.Order.Presentation.Endpoints.Orders.Read;

public static class GetActiveOrderByCartIdEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet($"{ApiInfo.Prefix}/cart/{{cartId:long}}/active", async (
                long cartId,
                HttpContext httpContext,
                [FromServices] IQueryBus queryBus,
                CancellationToken cancellationToken) =>
            {
                if (!OrderEndpointHelpers.TryGetUserId(httpContext, out var userId))
                    return Unauthorized();

                var result = await queryBus.Send<GetActiveOrderByCartIdQuery, OrderDto>(
                    new GetActiveOrderByCartIdQuery(cartId, userId),
                    cancellationToken);

                if (result.Status == ResultStatus.NotFound)
                    return NotFound(result.GetErrorMessage());

                if (result.Status == ResultStatus.Error)
                    return InternalServerError(result.GetErrorMessage());

                if (!result.IsSuccess)
                    return BadRequest(result.GetErrorMessage());

                return Ok(result.Value);
            })
            .RequireAuthorization()
            .WithTags(ApiInfo.Tag);
        }
    }
}
