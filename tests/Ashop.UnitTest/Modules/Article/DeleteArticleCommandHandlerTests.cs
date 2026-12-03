using Ardalis.Result;
using FluentAssertions;
using Moq;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;
using Modules.Article.Application.UseCase.Articles.Commands;
using Modules.Article.Domain.Entities;
using Modules.Article.Domain.Interface;

namespace Ashop.UnitTest.Modules.Article;

public sealed class DeleteArticleCommandHandlerTests
{
    [Fact]
    public async Task Handle_SoftDeletesExistingArticle()
    {
        var article = new ArticleEntity { Id = 15 };
        var repository = new Mock<IArticleCommandRepository>();
        repository
            .Setup(value => value.GetTrackedByIdAsync(15, It.IsAny<CancellationToken>()))
            .ReturnsAsync(article);
        repository
            .Setup(value => value.UpdateAsync(article, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var handler = new DeleteArticleCommandHandler(repository.Object);

        var result = await handler.Handle(
            new DeleteArticleCommand(15),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        article.Deleted.Should().BeTrue();
        repository.Verify(
            value => value.UpdateAsync(article, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ReturnsNotFoundWhenArticleDoesNotExist()
    {
        var repository = new Mock<IArticleCommandRepository>();
        repository
            .Setup(value => value.GetTrackedByIdAsync(15, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ArticleEntity?)null);
        var handler = new DeleteArticleCommandHandler(repository.Object);

        var result = await handler.Handle(
            new DeleteArticleCommand(15),
            CancellationToken.None);

        result.Status.Should().Be(ResultStatus.NotFound);
        repository.Verify(
            value => value.UpdateAsync(
                It.IsAny<ArticleEntity>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
