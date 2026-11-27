using Framwork.Bus.Command;

namespace Modules.Product.Application.Contract.UseCase.Products.Commands;

public record RemoveProductFavoriteCommand(long UserId, long ProductId) : ICommand<bool>;
