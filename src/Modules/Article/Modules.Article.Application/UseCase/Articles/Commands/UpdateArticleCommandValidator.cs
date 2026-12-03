using FluentValidation;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;

namespace Modules.Article.Application.UseCase.Articles.Commands;

public sealed class UpdateArticleCommandValidator : AbstractValidator<UpdateArticleCommand>
{
    public UpdateArticleCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("شناسه مقاله معتبر نیست.");

        RuleFor(command => command.Article)
            .NotNull()
            .SetValidator(new ArticleRequestDtoValidator());
    }
}
