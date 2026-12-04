using FluentAssertions;
using Infrastructure.Context;
using Modules.Article.Persistence.Context;
using Modules.Product.Persistence.Context;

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

    [Fact]
    public void GetSchemaName_ShouldReturnProduct_ForProductPersistenceContexts()
    {
        ModuleDbSchema.GetSchemaName(typeof(ProductWriteDbContext))
            .Should().Be("Product");
        ModuleDbSchema.GetSchemaName(typeof(ProductReadDbContext))
            .Should().Be("Product");
    }
}
