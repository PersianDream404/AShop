using SharedKernel.Base;
using SharedKernel.Models;

namespace Modules.Settings.Domain.Entities;

public sealed class FooterSettingsEntity : BaseEntityIdentity
{
    public const long SingletonId = 1;

    public FileReference? Logo { get; set; }
    public string? Title { get; set; }
    public string? LandlinePhone { get; set; }
    public string? MobilePhone { get; set; }
    public string? CompanyAddress { get; set; }
    public string? QuickLinksTitle { get; set; }
    public string? SocialNetworksTitle { get; set; }
    public ICollection<FooterQuickLinkEntity> QuickLinks { get; set; } = [];
    public ICollection<FooterSocialNetworkEntity> SocialNetworks { get; set; } = [];
    public ICollection<FooterCompanyDocumentEntity> CompanyDocuments { get; set; } = [];
    public ICollection<FooterStoreBenefitEntity> StoreBenefits { get; set; } = [];

    public void Active() => Status = true;

    public void UpdateFrom(FooterSettingsEntity settings)
    {
        Logo = settings.Logo;
        Title = settings.Title;
        LandlinePhone = settings.LandlinePhone;
        MobilePhone = settings.MobilePhone;
        CompanyAddress = settings.CompanyAddress;
        QuickLinksTitle = settings.QuickLinksTitle;
        SocialNetworksTitle = settings.SocialNetworksTitle;
        Active();

        foreach (var link in QuickLinks)
            link.SoftDelete();
        foreach (var network in SocialNetworks)
            network.SoftDelete();
        foreach (var document in CompanyDocuments)
            document.SoftDelete();
        foreach (var benefit in StoreBenefits)
            benefit.SoftDelete();

        foreach (var link in settings.QuickLinks)
            QuickLinks.Add(link);
        foreach (var network in settings.SocialNetworks)
            SocialNetworks.Add(network);
        foreach (var document in settings.CompanyDocuments)
            CompanyDocuments.Add(document);
        foreach (var benefit in settings.StoreBenefits)
            StoreBenefits.Add(benefit);
    }
}
