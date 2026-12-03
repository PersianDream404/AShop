using Modules.Article.Domain.Entities;
using SharedKernel.Interface.Repositories;

namespace Modules.Article.Domain.Interface;

public interface IArticleCommandRepository : ICommandRepository<ArticleEntity>
{
    Task<ArticleEntity?> GetTrackedByIdAsync(long id, CancellationToken cancellationToken);
    Task<bool> SlugExistsAsync(
        string slug,
        long? excludedArticleId,
        CancellationToken cancellationToken);
    Task<bool> CategoriesExistAsync(
        IReadOnlyCollection<long> categoryIds,
        CancellationToken cancellationToken);
}
