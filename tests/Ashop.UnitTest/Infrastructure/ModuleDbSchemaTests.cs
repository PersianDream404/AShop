using FluentAssertions;
using Infrastructure.Context;
using Modules.Article.Persistence.Context;

namespace Ashop.UnitTest.Infrastructure;

public class ModuleDbSchemaTests
{
    [Fact]
    public void GetSchemaName_ShouldReturnArticle_ForArticlePersistenceContext()
    {
        ModuleDbSchema.GetSchemaName(typeof(ArticleWriteDbContext))
            .Should().Be("Article");
    }

    [Fact]
    public void GetSchemaName_ShouldRemovePersistenceAndModulesPrefixes()
    {
        ModuleDbSchema.GetSchemaName(typeof(ArticleReadDbContext))
            .Should().Be("Article");
    }
}
