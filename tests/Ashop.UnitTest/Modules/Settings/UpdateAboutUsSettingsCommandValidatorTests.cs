using FluentAssertions;
using Modules.Settings.Application.Contract.DTOs.AboutUs;
using Modules.Settings.Application.Contract.UseCase.AboutUs.Commands;
using Modules.Settings.Application.UseCase.AboutUs.Commands;
using SharedKernel.Models;

namespace Ashop.UnitTest.Modules.Settings;

public sealed class UpdateAboutUsSettingsCommandValidatorTests
{
    [Fact]
    public async Task Validate_RejectsMissingTitleAndContent()
    {
        var validator = new UpdateAboutUsSettingsCommandValidator();

        var result = await validator.ValidateAsync(
            new UpdateAboutUsSettingsCommand(new AboutUsSettingsDto()));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName.Contains(nameof(AboutUsSettingsDto.Title)));
        result.Errors.Should().Contain(error =>
            error.PropertyName.Contains(nameof(AboutUsSettingsDto.Content)));
    }

    [Fact]
    public async Task Validate_RejectsImageAddressLongerThan1000Characters()
    {
        var validator = new UpdateAboutUsSettingsCommandValidator();
        var settings = new AboutUsSettingsDto
        {
            Title = "درباره ما",
            Content = "متن",
            Image = new FileReference { Url = new string('a', 1001) }
        };

        var result = await validator.ValidateAsync(new UpdateAboutUsSettingsCommand(settings));

        result.Errors.Should().Contain(error =>
            error.PropertyName.Contains(nameof(AboutUsSettingsDto.Image)));
    }
}
