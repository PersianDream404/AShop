using Modules.Faq.Domain.Entities;
using SharedKernel.Interface.Repositories;

namespace Modules.Faq.Domain.Interface;

public interface IFaqCommandRepository : ICommandRepository<FaqEntity>
{
    Task<FaqEntity?> GetTrackedByIdAsync(long id, CancellationToken cancellationToken);
}
