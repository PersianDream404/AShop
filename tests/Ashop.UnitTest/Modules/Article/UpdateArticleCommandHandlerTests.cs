using FluentAssertions;
using Moq;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;
using Modules.Article.Application.UseCase.Articles.Commands;
using Modules.Article.Domain.Entities;
using Modules.Article.Domain.Interface;
using SharedKernel.Models;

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
            ArticleCategories =
            [
                new ArticleCategoryEntity { CategoryId = 3 },
                new ArticleCategoryEntity { CategoryId = 4 }
            ],
            CreatedAt = createdAt,
            AuthorName = "Old author",
            AuthorId = 73
        };
        ArticleEntity? updatedArticle = null;
        var repository = new Mock<IArticleCommandRepository>();
        repository
            .Setup(value => value.GetTrackedByIdAsync(17, It.IsAny<CancellationToken>()))
            .ReturnsAsync(article);
        repository
            .Setup(value => value.CategoriesExistAsync(
                It.IsAny<IReadOnlyCollection<long>>(),
                It.IsAny<CancellationToken>()))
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
                Image = new FileReference { Url = "/article.png" },
                CategoryIds = [9, 12],
                IsPublish = true,
                AuthorName = "New author"
            }),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        updatedArticle.Should().BeSameAs(article);
        article.Title.Should().Be("New title");
        article.Slug.Should().Be("new-slug");
        article.ArticleCategories
            .Select(category => category.CategoryId)
            .Should().Equal(9, 12);
        repository.Verify(
            value => value.CategoriesExistAsync(
                It.Is<IReadOnlyCollection<long>>(ids => ids.SequenceEqual(new long[] { 9, 12 })),
                It.IsAny<CancellationToken>()),
            Times.Once);
        article.CreatedAt.Should().Be(createdAt);
        article.PublishedAt.Should().NotBeNull();
        article.AuthorName.Should().Be("New author");
        article.AuthorId.Should().Be(73);
    }
}
