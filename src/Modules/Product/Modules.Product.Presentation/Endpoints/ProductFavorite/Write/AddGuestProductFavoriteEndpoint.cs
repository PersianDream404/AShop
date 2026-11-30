using Framwork.Bus.Command;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Product.Application.Contract.UseCase.Products.Commands;
using SharedKernel.Interface;

namespace Modules.Product.Presentation.Endpoints.ProductFavorite.Write;

public static class AddGuestProductFavoriteEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut($"{ApiInfo.Prefix}/{{productId:long}}/favorite/session/{{sessionId:guid}}", async (
                long productId,
                Guid sessionId,
                [FromServices] ICommandBus commandBus,
                CancellationToken cancellationToken) =>
            {
                var result = await commandBus.Send<AddGuestProductFavoriteCommand, bool>(
                    new AddGuestProductFavoriteCommand(sessionId, productId),
                    cancellationToken);

                if (!result.IsSuccess)
                    return BadRequest(result.GetErrorMessage());

                return Ok("محصول به علاقه‌مندی‌ها اضافه شد.");
            })
            .WithTags(ApiInfo.Tag);
        }
    }
}
