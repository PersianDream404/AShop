using FluentAssertions;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Product.Domain.Entities.Categories;
using Modules.Product.Persistence.Context;
using Modules.Product.Persistence.Repositories.Categorys;

namespace Ashop.UnitTest.Modules.Product;

public sealed class CategoryQueryRepositoryMegaMenuTests
{
    [Fact]
    public async Task GetMegaMenuProjectedAsync_ReturnsActiveRootsAndOnlyTheirDirectActiveChildren()
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ProductReadDbContext(options);
        var root = new Category { Title = "Root", UrlName = "root" };
        var inactiveRoot = new Category { Title = "Inactive", UrlName = "inactive", Status = false };
        context.Category.AddRange(root, inactiveRoot);
        await context.SaveChangesAsync();

        var child = new Category { Title = "Child", UrlName = "child", ParentId = root.Id };
        var inactiveChild = new Category
        {
            Title = "Inactive child",
            UrlName = "inactive-child",
            ParentId = root.Id,
            Status = false
        };
        context.Category.AddRange(child, inactiveChild);
        await context.SaveChangesAsync();

        context.Category.Add(new Category
        {
            Title = "Grandchild",
            UrlName = "grandchild",
            ParentId = child.Id
        });
        await context.SaveChangesAsync();

        var repository = new CategoryQueryRepository(context);
        var result = await repository.GetMegaMenuProjectedAsync(CancellationToken.None);

        result.Should().ContainSingle();
        result[0].Id.Should().Be(root.Id);
        result[0].Children.Should().ContainSingle();
        result[0].Children[0].Id.Should().Be(child.Id);
    }
}
