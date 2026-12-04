using FluentAssertions;
using Moq;
using Modules.Settings.Application.Contract.DTOs.AboutUs;
using Modules.Settings.Application.Contract.UseCase.AboutUs.Commands;
using Modules.Settings.Application.UseCase.AboutUs.Commands;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;
using SharedKernel.Models;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class UpdateAboutUsSettingsCommandHandlerTests
{
    [Fact]
    public async Task Handle_MapsFieldsAndReplacesSingletonSettings()
    {
        AboutUsSettingsEntity? storedSettings = null;
        var repository = new Mock<IAboutUsSettingsCommandRepository>();
        repository
            .Setup(value => value.ReplaceAsync(
                It.IsAny<AboutUsSettingsEntity>(),
                It.IsAny<CancellationToken>()))
            .Callback<AboutUsSettingsEntity, CancellationToken>((settings, _) => storedSettings = settings)
            .Returns(Task.CompletedTask);
        var dto = new AboutUsSettingsDto
        {
            Title = "درباره فروشگاه",
            Content = "متن معرفی فروشگاه",
            Image = new FileReference { Url = "/about.jpg", FileId = 23 }
        };
        var handler = new UpdateAboutUsSettingsCommandHandler(repository.Object);

        var result = await handler.Handle(
            new UpdateAboutUsSettingsCommand(dto),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeSameAs(dto);
        storedSettings.Should().NotBeNull();
        storedSettings!.Id.Should().Be(AboutUsSettingsEntity.SingletonId);
        storedSettings.Title.Should().Be(dto.Title);
        storedSettings.Content.Should().Be(dto.Content);
        storedSettings.Image.Should().BeEquivalentTo(dto.Image);
        repository.Verify(
            value => value.ReplaceAsync(
                It.IsAny<AboutUsSettingsEntity>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
