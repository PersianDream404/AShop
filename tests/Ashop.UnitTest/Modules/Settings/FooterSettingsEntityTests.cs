using FluentAssertions;
using Modules.Settings.Domain.Entities;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class FooterSettingsEntityTests
{
    [Fact]
    public void UpdateFromUpdatesSettingsSoftDeletesOldItemsAndReplacesLists()
    {
        var oldLink = new FooterQuickLinkEntity { Title = "Old link", Address = "/old" };
        var oldNetwork = new FooterSocialNetworkEntity { Type = "Old network", Address = "/old" };
        var existing = new FooterSettingsEntity
        {
            Status = false,
            QuickLinks = [oldLink],
            SocialNetworks = [oldNetwork]
        };
        var newLink = new FooterQuickLinkEntity { Title = "New link", Address = "/new" };
        var newNetwork = new FooterSocialNetworkEntity { Type = "New network", Address = "/new" };
        var settings = new FooterSettingsEntity
        {
            LogoAddress = "/logo",
            Title = "Updated title",
            LandlinePhone = "021",
            MobilePhone = "0912",
            QuickLinksTitle = "Quick links",
            SocialNetworksTitle = "Follow us",
            QuickLinks = [newLink],
            SocialNetworks = [newNetwork]
        };

        existing.UpdateFrom(settings);

        existing.Status.Should().BeTrue();
        existing.LogoAddress.Should().Be("/logo");
        existing.Title.Should().Be("Updated title");
        existing.LandlinePhone.Should().Be("021");
        existing.MobilePhone.Should().Be("0912");
        existing.QuickLinksTitle.Should().Be("Quick links");
        existing.SocialNetworksTitle.Should().Be("Follow us");
        oldLink.Deleted.Should().BeTrue();
        oldNetwork.Deleted.Should().BeTrue();
        existing.QuickLinks.Should().Contain(newLink);
        existing.SocialNetworks.Should().Contain(newNetwork);
        newLink.Deleted.Should().BeFalse();
        newNetwork.Deleted.Should().BeFalse();
    }
}
