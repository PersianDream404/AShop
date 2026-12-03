namespace Modules.Settings.Application.Contract.DTOs.General;

public sealed class GeneralSettingsDto
{
    public string? LogoAddress { get; set; }
    public string SiteTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
