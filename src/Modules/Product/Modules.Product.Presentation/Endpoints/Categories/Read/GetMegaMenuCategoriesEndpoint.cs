using Framwork.Bus.Query;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Product.Application.Contract.DTOs.Categorys.GetAll;
using Modules.Product.Application.Contract.UseCase.Categorys.Queries;
using Modules.Product.Presentation.Endpoints.Categorys;
using SharedKernel.Interface;

namespace Modules.Product.Presentation.Endpoints.Categories.Read;

public static class GetMegaMenuCategoriesEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet($"{ApiInfo.Prefix}/MegaMenu", async (
                    [FromServices] IQueryBus queryBus,
                    CancellationToken cancellationToken) =>
                {
                    var result = await queryBus.Send<
                        GetMegaMenuCategoriesQuery,
                        IReadOnlyList<MegaMenuCategoryDto>>(
                            new GetMegaMenuCategoriesQuery(),
                            cancellationToken);

                    if (!result.IsSuccess)
                        return InternalServerError(result.GetErrorMessage());

                    return Ok(result.Value);
                })
                .WithTags(ApiInfo.Tag);
        }
    }
}
