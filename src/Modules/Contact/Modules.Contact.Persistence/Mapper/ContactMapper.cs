using System.Linq.Expressions;
using Modules.Contact.Application.Contract.DTOs.Contact;
using Modules.Contact.Domain.Entities;

namespace Modules.Contact.Persistence.Mapper;

public static class ContactMapper
{
    public static Expression<Func<ContactMessageEntity, ContactMessageDto>> ToDto()
    {
        return message => new ContactMessageDto
        {
            Id = message.Id,
            FullName = message.FullName,
            PhoneNumber = message.PhoneNumber,
            Message = message.Message,
            Subject = message.Subject,
            CreatedAt = message.CreatedAt
        };
    }
}
