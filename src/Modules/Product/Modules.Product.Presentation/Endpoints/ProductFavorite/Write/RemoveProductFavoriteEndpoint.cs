using Framwork.Bus.Command;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Product.Application.Contract.UseCase.Products.Commands;
using SharedKernel.Interface;

namespace Modules.Product.Presentation.Endpoints.ProductFavorite.Write;

public static class RemoveProductFavoriteEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete($"{ApiInfo.Prefix}/{{productId:long}}/favorite", async (
                long productId,
                HttpContext httpContext,
                [FromServices] ICommandBus commandBus,
                CancellationToken cancellationToken) =>
            {
                if (!FavoriteEndpointHelpers.TryGetUserId(httpContext, out var userId))
                    return Unauthorized();

                var result = await commandBus.Send<RemoveProductFavoriteCommand, bool>(
                    new RemoveProductFavoriteCommand(userId, productId),
                    cancellationToken);

                if (!result.IsSuccess)
                    return BadRequest(result.GetErrorMessage());

                return Ok("محصول از علاقه‌مندی‌ها حذف شد.");
            })
            .RequireAuthorization()
            .WithTags(ApiInfo.Tag);
        }
    }
}
