using Ardalis.Result;
using SharedKernel.Base;

namespace Modules.Product.Domain.Entities.Products;

public sealed class ProductFavorite : BaseEntityEmpty
{
    private ProductFavorite()
    {
    }

    private ProductFavorite(long? userId, Guid? sessionId, long productId)
    {
        UserId = userId;
        SessionId = sessionId;
        ProductId = productId;
        CreatedAt = DateTime.UtcNow;
    }

    public long? UserId { get; private set; }
    public Guid? SessionId { get; private set; }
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

        return Result.Success(new ProductFavorite(userId, null, productId));
    }

    public static Result<ProductFavorite> CreateForSession(Guid sessionId, long productId)
    {
        if (sessionId == Guid.Empty)
            return Result.Invalid(new ValidationError
            {
                Identifier = nameof(sessionId),
                ErrorMessage = "شناسه نشست معتبر نیست."
            });

        if (productId <= 0)
            return Result.Invalid(new ValidationError
            {
                Identifier = nameof(productId),
                ErrorMessage = "شناسه محصول معتبر نیست."
            });

        return Result.Success(new ProductFavorite(null, sessionId, productId));
    }
}
