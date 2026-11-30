using FluentValidation;
using Framwork.Validation.Resources;
using Modules.Product.Application.Contract.UseCase.Products.Commands;

namespace Modules.Product.Application.UseCase.Products.Commands;

public sealed class RemoveGuestProductFavoriteCommandValidator : AbstractValidator<RemoveGuestProductFavoriteCommand>
{
    public RemoveGuestProductFavoriteCommandValidator()
    {
        RuleFor(command => command.SessionId)
            .NotEmpty()
            .WithMessage(SharedValidationMessages.Invalid);

        RuleFor(command => command.ProductId)
            .GreaterThan(0)
            .WithMessage(SharedValidationMessages.Invalid);
    }
}
