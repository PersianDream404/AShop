using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;
using Modules.Article.Domain.Entities;
using Modules.Article.Domain.Interface;

namespace Modules.Article.Application.UseCase.Articles.Commands;

public sealed class CreateArticleCommandHandler(IArticleCommandRepository commandRepository)
    : ICommandHandler<CreateArticleCommand, long>
{
    public async Task<Result<long>> Handle(
        CreateArticleCommand command,
        CancellationToken cancellationToken)
    {
        var request = command.Article;

        if (!await commandRepository.CategoriesExistAsync(request.CategoryIds, cancellationToken))
            return Result.Invalid(new ValidationError("یک یا چند دسته‌بندی انتخاب‌شده وجود ندارد یا غیرفعال است."));

        if (await commandRepository.SlugExistsAsync(request.Slug, null, cancellationToken))
            return Result.Invalid(new ValidationError("این اسلاگ قبلاً برای مقاله دیگری ثبت شده است."));

        var now = DateTime.UtcNow;
        var article = new ArticleEntity
        {
            Title = request.Title,
            Slug = request.Slug,
            ShortDescription = request.ShortDescription,
            Content = request.Content,
            ImageUrl = request.ImageUrl,
            CreatedAt = now,
            PublishedAt = request.PublishedAt ?? (request.IsPublish ? now : null),
            IsPublish = request.IsPublish,
            AuthorName = request.AuthorName,
            AuthorId = command.AuthorId,
            Status = true
        };
        article.SetCategories(request.CategoryIds);

        await commandRepository.AddAsync(article, cancellationToken);

        return Result.Success(article.Id);
    }
}
