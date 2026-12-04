using Framwork.PagedList;
using Modules.Contact.Domain.Enums;

namespace Modules.Contact.Application.Contract.DTOs.Contact;

public sealed class ContactMessagesRequestDto : PagedParamData
{
    public string? Q { get; set; }
    public ContactSubject? Subject { get; set; }
}
