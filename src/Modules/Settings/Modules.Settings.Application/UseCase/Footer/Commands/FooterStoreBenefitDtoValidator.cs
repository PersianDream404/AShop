using FluentValidation;
using Modules.Settings.Application.Contract.DTOs.Footer;

namespace Modules.Settings.Application.UseCase.Footer.Commands;

public sealed class FooterStoreBenefitDtoValidator : AbstractValidator<FooterStoreBenefitDto>
{
    public FooterStoreBenefitDtoValidator()
    {
        RuleFor(benefit => benefit.Title)
            .NotEmpty()
            .MaximumLength(150)
            .WithMessage("عنوان مزیت فروشگاه الزامی است و نباید بیشتر از ۱۵۰ نویسه باشد.");

        RuleFor(benefit => benefit.IconName)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("نام آیکون مزیت فروشگاه الزامی است و نباید بیشتر از ۱۰۰ نویسه باشد.");
    }
}
