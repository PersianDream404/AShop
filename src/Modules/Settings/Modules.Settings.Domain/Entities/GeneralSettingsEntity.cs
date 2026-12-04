using SharedKernel.Base;
using SharedKernel.Models;

namespace Modules.Settings.Domain.Entities;

public sealed class GeneralSettingsEntity : BaseEntityIdentity
{
    public const long SingletonId = 1;

    public FileReference? Logo { get; set; }
    public string SiteTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public void UpdateFrom(GeneralSettingsEntity settings)
    {
        Logo = settings.Logo;
        SiteTitle = settings.SiteTitle;
        Description = settings.Description;
        Status = true;
    }
}
