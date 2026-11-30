using Framwork.Bus.Query;
using Modules.Product.Application.Contract.DTOs.Products.GetAll;

namespace Modules.Product.Application.Contract.UseCase.Products.Queries;

public record GetGuestProductFavoritesQuery(Guid SessionId) :
    IQuery<IReadOnlyList<GetAllProductResponseDto>>;
