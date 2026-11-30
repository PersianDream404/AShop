using FluentValidation;
using Framwork.Validation.Resources;
using Modules.Product.Application.Contract.UseCase.Products.Queries;

namespace Modules.Product.Application.UseCase.Products.Queries;

public sealed class GetGuestProductFavoritesQueryValidator : AbstractValidator<GetGuestProductFavoritesQuery>
{
    public GetGuestProductFavoritesQueryValidator()
    {
        RuleFor(query => query.SessionId)
            .NotEmpty()
            .WithMessage(SharedValidationMessages.Invalid);
    }
}
