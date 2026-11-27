using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Order.Application.Contract.DTOs;
using Modules.Order.Application.Contract.Interface.Orders;
using Modules.Order.Application.Contract.Resources.Orders;
using Modules.Order.Application.Contract.UseCase.Orders.Queries;

namespace Modules.Order.Application.UseCase.Orders.Queries;

public sealed class GetActiveOrderByCartIdQueryHandler(IOrderQueryRepository orderQueryRepository)
    : IQueryHandler<GetActiveOrderByCartIdQuery, OrderDto>
{
    public async Task<Result<OrderDto>> Handle(
        GetActiveOrderByCartIdQuery query,
        CancellationToken cancellationToken)
    {
        var order = await orderQueryRepository.GetActiveOrderByCartIdProjectedAsync(
            query.CartId,
            query.UserId,
            cancellationToken);

        return order is null
            ? Result.NotFound(OrderValidationMessages.OrderNotFound)
            : Result.Success(order);
    }
}
