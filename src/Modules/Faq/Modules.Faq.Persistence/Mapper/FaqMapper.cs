using System.Linq.Expressions;
using Modules.Faq.Application.Contract.DTOs.Faq;
using Modules.Faq.Domain.Entities;

namespace Modules.Faq.Persistence.Mapper;

public static class FaqMapper
{
    public static Expression<Func<FaqEntity, FaqDto>> ToDto()
    {
        return faq => new FaqDto
        {
            Id = faq.Id,
            Question = faq.Question,
            Answer = faq.Answer
        };
    }
}
