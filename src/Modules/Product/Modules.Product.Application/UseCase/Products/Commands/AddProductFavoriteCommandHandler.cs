using Ardalis.Result;
using FluentValidation;
using Framwork.Bus.Command;
using Framwork.Validation.Resources;
using Modules.Product.Application.Contract.Interface.Products;
using Modules.Product.Application.Contract.UseCase.Products.Commands;
using Modules.Product.Domain.Entities.Products;
using Modules.Product.Domain.Interface.Products;

namespace Modules.Product.Application.UseCase.Products.Commands;

public sealed class AddProductFavoriteCommandHandler(
    IProductFavoriteCommandRepository favoriteRepository,
    IProductFavoriteQueryRepository favoriteQueryRepository,
    IProductQueryRepository productQueryRepository)
    : ICommandHandler<AddProductFavoriteCommand, bool>
{
    public async Task<Result<bool>> Handle(
        AddProductFavoriteCommand command,
        CancellationToken cancellationToken)
    {
        var product = await productQueryRepository.GetByIdProjectedAsync(
            command.ProductId,
            cancellationToken);
        if (product is null)
            return Result.NotFound("محصول موردنظر پیدا نشد.");

        var favorite = await favoriteQueryRepository.GetByUserAndProductAsync(
            command.UserId,
            command.ProductId,
            cancellationToken);
        if (favorite is not null)
            return Result.Success(true);

        var favoriteResult = ProductFavorite.Create(command.UserId, command.ProductId);
        if (!favoriteResult.IsSuccess)
            return Result.Invalid(favoriteResult.ValidationErrors);

        await favoriteRepository.AddAsync(favoriteResult.Value, cancellationToken);
        return Result.Success(true);
    }
}
