using Framwork.Bus.Query;
using Framwork.PagedList;
using Modules.Contact.Application.Contract.DTOs.Contact;

namespace Modules.Contact.Application.Contract.UseCase.Contact.Queries;

public sealed record GetContactMessagesQuery(ContactMessagesRequestDto Request)
    : IQuery<PagedList<ContactMessageDto>>;
