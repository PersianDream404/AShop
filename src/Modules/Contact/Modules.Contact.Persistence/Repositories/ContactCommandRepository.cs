using Infrastructure.Repositories;
using Modules.Contact.Domain.Entities;
using Modules.Contact.Domain.Interface;
using Modules.Contact.Persistence.Context;

namespace Modules.Contact.Persistence.Repositories;

public sealed class ContactCommandRepository(ContactWriteDbContext context)
    : CommandRepository<ContactMessageEntity>(context), IContactCommandRepository;
