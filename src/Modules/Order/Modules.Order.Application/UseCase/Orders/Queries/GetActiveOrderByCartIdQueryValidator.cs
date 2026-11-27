using FluentValidation;
using Framwork.Validation.Resources;
using Modules.Order.Application.Contract.UseCase.Orders.Queries;

namespace Modules.Order.Application.UseCase.Orders.Queries;

public sealed class GetActiveOrderByCartIdQueryValidator
    : AbstractValidator<GetActiveOrderByCartIdQuery>
{
    public GetActiveOrderByCartIdQueryValidator()
    {
        RuleFor(query => query.CartId)
            .GreaterThan(0)
            .WithMessage(SharedValidationMessages.Invalid);

        RuleFor(query => query.UserId)
            .GreaterThan(0)
            .WithMessage(SharedValidationMessages.Invalid);
    }
}
