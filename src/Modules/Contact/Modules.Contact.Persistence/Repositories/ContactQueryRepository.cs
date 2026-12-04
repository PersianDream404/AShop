using Framwork.PagedList;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Modules.Contact.Application.Contract.DTOs.Contact;
using Modules.Contact.Application.Contract.Interface;
using Modules.Contact.Persistence.Context;
using Modules.Contact.Persistence.Mapper;

namespace Modules.Contact.Persistence.Repositories;

public sealed class ContactQueryRepository(ContactReadDbContext context)
    : IContactQueryRepository
{
    public Task<PagedList<ContactMessageDto>> GetAllAsync(
        ContactMessagesRequestDto request,
        CancellationToken cancellationToken)
    {
        var query = context.ContactMessages
            .AsNoTracking()
            .WhereIf(!string.IsNullOrWhiteSpace(request.Q),
                message => message.FullName.Contains(request.Q!)
                    || message.PhoneNumber.Contains(request.Q!)
                    || message.Message.Contains(request.Q!))
            .WhereIf(request.Subject.HasValue,
                message => message.Subject == request.Subject!.Value)
            .OrderByDescending(message => message.CreatedAt)
            .ThenByDescending(message => message.Id);

        return query.ToPagedListAsync(
            ContactMapper.ToDto(),
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
