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

public static class GetProductFavoritesEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet($"{ApiInfo.Prefix}/favorites", async (
                HttpContext httpContext,
                [FromServices] IQueryBus queryBus,
                CancellationToken cancellationToken) =>
            {
                if (!FavoriteEndpointHelpers.TryGetUserId(httpContext, out var userId))
                    return Unauthorized();

                var result = await queryBus.Send<
                    GetProductFavoritesQuery,
                    IReadOnlyList<GetAllProductResponseDto>>(
                    new GetProductFavoritesQuery(userId),
                    cancellationToken);

                if (!result.IsSuccess)
                    return BadRequest(result.GetErrorMessage());

                return Ok(result.Value);
            })
            .RequireAuthorization()
            .WithTags(ApiInfo.Tag);
        }
    }
}
