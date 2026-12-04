using Modules.Faq.Application.Contract.DTOs.Faq;

namespace Modules.Faq.Application.Contract.Interface;

public interface IFaqQueryRepository
{
    Task<List<FaqDto>> GetAllAsync(CancellationToken cancellationToken);
}
