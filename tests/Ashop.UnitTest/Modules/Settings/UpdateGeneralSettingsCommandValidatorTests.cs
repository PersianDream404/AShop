using FluentAssertions;
using Modules.Settings.Application.Contract.DTOs.General;
using Modules.Settings.Application.Contract.UseCase.General.Commands;
using Modules.Settings.Application.UseCase.General.Commands;
using SharedKernel.Models;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class UpdateGeneralSettingsCommandValidatorTests
{
    [Fact]
    public async Task Validate_RejectsMissingTitleAndDescription()
    {
        var validator = new UpdateGeneralSettingsCommandValidator();

        var result = await validator.ValidateAsync(
            new UpdateGeneralSettingsCommand(new GeneralSettingsDto()));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName.Contains(nameof(GeneralSettingsDto.SiteTitle)));
        result.Errors.Should().Contain(error =>
            error.PropertyName.Contains(nameof(GeneralSettingsDto.Description)));
    }

    [Fact]
    public async Task Validate_RejectsLogoAddressLongerThan1000Characters()
    {
        var validator = new UpdateGeneralSettingsCommandValidator();
        var settings = new GeneralSettingsDto
        {
            Logo = new FileReference { Url = new string('a', 1001) },
            SiteTitle = "فروشگاه",
            Description = "توضیحات"
        };

        var result = await validator.ValidateAsync(new UpdateGeneralSettingsCommand(settings));

        result.Errors.Should().Contain(error =>
            error.PropertyName.Contains(nameof(GeneralSettingsDto.Logo)));
    }
}
