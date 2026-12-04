using FluentAssertions;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Persistence.Mapper.Footers;
using SharedKernel.Models;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class FooterSettingsMapperTests
{
    [Fact]
    public void ToDto_PublicMappingIncludesOnlyActiveItemsInConfiguredOrder()
    {
        var settings = CreateSettings();

        var result = FooterSettingsMapper.ToDto(includeInactive: false).Compile()(settings);

        result.QuickLinksTitle.Should().Be("دسترسی سریع");
        result.SocialNetworksTitle.Should().Be("ما را دنبال کنید");
        result.CompanyAddress.Should().Be("تهران، خیابان نمونه");
        result.QuickLinks.Select(link => link.Title).Should().Equal("خانه", "درباره");
        result.SocialNetworks.Select(network => network.Type).Should().Equal("Instagram");
        result.CompanyDocuments.Should().ContainSingle().Which.Should().BeEquivalentTo(
            new
            {
                Title = "اینماد",
                Image = new { Url = "/enamad.png", FileId = (long?)null },
                Link = "https://trustseal.enamad.ir/?id=123"
            });
        result.StoreBenefits.Should().ContainSingle().Which.Should().BeEquivalentTo(
            new
            {
                Title = "ارسال سریع",
                IconName = "truck-fast"
            });
    }

    [Fact]
    public void ToDto_AdminMappingIncludesInactiveItemsAndKeepsConfiguredOrder()
    {
        var settings = CreateSettings();

        var result = FooterSettingsMapper.ToDto(includeInactive: true).Compile()(settings);

        result.QuickLinks.Select(link => link.Title).Should().Equal("پنهان", "خانه", "درباره");
        result.SocialNetworks.Select(network => network.Type).Should().Equal("Instagram", "WhatsApp");
    }

    private static FooterSettingsEntity CreateSettings()
    {
        return new FooterSettingsEntity
        {
            CompanyAddress = "تهران، خیابان نمونه",
            QuickLinksTitle = "دسترسی سریع",
            SocialNetworksTitle = "ما را دنبال کنید",
            QuickLinks =
            [
                new FooterQuickLinkEntity { Title = "درباره", Address = "/about", Order = 2 },
                new FooterQuickLinkEntity { Title = "خانه", Address = "/", Order = 1 },
                new FooterQuickLinkEntity { Title = "پنهان", Address = "/hidden", IsActive = false, Order = 0 }
            ],
            SocialNetworks =
            [
                new FooterSocialNetworkEntity { Type = "WhatsApp", Address = "https://wa.me/x", IsActive = false, Order = 2 },
                new FooterSocialNetworkEntity { Type = "Instagram", Address = "https://instagram.com/x", Order = 1 }
            ],
            CompanyDocuments =
            [
                new FooterCompanyDocumentEntity
                {
                    Title = "اینماد",
                    Image = new FileReference { Url = "/enamad.png" },
                    Link = "https://trustseal.enamad.ir/?id=123"
                }
            ],
            StoreBenefits =
            [
                new FooterStoreBenefitEntity
                {
                    Title = "ارسال سریع",
                    IconName = "truck-fast"
                }
            ]
        };
    }
}
