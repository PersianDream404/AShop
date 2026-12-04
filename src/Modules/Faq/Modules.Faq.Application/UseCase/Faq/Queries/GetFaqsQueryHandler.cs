using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Faq.Application.Contract.DTOs.Faq;
using Modules.Faq.Application.Contract.Interface;
using Modules.Faq.Application.Contract.UseCase.Faq.Queries;

namespace Modules.Faq.Application.UseCase.Faq.Queries;

public sealed class GetFaqsQueryHandler(IFaqQueryRepository queryRepository)
    : IQueryHandler<GetFaqsQuery, List<FaqDto>>
{
    public async Task<Result<List<FaqDto>>> Handle(
        GetFaqsQuery query,
        CancellationToken cancellationToken)
    {
        var faqs = await queryRepository.GetAllAsync(cancellationToken);
        return Result.Success(faqs);
    }
}
