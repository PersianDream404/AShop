using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Product.Application.Contract.DTOs.Categorys.GetAll;
using Modules.Product.Application.Contract.Interface.Categories;
using Modules.Product.Application.Contract.UseCase.Categorys.Queries;

namespace Modules.Product.Application.UseCase.Categorys.Queries.GetAll;

public sealed class GetMegaMenuCategoriesQueryHandler(ICategoryQueryRepository queryRepository)
    : IQueryHandler<GetMegaMenuCategoriesQuery, IReadOnlyList<MegaMenuCategoryDto>>
{
    public async Task<Result<IReadOnlyList<MegaMenuCategoryDto>>> Handle(
        GetMegaMenuCategoriesQuery query,
        CancellationToken cancellationToken)
    {
        var categories = await queryRepository.GetMegaMenuProjectedAsync(cancellationToken);
        return Result.Success(categories);
    }
}
