using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Modules.Faq.Domain.Entities;
using Modules.Faq.Domain.Interface;
using Modules.Faq.Persistence.Context;

namespace Modules.Faq.Persistence.Repositories;

public sealed class FaqCommandRepository(FaqWriteDbContext context)
    : CommandRepository<FaqEntity>(context), IFaqCommandRepository
{
    public Task<FaqEntity?> GetTrackedByIdAsync(long id, CancellationToken cancellationToken)
    {
        return context.Faqs.SingleOrDefaultAsync(faq => faq.Id == id, cancellationToken);
    }
}
