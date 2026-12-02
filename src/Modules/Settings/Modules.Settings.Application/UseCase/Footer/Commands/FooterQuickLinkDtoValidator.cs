using FluentValidation;
using Modules.Settings.Application.Contract.DTOs.Footer;

namespace Modules.Settings.Application.UseCase.Footer.Commands;

public sealed class FooterQuickLinkDtoValidator : AbstractValidator<FooterQuickLinkDto>
{
    public FooterQuickLinkDtoValidator()
    {
        RuleFor(link => link.Title)
            .NotEmpty()
            .MaximumLength(150)
            .WithMessage("عنوان لینک الزامی است و نباید بیشتر از ۱۵۰ نویسه باشد.");

        RuleFor(link => link.Address)
            .NotEmpty()
            .MaximumLength(1000)
            .WithMessage("آدرس لینک الزامی است و نباید بیشتر از ۱۰۰۰ نویسه باشد.");

        RuleFor(link => link.Order)
            .GreaterThanOrEqualTo(0)
            .WithMessage("ترتیب لینک نمی‌تواند منفی باشد.");
    }
}
