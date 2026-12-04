using SharedKernel.Base;

namespace Modules.Faq.Domain.Entities;

public sealed class FaqEntity : BaseEntityIdentity
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;

    public void UpdateFrom(FaqEntity faq)
    {
        Question = faq.Question;
        Answer = faq.Answer;
    }

    public void SoftDelete() => Deleted = true;
}
