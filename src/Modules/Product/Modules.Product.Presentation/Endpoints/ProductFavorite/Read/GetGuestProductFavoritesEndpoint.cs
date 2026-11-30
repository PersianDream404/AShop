using Framwork.Bus.Query;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Product.Application.Contract.DTOs.Products.GetAll;
using Modules.Product.Application.Contract.UseCase.Products.Queries;
using SharedKernel.Interface;

namespace Modules.Product.Presentation.Endpoints.ProductFavorite.Read;

public static class GetGuestProductFavoritesEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet($"{ApiInfo.Prefix}/favorites/session/{{sessionId:guid}}", async (
                Guid sessionId,
                [FromServices] IQueryBus queryBus,
                CancellationToken cancellationToken) =>
            {
                var result = await queryBus.Send<
                    GetGuestProductFavoritesQuery,
                    IReadOnlyList<GetAllProductResponseDto>>(
                    new GetGuestProductFavoritesQuery(sessionId),
                    cancellationToken);

                if (!result.IsSuccess)
                    return BadRequest(result.GetErrorMessage());

                return Ok(result.Value);
            })
            .WithTags(ApiInfo.Tag);
        }
    }
}
