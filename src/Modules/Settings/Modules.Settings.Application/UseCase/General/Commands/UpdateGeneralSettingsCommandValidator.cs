using FluentValidation;
using Modules.Settings.Application.Contract.UseCase.General.Commands;

namespace Modules.Settings.Application.UseCase.General.Commands;

public sealed class UpdateGeneralSettingsCommandValidator
    : AbstractValidator<UpdateGeneralSettingsCommand>
{
    public UpdateGeneralSettingsCommandValidator()
    {
        RuleFor(command => command.Settings)
            .NotNull()
            .WithMessage("اطلاعات تنظیمات عمومی الزامی است.");

        When(command => command.Settings is not null, () =>
        {
            RuleFor(command => command.Settings.Logo)
                .ChildRules(logo => logo.RuleFor(file => file!.Url)
                    .MaximumLength(1000)
                    .WithMessage("آدرس لوگو نباید بیشتر از ۱۰۰۰ نویسه باشد."));

            RuleFor(command => command.Settings.SiteTitle)
                .NotEmpty()
                .MaximumLength(200)
                .WithMessage("عنوان سایت الزامی است و نباید بیشتر از ۲۰۰ نویسه باشد.");

            RuleFor(command => command.Settings.Description)
                .NotEmpty()
                .MaximumLength(1000)
                .WithMessage("توضیحات سایت الزامی است و نباید بیشتر از ۱۰۰۰ نویسه باشد.");
        });
    }
}
