using Ardalis.Result;
using Framwork.Bus.Command;
using Framwork.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Modules.Contact.Application.Contract.DTOs.Contact;
using Modules.Contact.Application.Contract.UseCase.Contact.Commands;
using SharedKernel.Interface;

namespace Modules.Contact.Presentation.Endpoints;

public static class CreateContactEndpoint
{
    public sealed class EndPoint : BaseEndpoint, IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost(ApiInfo.Prefix, async (
                [FromBody] ContactRequestDto request,
                [FromServices] ICommandBus commandBus,
                CancellationToken cancellationToken) =>
            {
                var result = await commandBus.Send<CreateContactCommand, long>(
                    new CreateContactCommand(request),
                    cancellationToken);

                if (!result.IsSuccess)
                {
                    if (result.Status == ResultStatus.Invalid)
                        return BadRequest(result.GetErrorMessage());

                    return InternalServerError(result.GetErrorMessage());
                }

                return Ok(result.Value, "پیام شما با موفقیت ثبت شد.");
            })
            .WithTags(ApiInfo.Tag);
        }
    }
}
