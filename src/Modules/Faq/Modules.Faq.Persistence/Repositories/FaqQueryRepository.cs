using Microsoft.EntityFrameworkCore;
using Modules.Faq.Application.Contract.DTOs.Faq;
using Modules.Faq.Application.Contract.Interface;
using Modules.Faq.Persistence.Context;
using Modules.Faq.Persistence.Mapper;

namespace Modules.Faq.Persistence.Repositories;

public sealed class FaqQueryRepository(FaqReadDbContext context) : IFaqQueryRepository
{
    public Task<List<FaqDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return context.Faqs
            .AsNoTracking()
            .OrderBy(faq => faq.Id)
            .Select(FaqMapper.ToDto())
            .ToListAsync(cancellationToken);
    }
}
