using SharedKernel.Base;

namespace Modules.Settings.Domain.Entities;

public sealed class FooterSettingsEntity : BaseEntityIdentity
{
    public const long SingletonId = 1;

    public string? LogoAddress { get; set; }
    public string? Title { get; set; }
    public string? LandlinePhone { get; set; }
    public string? MobilePhone { get; set; }
    public ICollection<FooterQuickLinkEntity> QuickLinks { get; set; } = [];
    public ICollection<FooterSocialNetworkEntity> SocialNetworks { get; set; } = [];
}
