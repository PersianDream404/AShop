namespace Modules.Settings.Application.Contract.DTOs.AboutUs;

public sealed class AboutUsSettingsDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ImageAddress { get; set; }
}
