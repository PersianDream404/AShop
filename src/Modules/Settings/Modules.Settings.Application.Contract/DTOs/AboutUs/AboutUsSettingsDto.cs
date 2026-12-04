using SharedKernel.Models;

namespace Modules.Settings.Application.Contract.DTOs.AboutUs;

public sealed class AboutUsSettingsDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public FileReference? Image { get; set; }
}
