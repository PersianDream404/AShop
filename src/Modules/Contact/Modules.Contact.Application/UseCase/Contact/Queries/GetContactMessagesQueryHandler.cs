using Ardalis.Result;
using Framwork.Bus.Query;
using Framwork.PagedList;
using Modules.Contact.Application.Contract.DTOs.Contact;
using Modules.Contact.Application.Contract.Interface;
using Modules.Contact.Application.Contract.UseCase.Contact.Queries;

namespace Modules.Contact.Application.UseCase.Contact.Queries;

public sealed class GetContactMessagesQueryHandler(IContactQueryRepository queryRepository)
    : IQueryHandler<GetContactMessagesQuery, PagedList<ContactMessageDto>>
{
    public async Task<Result<PagedList<ContactMessageDto>>> Handle(
        GetContactMessagesQuery query,
        CancellationToken cancellationToken)
    {
        var messages = await queryRepository.GetAllAsync(query.Request, cancellationToken);
        return Result.Success(messages);
    }
}
