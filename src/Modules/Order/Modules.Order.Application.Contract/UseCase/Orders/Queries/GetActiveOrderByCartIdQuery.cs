using Framwork.Bus.Query;
using Modules.Order.Application.Contract.DTOs;

namespace Modules.Order.Application.Contract.UseCase.Orders.Queries;

public record GetActiveOrderByCartIdQuery(long CartId, long UserId) : IQuery<OrderDto>;
