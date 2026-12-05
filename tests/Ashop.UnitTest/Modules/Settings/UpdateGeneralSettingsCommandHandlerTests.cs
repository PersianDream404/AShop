using FluentAssertions;
using Moq;
using Modules.Settings.Application.Contract.DTOs.General;
using Modules.Settings.Application.Contract.UseCase.General.Commands;
using Modules.Settings.Application.UseCase.General.Commands;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;
using SharedKernel.Models;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class UpdateGeneralSettingsCommandHandlerTests
{
    [Fact]
    public async Task Handle_MapsFieldsAndReplacesSingletonSettings()
    {
        GeneralSettingsEntity? storedSettings = null;
        var repository = new Mock<IGeneralSettingsCommandRepository>();
        repository
            .Setup(value => value.ReplaceAsync(
                It.IsAny<GeneralSettingsEntity>(),
                It.IsAny<CancellationToken>()))
            .Callback<GeneralSettingsEntity, CancellationToken>((settings, _) => storedSettings = settings)
            .Returns(Task.CompletedTask);
        var dto = new GeneralSettingsDto
        {
            Logo = new FileReference { Url = "/logo.svg", FileId = 19 },
            SiteTitle = "فروشگاه نمونه",
            Description = "توضیحات سایت",
            HomePageShowLatestProducts = false,
            HomePageShowArticles = true,
            HomePageShowBrands = false,
            HomePageShowRecommendedProducts = true,
            HomePageShowCategories = false
        };
        var handler = new UpdateGeneralSettingsCommandHandler(repository.Object);

        var result = await handler.Handle(
            new UpdateGeneralSettingsCommand(dto),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeSameAs(dto);
        storedSettings.Should().NotBeNull();
        storedSettings!.Id.Should().Be(GeneralSettingsEntity.SingletonId);
        storedSettings.Logo.Should().BeEquivalentTo(dto.Logo);
        storedSettings.SiteTitle.Should().Be(dto.SiteTitle);
        storedSettings.Description.Should().Be(dto.Description);
        storedSettings.HomePageShowLatestProducts.Should().Be(dto.HomePageShowLatestProducts);
        storedSettings.HomePageShowArticles.Should().Be(dto.HomePageShowArticles);
        storedSettings.HomePageShowBrands.Should().Be(dto.HomePageShowBrands);
        storedSettings.HomePageShowRecommendedProducts.Should().Be(dto.HomePageShowRecommendedProducts);
        storedSettings.HomePageShowCategories.Should().Be(dto.HomePageShowCategories);
        repository.Verify(
            value => value.ReplaceAsync(
                It.IsAny<GeneralSettingsEntity>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
