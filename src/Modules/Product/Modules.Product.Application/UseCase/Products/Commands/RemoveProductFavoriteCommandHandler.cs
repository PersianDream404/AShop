using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Commands;
using Modules.Product.Domain.Interface.Products;

namespace Modules.Product.Application.UseCase.Products.Commands;

public sealed class RemoveProductFavoriteCommandHandler(
    IProductFavoriteCommandRepository favoriteRepository,
    IProductFavoriteQueryRepository favoriteQueryRepository
    )
    : ICommandHandler<RemoveProductFavoriteCommand, bool>
{
    public async Task<Result<bool>> Handle(
        RemoveProductFavoriteCommand command,
        CancellationToken cancellationToken)
    {
        var favorite = await favoriteQueryRepository.GetByUserAndProductAsync(
            command.UserId,
            command.ProductId,
            cancellationToken);

        if (favorite is not null)
            await favoriteRepository.DeleteAsync(favorite, cancellationToken);

        return Result.Success(true);
    }
}
