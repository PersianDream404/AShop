using Framwork.PagedList;
using Modules.Contact.Application.Contract.DTOs.Contact;

namespace Modules.Contact.Application.Contract.Interface;

public interface IContactQueryRepository
{
    Task<PagedList<ContactMessageDto>> GetAllAsync(
        ContactMessagesRequestDto request,
        CancellationToken cancellationToken);
}
