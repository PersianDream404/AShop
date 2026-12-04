using Ardalis.Result;
using FluentAssertions;
using Moq;
using Modules.Settings.Application.Contract.DTOs.AboutUs;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Application.Contract.UseCase.AboutUs.Queries;
using Modules.Settings.Application.UseCase.AboutUs.Queries;
using SharedKernel.Models;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class GetAboutUsSettingsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsSettingsFromRepository()
    {
        var settings = new AboutUsSettingsDto
        {
            Title = "درباره فروشگاه",
            Content = "متن معرفی",
            Image = new FileReference { Url = "/about.jpg", FileId = 23 }
        };
        var repository = new Mock<IAboutUsSettingsQueryRepository>();
        repository
            .Setup(value => value.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(settings);
        var handler = new GetAboutUsSettingsQueryHandler(repository.Object);

        var result = await handler.Handle(new GetAboutUsSettingsQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeSameAs(settings);
    }

    [Fact]
    public async Task Handle_ReturnsNotFoundWhenSettingsAreMissing()
    {
        var repository = new Mock<IAboutUsSettingsQueryRepository>();
        repository
            .Setup(value => value.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((AboutUsSettingsDto?)null);
        var handler = new GetAboutUsSettingsQueryHandler(repository.Object);

        var result = await handler.Handle(new GetAboutUsSettingsQuery(), CancellationToken.None);

        result.Status.Should().Be(ResultStatus.NotFound);
    }
}
