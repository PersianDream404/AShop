using FluentAssertions;
using Modules.Settings.Application.Contract.DTOs.Footer;
using Modules.Settings.Application.Contract.UseCase.Footer.Commands;
using Modules.Settings.Application.UseCase.Footer.Commands;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class UpdateFooterSettingsCommandValidatorTests
{
    [Fact]
    public async Task Validate_RejectsNegativeQuickLinkOrder()
    {
        var command = new UpdateFooterSettingsCommand(new FooterSettingsDto
        {
            QuickLinks =
            [
                new FooterQuickLinkDto
                {
                    Title = "خانه",
                    Address = "/",
                    Order = -1
                }
            ]
        });
        var validator = new UpdateFooterSettingsCommandValidator();

        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.Contains("Order"));
    }

    [Fact]
    public async Task Validate_RejectsFooterSectionTitlesLongerThan200Characters()
    {
        var command = new UpdateFooterSettingsCommand(new FooterSettingsDto
        {
            QuickLinksTitle = new string('a', 201)
        });
        var validator = new UpdateFooterSettingsCommandValidator();

        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.Contains("QuickLinksTitle"));
    }

    [Fact]
    public async Task Validate_RejectsCompanyDocumentWithoutImageAddressOrLink()
    {
        var command = new UpdateFooterSettingsCommand(new FooterSettingsDto
        {
            CompanyDocuments =
            [
                new FooterCompanyDocumentDto { Title = "اینماد" }
            ]
        });
        var validator = new UpdateFooterSettingsCommandValidator();

        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.Contains("ImageAddress"));
        result.Errors.Should().Contain(error => error.PropertyName.Contains("Link"));
    }

    [Fact]
    public async Task Validate_RejectsStoreBenefitWithoutIconName()
    {
        var command = new UpdateFooterSettingsCommand(new FooterSettingsDto
        {
            StoreBenefits =
            [
                new FooterStoreBenefitDto { Title = "ارسال سریع" }
            ]
        });
        var validator = new UpdateFooterSettingsCommandValidator();

        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.Contains("IconName"));
    }
}
