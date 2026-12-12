using FluentAssertions;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Product.Domain.Entities.Features;
using Modules.Product.Domain.Entities.FeaturesCategories;
using Modules.Product.Persistence.Context;

namespace Ashop.UnitTest.Modules.Product;

public class ProductFeatureSeedDataTests
{
    [Fact]
    public async Task EnsureCreated_ShouldSeedFeatureCategoriesDefinitionsAndValidValues()
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new ProductWriteDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var categories = await context.Set<FeaturesCategory>().AsNoTracking().ToListAsync();
        var features = await context.Set<ProductFeatures>().AsNoTracking().ToListAsync();
        var values = await context.Set<FeaturesValues>().AsNoTracking().ToListAsync();
        var categoryIds = categories.Select(category => category.Id).ToHashSet();
        var featureIds = features.Select(feature => feature.Id).ToHashSet();

        categories.Should().HaveCount(6);
        features.Should().HaveCount(15);
        values.Should().HaveCount(56);
        values.Should().OnlyContain(value =>
            value.Status &&
            value.ProductFeaturesCategoryId.HasValue &&
            categoryIds.Contains(value.ProductFeaturesCategoryId.Value) &&
            value.ProductFeaturesId.HasValue &&
            featureIds.Contains(value.ProductFeaturesId.Value));
    }
}
