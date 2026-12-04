using FluentValidation;
using Modules.Settings.Application.Contract.DTOs.Footer;

namespace Modules.Settings.Application.UseCase.Footer.Commands;

public sealed class FooterSocialNetworkDtoValidator : AbstractValidator<FooterSocialNetworkDto>
{
    public FooterSocialNetworkDtoValidator()
    {
        RuleFor(network => network.Type)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("نوع شبکه اجتماعی الزامی است و نباید بیشتر از ۵۰ نویسه باشد.");

        RuleFor(network => network.Logo)
            .ChildRules(logo => logo.RuleFor(file => file!.Url)
                .MaximumLength(1000)
                .WithMessage("آدرس لوگوی شبکه اجتماعی نباید بیشتر از ۱۰۰۰ نویسه باشد."));

        RuleFor(network => network.Address)
            .NotEmpty()
            .MaximumLength(1000)
            .WithMessage("آدرس شبکه اجتماعی الزامی است و نباید بیشتر از ۱۰۰۰ نویسه باشد.");

        RuleFor(network => network.Order)
            .GreaterThanOrEqualTo(0)
            .WithMessage("ترتیب شبکه اجتماعی نمی‌تواند منفی باشد.");
    }
}
