using Framwork.Bus.Command;
using Modules.Settings.Application.Contract.DTOs.AboutUs;

namespace Modules.Settings.Application.Contract.UseCase.AboutUs.Commands;

public sealed record UpdateAboutUsSettingsCommand(AboutUsSettingsDto Settings)
    : ICommand<AboutUsSettingsDto>;
