using FluentAssertions;
using Moq;
using Modules.Settings.Application.Contract.DTOs.General;
using Modules.Settings.Application.Contract.UseCase.General.Commands;
using Modules.Settings.Application.UseCase.General.Commands;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;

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
            LogoAddress = "/logo.svg",
            SiteTitle = "فروشگاه نمونه",
            Description = "توضیحات سایت"
        };
        var handler = new UpdateGeneralSettingsCommandHandler(repository.Object);

        var result = await handler.Handle(
            new UpdateGeneralSettingsCommand(dto),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeSameAs(dto);
        storedSettings.Should().NotBeNull();
        storedSettings!.Id.Should().Be(GeneralSettingsEntity.SingletonId);
        storedSettings.LogoAddress.Should().Be(dto.LogoAddress);
        storedSettings.SiteTitle.Should().Be(dto.SiteTitle);
        storedSettings.Description.Should().Be(dto.Description);
        repository.Verify(
            value => value.ReplaceAsync(
                It.IsAny<GeneralSettingsEntity>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
