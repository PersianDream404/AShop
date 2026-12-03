using FluentAssertions;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.UseCase.Articles.Commands;

namespace Ashop.UnitTest.Modules.Article;

public sealed class ArticleRequestDtoValidatorTests
{
    [Fact]
    public async Task Validate_RejectsMissingRequiredFields()
    {
        var validator = new ArticleRequestDtoValidator();

        var result = await validator.ValidateAsync(new ArticleRequestDto());

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(ArticleRequestDto.Title));
        result.Errors.Should().Contain(error => error.PropertyName == nameof(ArticleRequestDto.Slug));
        result.Errors.Should().Contain(error => error.PropertyName == nameof(ArticleRequestDto.CategoryIds));
        result.Errors.Should().Contain(error => error.PropertyName == nameof(ArticleRequestDto.AuthorName));
    }

    [Fact]
    public async Task Validate_RejectsRepeatedCategoryIds()
    {
        var validator = new ArticleRequestDtoValidator();
        var article = new ArticleRequestDto
        {
            Title = "Article title",
            Slug = "article-title",
            ShortDescription = "Short description",
            Content = "Article content",
            CategoryIds = [4, 4],
            AuthorName = "Author"
        };

        var result = await validator.ValidateAsync(article);

        result.Errors.Should().Contain(error => error.PropertyName == nameof(ArticleRequestDto.CategoryIds));
    }
}
