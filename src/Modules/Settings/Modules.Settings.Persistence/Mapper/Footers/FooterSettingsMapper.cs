using System.Linq.Expressions;
using Modules.Settings.Application.Contract.DTOs.Footer;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Mapper.Footers;

public static class FooterSettingsMapper
{
    public static Expression<Func<FooterSettingsEntity, FooterSettingsDto>> ToDto(
        bool includeInactive)
    {
        return settings => new FooterSettingsDto
        {
            LogoAddress = settings.LogoAddress,
            Title = settings.Title,
            LandlinePhone = settings.LandlinePhone,
            MobilePhone = settings.MobilePhone,
            CompanyAddress = settings.CompanyAddress,
            QuickLinksTitle = settings.QuickLinksTitle,
            SocialNetworksTitle = settings.SocialNetworksTitle,
            QuickLinks = settings.QuickLinks
                .Where(link => includeInactive || link.IsActive)
                .OrderBy(link => link.Order)
                .ThenBy(link => link.Title)
                .Select(link => new FooterQuickLinkDto
                {
                    Title = link.Title,
                    Address = link.Address,
                    IsActive = link.IsActive,
                    Order = link.Order
                })
                .ToList(),
            SocialNetworks = settings.SocialNetworks
                .Where(network => includeInactive || network.IsActive)
                .OrderBy(network => network.Order)
                .ThenBy(network => network.Type)
                .Select(network => new FooterSocialNetworkDto
                {
                    Type = network.Type,
                    LogoAddress = network.LogoAddress,
                    Address = network.Address,
                    IsActive = network.IsActive,
                    Order = network.Order
                })
                .ToList(),
            CompanyDocuments = settings.CompanyDocuments
                .Select(document => new FooterCompanyDocumentDto
                {
                    Title = document.Title,
                    ImageAddress = document.ImageAddress,
                    Link = document.Link
                })
                .ToList(),
            StoreBenefits = settings.StoreBenefits
                .Select(benefit => new FooterStoreBenefitDto
                {
                    Title = benefit.Title,
                    IconName = benefit.IconName
                })
                .ToList()
        };
    }
}
