using FluentAssertions;
using Moq;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;
using Modules.Article.Application.UseCase.Articles.Commands;
using Modules.Article.Domain.Entities;
using Modules.Article.Domain.Interface;

namespace Ashop.UnitTest.Modules.Article;

public sealed class UpdateArticleCommandHandlerTests
{
    [Fact]
    public async Task Handle_UpdatesFieldsAndPreservesCreatedAt()
    {
        var createdAt = new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);
        var article = new ArticleEntity
        {
            Id = 17,
            Title = "Old title",
            Slug = "old-slug",
            CategoryId = 3,
            CreatedAt = createdAt,
            AuthorName = "Old author"
        };
        ArticleEntity? updatedArticle = null;
        var repository = new Mock<IArticleCommandRepository>();
        repository
            .Setup(value => value.GetTrackedByIdAsync(17, It.IsAny<CancellationToken>()))
            .ReturnsAsync(article);
        repository
            .Setup(value => value.CategoryExistsAsync(9, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        repository
            .Setup(value => value.SlugExistsAsync("new-slug", 17, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        repository
            .Setup(value => value.UpdateAsync(
                It.IsAny<ArticleEntity>(),
                It.IsAny<CancellationToken>()))
            .Callback<ArticleEntity, CancellationToken>((updated, _) => updatedArticle = updated)
            .Returns(Task.CompletedTask);
        var handler = new UpdateArticleCommandHandler(repository.Object);

        var result = await handler.Handle(
            new UpdateArticleCommand(17, new ArticleRequestDto
            {
                Title = "New title",
                Slug = "new-slug",
                ShortDescription = "New short description",
                Content = "New article content",
                ImageUrl = "/article.png",
                CategoryId = 9,
                IsPublish = true,
                AuthorName = "New author"
            }),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        updatedArticle.Should().BeSameAs(article);
        article.Title.Should().Be("New title");
        article.Slug.Should().Be("new-slug");
        article.CategoryId.Should().Be(9);
        article.CreatedAt.Should().Be(createdAt);
        article.PublishedAt.Should().NotBeNull();
        article.AuthorName.Should().Be("New author");
    }
}
