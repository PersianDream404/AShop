using SharedKernel.Models;

namespace Modules.Settings.Application.Contract.DTOs.Footer;

public sealed class FooterSettingsDto
{
    public FileReference? Logo { get; set; }
    public string? Title { get; set; }
    public string? LandlinePhone { get; set; }
    public string? MobilePhone { get; set; }
    public string? CompanyAddress { get; set; }
    public string? QuickLinksTitle { get; set; }
    public string? SocialNetworksTitle { get; set; }
    public List<FooterQuickLinkDto> QuickLinks { get; set; } = [];
    public List<FooterSocialNetworkDto> SocialNetworks { get; set; } = [];
    public List<FooterCompanyDocumentDto> CompanyDocuments { get; set; } = [];
    public List<FooterStoreBenefitDto> StoreBenefits { get; set; } = [];
}
