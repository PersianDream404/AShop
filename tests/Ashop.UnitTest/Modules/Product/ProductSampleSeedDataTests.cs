using FluentAssertions;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Product.Domain.Entities.Brands;
using Modules.Product.Domain.Entities.Categories;
using Modules.Product.Domain.Entities.Colors;
using Modules.Product.Domain.Entities.Features;
using Modules.Product.Domain.Entities.FeaturesCategories;
using Modules.Product.Domain.Entities.Products;
using Modules.Product.Persistence.Context;
using ProductEntity = Modules.Product.Domain.Entities.Products.Product;

namespace Ashop.UnitTest.Modules.Product;

public class ProductSampleSeedDataTests
{
    [Fact]
    public async Task EnsureCreated_ShouldSeedProductsAndTheirCatalogRelationships()
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new ProductWriteDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var products = await context.Set<ProductEntity>().AsNoTracking().ToListAsync();
        var galleries = await context.Set<ProductGallery>().AsNoTracking().ToListAsync();
        var selectedCategories = await context.Set<ProductSelectedCategory>().AsNoTracking().ToListAsync();
        var selectedBrands = await context.Set<ProductSelectedBrands>().AsNoTracking().ToListAsync();
        var selectedColors = await context.Set<ProductSelectedColors>().AsNoTracking().ToListAsync();
        var selectedFeatures = await context.Set<ProductSelectedFeatures>().AsNoTracking().ToListAsync();

        var productIds = products.Select(product => product.Id).ToHashSet();
        var categoryIds = await context.Set<Category>().Select(category => category.Id).ToHashSetAsync();
        var brandIds = await context.Set<Brand>().Select(brand => brand.Id).ToHashSetAsync();
        var colorIds = await context.Set<Color>().Select(color => color.Id).ToHashSetAsync();
        var featureCatalog = await context.Set<FeaturesValues>()
            .Select(value => new
            {
                value.ProductFeaturesCategoryId,
                value.ProductFeaturesId,
                value.FeatureValue
            })
            .ToListAsync();

        products.Should().HaveCount(7);
        products.Should().OnlyContain(product => product.Status && product.Price > 0);
        products.Should().OnlyContain(product =>
            product.Image != null &&
            !string.IsNullOrWhiteSpace(product.Image.Url));
        galleries.Should().HaveCount(14);
        galleries.Should().OnlyContain(gallery =>
            productIds.Contains(gallery.ProductId) &&
            !string.IsNullOrWhiteSpace(gallery.Image.Url));
        galleries.GroupBy(gallery => gallery.ProductId)
            .Should().OnlyContain(group => group.Count() == 2);
        selectedCategories.Should().HaveCount(14);
        selectedCategories.Should().OnlyContain(selection =>
            productIds.Contains(selection.ProductId) &&
            categoryIds.Contains(selection.ProductCategoryId));
        selectedBrands.Should().HaveCount(7);
        selectedBrands.Should().OnlyContain(selection =>
            productIds.Contains(selection.ProductId) &&
            brandIds.Contains(selection.ProductBrandId));
        selectedColors.Should().HaveCount(9);
        selectedColors.Should().OnlyContain(selection =>
            productIds.Contains(selection.ProductId) &&
            colorIds.Contains(selection.ProductColorId));
        selectedFeatures.Should().HaveCount(18);
        selectedFeatures.Should().OnlyContain(selection =>
            productIds.Contains(selection.ProductId) &&
            featureCatalog.Any(value =>
                value.ProductFeaturesCategoryId == selection.ProductFeaturesCategoryId &&
                value.ProductFeaturesId == selection.ProductFeaturesId &&
                value.FeatureValue == selection.FeatureValue));
    }
}
