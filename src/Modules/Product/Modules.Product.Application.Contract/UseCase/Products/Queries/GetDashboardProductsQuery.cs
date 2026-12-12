using Framwork.Bus.Query;
using Modules.Product.Application.Contract.DTOs.Dashboard;

namespace Modules.Product.Application.Contract.UseCase.Products.Queries;

public sealed record GetDashboardProductsQuery(IReadOnlyCollection<long> ProductIds)
    : IQuery<IReadOnlyList<ProductDashboardItemDto>>;
