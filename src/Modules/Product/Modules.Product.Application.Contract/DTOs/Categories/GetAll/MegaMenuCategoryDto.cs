namespace Modules.Product.Application.Contract.DTOs.Categorys.GetAll;

public sealed class MegaMenuCategoryDto
{
    public long Id { get; init; }
    public string Title { get; init; } = null!;
    public string UrlName { get; init; } = null!;
    public string? Icon { get; init; }
    public IReadOnlyList<MegaMenuSubcategoryDto> Children { get; set; } = [];
}

public sealed class MegaMenuSubcategoryDto
{
    public long Id { get; init; }
    public long ParentId { get; init; }
    public string Title { get; init; } = null!;
    public string UrlName { get; init; } = null!;
    public string? Icon { get; init; }
}
