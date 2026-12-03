using Ardalis.Result;
using FluentAssertions;
using Moq;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;
using Modules.Article.Application.UseCase.Articles.Commands;
using Modules.Article.Domain.Entities;
using Modules.Article.Domain.Interface;

namespace Ashop.UnitTest.Modules.Article;

public sealed class CreateArticleCommandHandlerTests
{
    [Fact]
    public async Task Handle_CreatesArticleAndSetsCreatedAndPublishedDates()
    {
        ArticleEntity? persistedArticle = null;
        var repository = new Mock<IArticleCommandRepository>();
        repository
            .Setup(value => value.CategoriesExistAsync(
                It.IsAny<IReadOnlyCollection<long>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        repository
            .Setup(value => value.SlugExistsAsync("sample-article", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        repository
            .Setup(value => value.AddAsync(
                It.IsAny<ArticleEntity>(),
                It.IsAny<CancellationToken>()))
            .Callback<ArticleEntity, CancellationToken>((article, _) =>
            {
                article.Id = 42;
                persistedArticle = article;
            })
            .Returns(Task.CompletedTask);

        var handler = new CreateArticleCommandHandler(repository.Object);
        var beforeCall = DateTime.UtcNow;

        var result = await handler.Handle(
            new CreateArticleCommand(CreateRequest(), 73),
            CancellationToken.None);

        var afterCall = DateTime.UtcNow;
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
        persistedArticle.Should().NotBeNull();
        persistedArticle!.Title.Should().Be("Article title");
        persistedArticle.ArticleCategories
            .Select(category => category.CategoryId)
            .Should().Equal(9, 12);
        repository.Verify(
            value => value.CategoriesExistAsync(
                It.Is<IReadOnlyCollection<long>>(ids => ids.SequenceEqual(new long[] { 9, 12 })),
                It.IsAny<CancellationToken>()),
            Times.Once);
        persistedArticle.AuthorName.Should().Be("Author");
        persistedArticle.AuthorId.Should().Be(73);
        persistedArticle.IsPublish.Should().BeTrue();
        persistedArticle.CreatedAt.Should().BeOnOrAfter(beforeCall).And.BeOnOrBefore(afterCall);
        persistedArticle.PublishedAt.Should().Be(persistedArticle.CreatedAt);
    }

    [Fact]
    public async Task Handle_ReturnsInvalidWhenACategoryDoesNotExist()
    {
        var repository = new Mock<IArticleCommandRepository>();
        repository
            .Setup(value => value.CategoriesExistAsync(
                It.IsAny<IReadOnlyCollection<long>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        var handler = new CreateArticleCommandHandler(repository.Object);

        var result = await handler.Handle(
            new CreateArticleCommand(CreateRequest(), 73),
            CancellationToken.None);

        result.Status.Should().Be(ResultStatus.Invalid);
        repository.Verify(
            value => value.AddAsync(
                It.IsAny<ArticleEntity>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ReturnsInvalidWhenSlugIsAlreadyUsed()
    {
        var repository = new Mock<IArticleCommandRepository>();
        repository
            .Setup(value => value.CategoriesExistAsync(
                It.IsAny<IReadOnlyCollection<long>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        repository
            .Setup(value => value.SlugExistsAsync("sample-article", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var handler = new CreateArticleCommandHandler(repository.Object);

        var result = await handler.Handle(
            new CreateArticleCommand(CreateRequest(), 73),
            CancellationToken.None);

        result.Status.Should().Be(ResultStatus.Invalid);
        repository.Verify(
            value => value.AddAsync(
                It.IsAny<ArticleEntity>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static ArticleRequestDto CreateRequest() => new()
    {
        Title = "Article title",
        Slug = "sample-article",
        ShortDescription = "Short description",
        Content = "Article content",
        CategoryIds = [9, 12],
        IsPublish = true,
        AuthorName = "Author"
    };
}
