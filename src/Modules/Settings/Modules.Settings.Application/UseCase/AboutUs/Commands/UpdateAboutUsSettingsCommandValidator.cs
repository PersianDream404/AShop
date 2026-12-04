using FluentValidation;
using Modules.Settings.Application.Contract.DTOs.AboutUs;
using Modules.Settings.Application.Contract.UseCase.AboutUs.Commands;

namespace Modules.Settings.Application.UseCase.AboutUs.Commands;

public sealed class UpdateAboutUsSettingsCommandValidator
    : AbstractValidator<UpdateAboutUsSettingsCommand>
{
    public UpdateAboutUsSettingsCommandValidator()
    {
        RuleFor(command => command.Settings)
            .NotNull()
            .WithMessage("اطلاعات صفحه درباره ما الزامی است.");

        When(command => command.Settings is not null, () =>
        {
            RuleFor(command => command.Settings.Title)
                .NotEmpty()
                .MaximumLength(200)
                .WithMessage("عنوان صفحه درباره ما الزامی است و نباید بیشتر از ۲۰۰ نویسه باشد.");

            RuleFor(command => command.Settings.Content)
                .NotEmpty()
                .WithMessage("متن صفحه درباره ما الزامی است.");

            RuleFor(command => command.Settings.Image)
                .ChildRules(image => image.RuleFor(file => file!.Url)
                    .MaximumLength(1000)
                    .WithMessage("آدرس تصویر نباید بیشتر از ۱۰۰۰ نویسه باشد."));
        });
    }
}
