using Framwork.Bus.Command;
using Modules.Settings.Application.Contract.DTOs.General;

namespace Modules.Settings.Application.Contract.UseCase.General.Commands;

public sealed record UpdateGeneralSettingsCommand(GeneralSettingsDto Settings)
    : ICommand<GeneralSettingsDto>;
