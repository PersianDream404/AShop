using Framwork.Bus.Query;
using Modules.Faq.Application.Contract.DTOs.Faq;

namespace Modules.Faq.Application.Contract.UseCase.Faq.Queries;

public sealed record GetFaqsQuery : IQuery<List<FaqDto>>;
