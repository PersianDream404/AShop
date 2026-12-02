using Framwork.Bus.Command;
using Modules.Settings.Application.Contract.DTOs.Footer;

namespace Modules.Settings.Application.Contract.UseCase.Footer.Commands;

public sealed record UpdateFooterSettingsCommand(FooterSettingsDto Settings)
    : ICommand<FooterSettingsDto>;
