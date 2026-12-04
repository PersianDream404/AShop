using Modules.Contact.Domain.Enums;
using SharedKernel.Base;

namespace Modules.Contact.Domain.Entities;

public sealed class ContactMessageEntity : BaseEntityIdentity
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ContactSubject Subject { get; set; }
    public DateTime CreatedAt { get; set; }
}
