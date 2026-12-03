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
        result.Errors.Should().Contain(error => error.PropertyName == nameof(ArticleRequestDto.CategoryId));
        result.Errors.Should().Contain(error => error.PropertyName == nameof(ArticleRequestDto.AuthorName));
    }
}
