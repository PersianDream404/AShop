using FluentAssertions;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Article.Domain.Entities;
using Modules.Article.Persistence.Context;

namespace Ashop.UnitTest.Modules.Article;

public class ArticleSeedDataTests
{
    [Fact]
    public async Task EnsureCreated_ShouldSeedPublishedArticlesWithCategoryLinks()
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new ArticleWriteDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var articles = await context.Articles.AsNoTracking().ToListAsync();
        var categories = await context.ArticleCategories.AsNoTracking().ToListAsync();

        articles.Should().HaveCount(5);
        articles.Should().OnlyContain(article =>
            article.Status &&
            !article.Deleted &&
            article.IsPublish &&
            article.PublishedAt.HasValue &&
            !string.IsNullOrWhiteSpace(article.Title) &&
            !string.IsNullOrWhiteSpace(article.Content));
        articles.Select(article => article.Slug).Should().OnlyHaveUniqueItems();
        categories.Should().HaveCount(10);
        categories.Select(category => category.ArticleId).Distinct()
            .Should().BeEquivalentTo(articles.Select(article => article.Id));
    }
}
