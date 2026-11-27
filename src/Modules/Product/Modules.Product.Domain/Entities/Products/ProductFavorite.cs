using Ardalis.Result;
using SharedKernel.Base;

namespace Modules.Product.Domain.Entities.Products;

public sealed class ProductFavorite : BaseEntityEmpty
{
    private ProductFavorite()
    {
    }

    private ProductFavorite(long userId, long productId)
    {
        UserId = userId;
        ProductId = productId;
        CreatedAt = DateTime.UtcNow;
    }

    public long UserId { get; private set; }
    public long ProductId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Product Product { get; private set; } = null!;

    public static Result<ProductFavorite> Create(long userId, long productId)
    {
        if (userId <= 0)
            return Result.Invalid(new ValidationError
            {
                Identifier = nameof(userId),
                ErrorMessage = "شناسه کاربر معتبر نیست."
            });

        if (productId <= 0)
            return Result.Invalid(new ValidationError
            {
                Identifier = nameof(productId),
                ErrorMessage = "شناسه محصول معتبر نیست."
            });

        return Result.Success(new ProductFavorite(userId, productId));
    }
}
