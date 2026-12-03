using FluentAssertions;
using Moq;
using Modules.Article.Application.Contract.DTOs.Articles;
using Modules.Article.Application.Contract.Interface;
using Modules.Article.Application.Contract.UseCase.Articles.Queries;
using Modules.Article.Application.UseCase.Articles.Queries;
using Framwork.PagedList;

namespace Ashop.UnitTest.Modules.Article;

public sealed class GetArticlesQueryHandlerTests
{
    [Fact]
    public async Task Handle_ForwardsPublicVisibilityAndRequestToRepository()
    {
        var request = new ArticleListRequestDto { CategoryId = 4, Q = "news" };
        var expected = new PagedList<ArticleListItemDto>
        {
            List = [new ArticleListItemDto { Id = 1, Title = "News" }]
        };
        var repository = new Mock<IArticleQueryRepository>();
        repository
            .Setup(value => value.GetAllAsync(
                request,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var handler = new GetArticlesQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetArticlesQuery(request, IncludeUnpublished: false),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeSameAs(expected);
    }
}
