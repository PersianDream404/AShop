using Framwork.Bus.Query;

namespace Modules.Product.Application.Contract.UseCase.Products.Queries;

public sealed record GetDashboardProductCountQuery : IQuery<int>;
