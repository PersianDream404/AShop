using Modules.Contact.Domain.Enums;

namespace Modules.Contact.Application.Contract.DTOs.Contact;

public sealed class ContactMessageDto
{
    public long Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ContactSubject Subject { get; set; }
    public DateTime CreatedAt { get; set; }
}
