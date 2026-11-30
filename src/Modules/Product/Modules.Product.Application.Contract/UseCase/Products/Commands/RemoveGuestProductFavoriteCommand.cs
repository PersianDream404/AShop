using Framwork.Bus.Command;

namespace Modules.Product.Application.Contract.UseCase.Products.Commands;

public record RemoveGuestProductFavoriteCommand(Guid SessionId, long ProductId) : ICommand<bool>;
