using FluentAssertions;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Product.Domain.Entities.Brands;
using Modules.Product.Domain.Entities.Colors;
using Modules.Product.Persistence.Context;

namespace Ashop.UnitTest.Modules.Product;

public class ProductCatalogSeedDataTests
{
    [Fact]
    public async Task EnsureCreated_ShouldSeedActiveBrandsWithUniqueUrlNames()
    {
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();

        var brands = await context.Set<Brand>().AsNoTracking().ToListAsync();

        brands.Should().HaveCount(16);
        brands.Should().OnlyContain(brand => brand.IsActive && brand.Status);
        brands.Select(brand => brand.UrlName).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public async Task EnsureCreated_ShouldSeedColorsWithHexCodes()
    {
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();

        var colors = await context.Set<Color>().AsNoTracking().ToListAsync();

        colors.Should().HaveCount(12);
        colors.Should().OnlyContain(color =>
            color.Status &&
            color.ColorCode.Length == 7 &&
            color.ColorCode[0] == '#' &&
            color.ColorCode.Skip(1).All(Uri.IsHexDigit));
    }

    private static ProductWriteDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ProductWriteDbContext(options);
    }
}
