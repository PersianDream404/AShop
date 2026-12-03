namespace Modules.Article.Persistence.ReadModels;

public sealed class ProductCategoryReadModel
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string UrlName { get; set; } = string.Empty;
    public bool Status { get; set; }
    public bool Deleted { get; set; }
}
