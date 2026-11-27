using FluentValidation;
using Framwork.Validation.Resources;
using Modules.Product.Application.Contract.UseCase.Products.Commands;

namespace Modules.Product.Application.UseCase.Products.Commands;

public sealed class AddProductFavoriteCommandValidator : AbstractValidator<AddProductFavoriteCommand>
{
    public AddProductFavoriteCommandValidator()
    {
        RuleFor(command => command.UserId)
            .GreaterThan(0)
            .WithMessage(SharedValidationMessages.Invalid);

        RuleFor(command => command.ProductId)
            .GreaterThan(0)
            .WithMessage(SharedValidationMessages.Invalid);
    }
}
