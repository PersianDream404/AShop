using Ardalis.Result;
using FluentAssertions;
using Moq;
using Modules.Settings.Application.Contract.DTOs.General;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Application.Contract.UseCase.General.Queries;
using Modules.Settings.Application.UseCase.General.Queries;
using SharedKernel.Models;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class GetGeneralSettingsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsSettingsFromRepository()
    {
        var settings = new GeneralSettingsDto
        {
            Logo = new FileReference { Url = "/logo.svg", FileId = 19 },
            SiteTitle = "فروشگاه",
            Description = "توضیحات"
        };
        var repository = new Mock<IGeneralSettingsQueryRepository>();
        repository
            .Setup(value => value.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(settings);
        var handler = new GetGeneralSettingsQueryHandler(repository.Object);

        var result = await handler.Handle(new GetGeneralSettingsQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeSameAs(settings);
    }

    [Fact]
    public async Task Handle_ReturnsNotFoundWhenSettingsAreMissing()
    {
        var repository = new Mock<IGeneralSettingsQueryRepository>();
        repository
            .Setup(value => value.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((GeneralSettingsDto?)null);
        var handler = new GetGeneralSettingsQueryHandler(repository.Object);

        var result = await handler.Handle(new GetGeneralSettingsQuery(), CancellationToken.None);

        result.Status.Should().Be(ResultStatus.NotFound);
    }
}
