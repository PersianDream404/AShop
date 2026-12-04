using SharedKernel.Models;

namespace Modules.Article.Application.Contract.DTOs.Articles;

public sealed class ArticleResponseDto
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public FileReference? Image { get; set; }
    public List<ArticleCategoryDto> Categories { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public bool IsPublish { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public long? AuthorId { get; set; }
}
