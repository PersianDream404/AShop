using SharedKernel.Base;

namespace Modules.Settings.Domain.Entities;

public sealed class GeneralSettingsEntity : BaseEntityIdentity
{
    public const long SingletonId = 1;

    public string? LogoAddress { get; set; }
    public string SiteTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public void UpdateFrom(GeneralSettingsEntity settings)
    {
        LogoAddress = settings.LogoAddress;
        SiteTitle = settings.SiteTitle;
        Description = settings.Description;
        Status = true;
    }
}
