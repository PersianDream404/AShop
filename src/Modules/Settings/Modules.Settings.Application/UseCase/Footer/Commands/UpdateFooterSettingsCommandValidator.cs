using FluentValidation;
using Modules.Settings.Application.Contract.UseCase.Footer.Commands;

namespace Modules.Settings.Application.UseCase.Footer.Commands;

public sealed class UpdateFooterSettingsCommandValidator
    : AbstractValidator<UpdateFooterSettingsCommand>
{
    public UpdateFooterSettingsCommandValidator()
    {
        RuleFor(command => command.Settings)
            .NotNull()
            .WithMessage("اطلاعات تنظیمات فوتر الزامی است.");

        When(command => command.Settings is not null, () =>
        {
            RuleFor(command => command.Settings.Logo)
                .ChildRules(logo => logo.RuleFor(file => file!.Url)
                    .MaximumLength(1000)
                    .WithMessage("نشانی لوگو نباید بیشتر از ۱۰۰۰ نویسه باشد."));

            RuleFor(command => command.Settings.Title)
                .MaximumLength(200)
                .WithMessage("عنوان فوتر نباید بیشتر از ۲۰۰ نویسه باشد.");

            RuleFor(command => command.Settings.LandlinePhone)
                .MaximumLength(30)
                .WithMessage("شماره تلفن ثابت نباید بیشتر از ۳۰ نویسه باشد.");

            RuleFor(command => command.Settings.MobilePhone)
                .MaximumLength(30)
                .WithMessage("شماره موبایل نباید بیشتر از ۳۰ نویسه باشد.");

            RuleFor(command => command.Settings.CompanyAddress)
                .MaximumLength(1000)
                .WithMessage("آدرس شرکت نباید بیشتر از ۱۰۰۰ نویسه باشد.");

            RuleFor(command => command.Settings.QuickLinksTitle)
                .MaximumLength(200)
                .WithMessage("عنوان فهرست دسترسی سریع نباید بیشتر از ۲۰۰ نویسه باشد.");

            RuleFor(command => command.Settings.SocialNetworksTitle)
                .MaximumLength(200)
                .WithMessage("عنوان فهرست شبکه‌های اجتماعی نباید بیشتر از ۲۰۰ نویسه باشد.");

            RuleFor(command => command.Settings.QuickLinks)
                .NotNull()
                .WithMessage("فهرست دسترسی سریع الزامی است.");

            RuleFor(command => command.Settings.SocialNetworks)
                .NotNull()
                .WithMessage("فهرست شبکه‌های اجتماعی الزامی است.");

            RuleFor(command => command.Settings.CompanyDocuments)
                .NotNull()
                .WithMessage("فهرست مدارک شرکت الزامی است.");

            RuleFor(command => command.Settings.StoreBenefits)
                .NotNull()
                .WithMessage("فهرست مزیت‌های فروشگاه الزامی است.");

            RuleForEach(command => command.Settings.QuickLinks)
                .SetValidator(new FooterQuickLinkDtoValidator());

            RuleForEach(command => command.Settings.SocialNetworks)
                .SetValidator(new FooterSocialNetworkDtoValidator());

            RuleForEach(command => command.Settings.CompanyDocuments)
                .SetValidator(new FooterCompanyDocumentDtoValidator());

            RuleForEach(command => command.Settings.StoreBenefits)
                .SetValidator(new FooterStoreBenefitDtoValidator());
        });
    }
}
