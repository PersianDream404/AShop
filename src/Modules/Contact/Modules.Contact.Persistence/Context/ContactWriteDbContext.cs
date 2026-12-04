using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Contact.Domain.Entities;

namespace Modules.Contact.Persistence.Context;

public sealed class ContactWriteDbContext(DbContextOptions<BaseDbContext> options)
    : BaseDbContext(options)
{
    public DbSet<ContactMessageEntity> ContactMessages => Set<ContactMessageEntity>();
}
