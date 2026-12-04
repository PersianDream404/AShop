using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Faq.Application.Contract.DTOs.Faq;
using Modules.Faq.Application.Contract.UseCase.Faq.Queries;
using SharedKernel.Interface;

namespace Modules.Faq.Presentation.Endpoints;

public static class GetFaqsEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet(ApiInfo.Prefix, async (
                [FromServices] IQueryBus queryBus,
                CancellationToken cancellationToken) =>
            {
                var result = await queryBus.Send<GetFaqsQuery, List<FaqDto>>(
                    new GetFaqsQuery(),
                    cancellationToken);

                if (!result.IsSuccess)
                    return InternalServerError("دریافت سؤالات متداول با خطا مواجه شد.");

                return Ok(result.Value);
            })
            .WithTags(ApiInfo.Tag);
        }
    }
}
