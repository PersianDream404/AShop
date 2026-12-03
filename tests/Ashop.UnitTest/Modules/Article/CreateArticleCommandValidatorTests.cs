using FluentAssertions;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;
using Modules.Article.Application.UseCase.Articles.Commands;

namespace Ashop.UnitTest.Modules.Article;

public sealed class CreateArticleCommandValidatorTests
{
    [Fact]
    public async Task Validate_RejectsInvalidAuthorId()
    {
        var validator = new CreateArticleCommandValidator();
        var command = new CreateArticleCommand(new ArticleRequestDto
        {
            Title = "Article title",
            Slug = "article-title",
            ShortDescription = "Short description",
            Content = "Article content",
            CategoryIds = [9],
            AuthorName = "Author"
        }, 0);

        var result = await validator.ValidateAsync(command);

        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(CreateArticleCommand.AuthorId));
    }
}
