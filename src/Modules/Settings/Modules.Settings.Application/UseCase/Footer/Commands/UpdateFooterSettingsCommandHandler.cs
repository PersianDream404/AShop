using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Settings.Application.Contract.DTOs.Footer;
using Modules.Settings.Application.Contract.UseCase.Footer.Commands;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;

namespace Modules.Settings.Application.UseCase.Footer.Commands;

public sealed class UpdateFooterSettingsCommandHandler(
    IFooterSettingsCommandRepository commandRepository)
    : ICommandHandler<UpdateFooterSettingsCommand, FooterSettingsDto>
{
    public async Task<Result<FooterSettingsDto>> Handle(
        UpdateFooterSettingsCommand command,
        CancellationToken cancellationToken)
    {
        var settings = command.Settings;

        var entity = new FooterSettingsEntity
        {
            Id = FooterSettingsEntity.SingletonId,
            Logo = settings.Logo,
            Title = settings.Title,
            LandlinePhone = settings.LandlinePhone,
            MobilePhone = settings.MobilePhone,
            CompanyAddress = settings.CompanyAddress,
            QuickLinksTitle = settings.QuickLinksTitle,
            SocialNetworksTitle = settings.SocialNetworksTitle,
            Status = true,
            QuickLinks = settings.QuickLinks.Select(link => new FooterQuickLinkEntity
            {
                Title = link.Title,
                Address = link.Address,
                IsActive = link.IsActive,
                Order = link.Order
            }).ToList(),
            SocialNetworks = settings.SocialNetworks.Select(network => new FooterSocialNetworkEntity
            {
                Type = network.Type,
                Logo = network.Logo,
                Address = network.Address,
                IsActive = network.IsActive,
                Order = network.Order
            }).ToList(),
            CompanyDocuments = settings.CompanyDocuments.Select(document => new FooterCompanyDocumentEntity
            {
                Title = document.Title,
                Image = document.Image!,
                Link = document.Link
            }).ToList(),
            StoreBenefits = settings.StoreBenefits.Select(benefit => new FooterStoreBenefitEntity
            {
                Title = benefit.Title,
                IconName = benefit.IconName
            }).ToList()
        };

        await commandRepository.ReplaceAsync(entity, cancellationToken);

        return Result.Success(settings);
    }
}
