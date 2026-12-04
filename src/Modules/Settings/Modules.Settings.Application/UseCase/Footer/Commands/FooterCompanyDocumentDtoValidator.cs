using FluentValidation;
using Modules.Settings.Application.Contract.DTOs.Footer;

namespace Modules.Settings.Application.UseCase.Footer.Commands;

public sealed class FooterCompanyDocumentDtoValidator : AbstractValidator<FooterCompanyDocumentDto>
{
    public FooterCompanyDocumentDtoValidator()
    {
        RuleFor(document => document.Title)
            .NotEmpty()
            .MaximumLength(150)
            .WithMessage("عنوان مدرک شرکت الزامی است و نباید بیشتر از ۱۵۰ نویسه باشد.");

        RuleFor(document => document.Image)
            .NotNull()
            .WithMessage("تصویر مدرک شرکت الزامی است.");

        RuleFor(document => document.Image!.Url)
            .NotEmpty()
            .MaximumLength(1000)
            .WithMessage("آدرس تصویر مدرک شرکت الزامی است و نباید بیشتر از ۱۰۰۰ نویسه باشد.")
            .When(document => document.Image is not null);

        RuleFor(document => document.Link)
            .NotEmpty()
            .MaximumLength(1000)
            .WithMessage("لینک مدرک شرکت الزامی است و نباید بیشتر از ۱۰۰۰ نویسه باشد.");
    }
}
