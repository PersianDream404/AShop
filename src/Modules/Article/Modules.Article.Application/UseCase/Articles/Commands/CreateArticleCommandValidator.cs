using FluentValidation;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;

namespace Modules.Article.Application.UseCase.Articles.Commands;

public sealed class CreateArticleCommandValidator : AbstractValidator<CreateArticleCommand>
{
    public CreateArticleCommandValidator()
    {
        RuleFor(command => command.AuthorId)
            .GreaterThan(0)
            .WithMessage("شناسه نویسنده معتبر نیست.");

        RuleFor(command => command.Article)
            .NotNull()
            .SetValidator(new ArticleRequestDtoValidator());
    }
}
