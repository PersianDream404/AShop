using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Settings.Application.Contract.DTOs.AboutUs;
using Modules.Settings.Application.Contract.UseCase.AboutUs.Commands;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Domain.Interface;

namespace Modules.Settings.Application.UseCase.AboutUs.Commands;

public sealed class UpdateAboutUsSettingsCommandHandler(
    IAboutUsSettingsCommandRepository commandRepository)
    : ICommandHandler<UpdateAboutUsSettingsCommand, AboutUsSettingsDto>
{
    public async Task<Result<AboutUsSettingsDto>> Handle(
        UpdateAboutUsSettingsCommand command,
        CancellationToken cancellationToken)
    {
        var settings = command.Settings;
        var entity = new AboutUsSettingsEntity
        {
            Id = AboutUsSettingsEntity.SingletonId,
            Title = settings.Title,
            Content = settings.Content,
            ImageAddress = settings.ImageAddress,
            Status = true
        };

        await commandRepository.ReplaceAsync(entity, cancellationToken);

        return Result.Success(settings);
    }
}
