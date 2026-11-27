using FluentValidation;
using Framwork.Validation.Resources;
using Modules.Product.Application.Contract.UseCase.Products.Queries;

namespace Modules.Product.Application.UseCase.Products.Queries;

public sealed class GetProductFavoritesQueryValidator : AbstractValidator<GetProductFavoritesQuery>
{
    public GetProductFavoritesQueryValidator()
    {
        RuleFor(query => query.UserId)
            .GreaterThan(0)
            .WithMessage(SharedValidationMessages.Invalid);
    }
}
