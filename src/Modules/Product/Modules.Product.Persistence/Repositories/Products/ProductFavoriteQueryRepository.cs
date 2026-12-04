using Modules.Product.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Product.Application.Contract.DTOs.Products.GetAll;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Domain.Entities.Products;
using Modules.Product.Persistence.Mapper.Brands;

namespace Modules.Product.Persistence.Repositories.Products;

public sealed class ProductFavoriteQueryRepository : IProductFavoriteQueryRepository
{
    private readonly ProductReadDbContext _context;

    public ProductFavoriteQueryRepository(ProductReadDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<GetAllProductResponseDto>> GetByUserIdAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<ProductFavorite>()
            .AsNoTracking()
            .Where(favorite => favorite.UserId == userId && !favorite.Product.Deleted)
            .OrderByDescending(favorite => favorite.CreatedAt)
            .ThenByDescending(favorite => favorite.Id)
            .Select(favorite => favorite.Product)
            .Select(ProductMapper.ToGetAllDto())
            .ToListAsync(cancellationToken);
    }

    public Task<ProductFavorite?> GetByUserAndProductAsync(
        long userId,
        long productId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<ProductFavorite>()
            .FirstOrDefaultAsync(
                favorite => favorite.UserId == userId && favorite.ProductId == productId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<GetAllProductResponseDto>> GetBySessionIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<ProductFavorite>()
            .AsNoTracking()
            .Where(favorite => favorite.SessionId == sessionId && !favorite.Product.Deleted)
            .OrderByDescending(favorite => favorite.CreatedAt)
            .ThenByDescending(favorite => favorite.Id)
            .Select(favorite => favorite.Product)
            .Select(ProductMapper.ToGetAllDto())
            .ToListAsync(cancellationToken);
    }

    public Task<ProductFavorite?> GetBySessionAndProductAsync(
        Guid sessionId,
        long productId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<ProductFavorite>()
            .FirstOrDefaultAsync(
                favorite => favorite.SessionId == sessionId && favorite.ProductId == productId,
                cancellationToken);
    }
}
