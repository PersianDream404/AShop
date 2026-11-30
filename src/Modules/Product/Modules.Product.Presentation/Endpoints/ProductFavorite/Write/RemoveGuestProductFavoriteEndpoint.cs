using Framwork.Bus.Command;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Product.Application.Contract.UseCase.Products.Commands;
using SharedKernel.Interface;

namespace Modules.Product.Presentation.Endpoints.ProductFavorite.Write;

public static class RemoveGuestProductFavoriteEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete($"{ApiInfo.Prefix}/{{productId:long}}/favorite/session/{{sessionId:guid}}", async (
                long productId,
                Guid sessionId,
                [FromServices] ICommandBus commandBus,
                CancellationToken cancellationToken) =>
            {
                var result = await commandBus.Send<RemoveGuestProductFavoriteCommand, bool>(
                    new RemoveGuestProductFavoriteCommand(sessionId, productId),
                    cancellationToken);

                if (!result.IsSuccess)
                    return BadRequest(result.GetErrorMessage());

                return Ok("محصول از علاقه‌مندی‌ها حذف شد.");
            })
            .WithTags(ApiInfo.Tag);
        }
    }
}
