using SharedKernel.Models;

namespace Modules.Settings.Application.Contract.DTOs.General;

public sealed class GeneralSettingsDto
{
    public FileReference? Logo { get; set; }
    public string SiteTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
