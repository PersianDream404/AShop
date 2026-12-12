using Framwork.Bus.Query;
using Modules.Product.Application.Contract.DTOs.Categorys.GetAll;

namespace Modules.Product.Application.Contract.UseCase.Categorys.Queries;

public sealed record GetMegaMenuCategoriesQuery
    : IQuery<IReadOnlyList<MegaMenuCategoryDto>>;
