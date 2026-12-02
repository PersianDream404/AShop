using FluentAssertions;
using Moq;
using Modules.Settings.Application.Contract.DTOs.Footer;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Application.Contract.UseCase.Footer.Queries;
using Modules.Settings.Application.UseCase.Footer.Queries;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class GetFooterSettingsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ForwardsIncludeInactiveToRepository()
    {
        var storedSettings = new FooterSettingsDto
        {
            QuickLinks =
            [
                new FooterQuickLinkDto { Title = "درباره", Address = "/about", IsActive = true, Order = 2 },
                new FooterQuickLinkDto { Title = "خانه", Address = "/", IsActive = true, Order = 1 },
                new FooterQuickLinkDto { Title = "پنهان", Address = "/hidden", IsActive = false, Order = 0 }
            ],
            SocialNetworks =
            [
                new FooterSocialNetworkDto { Type = "WhatsApp", Address = "https://wa.me/x", IsActive = false, Order = 2 },
                new FooterSocialNetworkDto { Type = "Instagram", Address = "https://instagram.com/x", IsActive = true, Order = 1 }
            ]
        };
        var repository = new Mock<IFooterSettingsQueryRepository>();
        repository
            .Setup(value => value.GetAsync(false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(storedSettings);
        var handler = new GetFooterSettingsQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetFooterSettingsQuery(IncludeInactive: false),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeSameAs(storedSettings);
        repository.Verify(
            value => value.GetAsync(false, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
