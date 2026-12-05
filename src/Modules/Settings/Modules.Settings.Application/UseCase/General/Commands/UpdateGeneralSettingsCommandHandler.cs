using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Settings.Application.Contract.DTOs.General;
using Modules.Settings.Application.Contract.UseCase.General.Commands;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;

namespace Modules.Settings.Application.UseCase.General.Commands;

public sealed class UpdateGeneralSettingsCommandHandler(
    IGeneralSettingsCommandRepository commandRepository)
    : ICommandHandler<UpdateGeneralSettingsCommand, GeneralSettingsDto>
{
    public async Task<Result<GeneralSettingsDto>> Handle(
        UpdateGeneralSettingsCommand command,
        CancellationToken cancellationToken)
    {
        var settings = command.Settings;
        var entity = new GeneralSettingsEntity
        {
            Id = GeneralSettingsEntity.SingletonId,
            Logo = settings.Logo,
            SiteTitle = settings.SiteTitle,
            Description = settings.Description,
            HomePageShowLatestProducts = settings.HomePageShowLatestProducts,
            HomePageShowArticles = settings.HomePageShowArticles,
            HomePageShowBrands = settings.HomePageShowBrands,
            HomePageShowRecommendedProducts = settings.HomePageShowRecommendedProducts,
            HomePageShowCategories = settings.HomePageShowCategories,
            Status = true
        };

        await commandRepository.ReplaceAsync(entity, cancellationToken);

        return Result.Success(settings);
    }
}
