using Framwork.PagedList;
using Modules.Product.Application.Contract.DTOs.Brands.GetAll;
using Modules.Product.Application.Contract.DTOs.Products.Get;
using Modules.Product.Application.Contract.DTOs.Products.GetAll;
using Modules.Product.Application.Contract.DTOs.Dashboard;
using SharedKernel.Interface.Repositories;


namespace Modules.Product.Application.Contract.Interface.Products;

public interface IProductQueryRepository : IQueryRepository<Modules.Product.Domain.Entities.Products.Product>
{
    Task<PagedList<GetAllProductResponseDto>> GetAllAsync(GetAllProductRequestDto request,CancellationToken ct);
    Task<PagedList<GetSelectListProductResponseDto>> GetSelectListAsync(GetSelectListProductRequestDto request,CancellationToken ct);
    Task<GetByIdProductResponseDto?> GetByIdProjectedAsync(long Id, CancellationToken ct);
    Task<int> GetDashboardProductCountAsync(CancellationToken ct);
    Task<IReadOnlyList<ProductDashboardItemDto>> GetDashboardProductsByIdsAsync(
        IReadOnlyCollection<long> productIds,
        CancellationToken ct);
}
