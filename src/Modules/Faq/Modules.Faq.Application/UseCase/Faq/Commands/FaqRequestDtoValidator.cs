using FluentValidation;
using Modules.Faq.Application.Contract.DTOs.Faq;

namespace Modules.Faq.Application.UseCase.Faq.Commands;

public sealed class FaqRequestDtoValidator : AbstractValidator<FaqRequestDto>
{
    public FaqRequestDtoValidator()
    {
        RuleFor(faq => faq.Question)
            .NotEmpty()
            .WithMessage("وارد کردن سؤال الزامی است.");

        RuleFor(faq => faq.Answer)
            .NotEmpty()
            .WithMessage("وارد کردن پاسخ الزامی است.");
    }
}
