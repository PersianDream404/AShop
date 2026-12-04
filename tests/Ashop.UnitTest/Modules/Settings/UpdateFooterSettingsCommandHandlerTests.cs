using FluentAssertions;
using Moq;
using Modules.Settings.Application.Contract.DTOs.Footer;
using Modules.Settings.Application.Contract.UseCase.Footer.Commands;
using Modules.Settings.Application.UseCase.Footer.Commands;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;
using SharedKernel.Models;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class UpdateFooterSettingsCommandHandlerTests
{
    [Fact]
    public async Task Handle_MapsFooterFieldsAndListsToEntities()
    {
        FooterSettingsEntity? persistedSettings = null;
        var repository = new Mock<IFooterSettingsCommandRepository>();
        repository
            .Setup(value => value.ReplaceAsync(
                It.IsAny<FooterSettingsEntity>(),
                It.IsAny<CancellationToken>()))
            .Callback<FooterSettingsEntity, CancellationToken>((settings, _) => persistedSettings = settings)
            .Returns(Task.CompletedTask);

        var settings = new FooterSettingsDto
        {
            Logo = new FileReference { Url = "/logo.png", FileId = 29 },
            Title = "فروشگاه",
            LandlinePhone = "02112345678",
            MobilePhone = "09123456789",
            CompanyAddress = "تهران، خیابان نمونه",
            QuickLinksTitle = "دسترسی سریع",
            SocialNetworksTitle = "ما را دنبال کنید",
            QuickLinks =
            [
                new FooterQuickLinkDto
                {
                    Title = "خانه",
                    Address = "/",
                    Order = 1
                }
            ],
            SocialNetworks =
            [
                new FooterSocialNetworkDto
                {
                    Type = "Instagram",
                    Logo = new FileReference { Url = "/instagram.svg" },
                    Address = "https://instagram.com/example",
                    Order = 2
                }
            ],
            CompanyDocuments =
            [
                new FooterCompanyDocumentDto
                {
                    Title = "اینماد",
                    Image = new FileReference { Url = "/enamad.png" },
                    Link = "https://trustseal.enamad.ir/?id=123"
                }
            ],
            StoreBenefits =
            [
                new FooterStoreBenefitDto
                {
                    Title = "ارسال سریع",
                    IconName = "truck-fast"
                }
            ]
        };
        var handler = new UpdateFooterSettingsCommandHandler(repository.Object);

        var result = await handler.Handle(
            new UpdateFooterSettingsCommand(settings),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        persistedSettings.Should().NotBeNull();
        persistedSettings!.Id.Should().Be(FooterSettingsEntity.SingletonId);
        persistedSettings.Logo.Should().BeEquivalentTo(settings.Logo);
        persistedSettings.Title.Should().Be(settings.Title);
        persistedSettings.LandlinePhone.Should().Be(settings.LandlinePhone);
        persistedSettings.MobilePhone.Should().Be(settings.MobilePhone);
        persistedSettings.CompanyAddress.Should().Be(settings.CompanyAddress);
        persistedSettings.QuickLinksTitle.Should().Be(settings.QuickLinksTitle);
        persistedSettings.SocialNetworksTitle.Should().Be(settings.SocialNetworksTitle);
        persistedSettings.QuickLinks.Single().Address.Should().Be("/");
        persistedSettings.SocialNetworks.Single().Logo!.Url.Should().Be("/instagram.svg");
        persistedSettings.CompanyDocuments.Should().ContainSingle().Which.Title.Should().Be("اینماد");
        persistedSettings.CompanyDocuments.Single().Image!.Url.Should().Be("/enamad.png");
        persistedSettings.CompanyDocuments.Single().Link.Should().Be("https://trustseal.enamad.ir/?id=123");
        persistedSettings.StoreBenefits.Should().ContainSingle().Which.Title.Should().Be("ارسال سریع");
        persistedSettings.StoreBenefits.Single().IconName.Should().Be("truck-fast");
        repository.Verify(
            value => value.ReplaceAsync(
                It.IsAny<FooterSettingsEntity>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
