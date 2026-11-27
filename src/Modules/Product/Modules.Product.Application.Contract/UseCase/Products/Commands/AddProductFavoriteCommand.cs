using Framwork.Bus.Command;

namespace Modules.Product.Application.Contract.UseCase.Products.Commands;

public record AddProductFavoriteCommand(long UserId, long ProductId) : ICommand<bool>;
