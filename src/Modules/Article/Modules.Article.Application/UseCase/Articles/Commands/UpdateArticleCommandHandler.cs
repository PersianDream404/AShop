using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;
using Modules.Article.Domain.Entities;
using Modules.Article.Domain.Interface;

namespace Modules.Article.Application.UseCase.Articles.Commands;

public sealed class UpdateArticleCommandHandler(IArticleCommandRepository commandRepository)
    : ICommandHandler<UpdateArticleCommand, bool>
{
    public async Task<Result<bool>> Handle(
        UpdateArticleCommand command,
        CancellationToken cancellationToken)
    {
        var article = await commandRepository.GetTrackedByIdAsync(command.Id, cancellationToken);
        if (article is null)
            return Result<bool>.NotFound("مقاله موردنظر پیدا نشد.");

        var request = command.Article;

        if (!await commandRepository.CategoriesExistAsync(request.CategoryIds, cancellationToken))
            return Result.Invalid(new ValidationError("یک یا چند دسته‌بندی انتخاب‌شده وجود ندارد یا غیرفعال است."));

        if (await commandRepository.SlugExistsAsync(request.Slug, article.Id, cancellationToken))
            return Result.Invalid(new ValidationError("این اسلاگ قبلاً برای مقاله دیگری ثبت شده است."));

        var updatedArticle = new ArticleEntity
        {
            Title = request.Title,
            Slug = request.Slug,
            ShortDescription = request.ShortDescription,
            Content = request.Content,
            ImageUrl = request.ImageUrl,
            PublishedAt = request.PublishedAt
                ?? (request.IsPublish ? article.PublishedAt ?? DateTime.UtcNow : null),
            IsPublish = request.IsPublish,
            AuthorName = request.AuthorName
        };
        updatedArticle.SetCategories(request.CategoryIds);

        article.UpdateFrom(updatedArticle);
        await commandRepository.UpdateAsync(article, cancellationToken);

        return Result.Success(true);
    }
}
