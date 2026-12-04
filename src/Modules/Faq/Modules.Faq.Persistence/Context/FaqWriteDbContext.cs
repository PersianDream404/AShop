using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Faq.Domain.Entities;

namespace Modules.Faq.Persistence.Context;

public sealed class FaqWriteDbContext(DbContextOptions<BaseDbContext> options)
    : BaseDbContext(options)
{
    public DbSet<FaqEntity> Faqs => Set<FaqEntity>();
}
