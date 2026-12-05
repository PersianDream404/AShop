using FluentAssertions;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Persistence.Context;
using Modules.Settings.Persistence.Repositories;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class GeneralSettingsCommandRepositoryTests
{
    [Fact]
    public async Task ReplaceAsync_PersistsDisabledOptionsWhenCreatingSettings()
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new SettingsWriteDbContext(options);
        var repository = new GeneralSettingsCommandRepository(context);

        await repository.ReplaceAsync(new GeneralSettingsEntity
        {
            Id = GeneralSettingsEntity.SingletonId,
            HomePageShowLatestProducts = false,
            HomePageShowArticles = false,
            HomePageShowBrands = false,
            HomePageShowRecommendedProducts = false,
            HomePageShowCategories = false
        }, CancellationToken.None);

        var savedSettings = await context.GeneralSettings.SingleAsync();
        savedSettings.HomePageShowLatestProducts.Should().BeFalse();
        savedSettings.HomePageShowArticles.Should().BeFalse();
        savedSettings.HomePageShowBrands.Should().BeFalse();
        savedSettings.HomePageShowRecommendedProducts.Should().BeFalse();
        savedSettings.HomePageShowCategories.Should().BeFalse();
    }
}
