using Framwork.Bus.Query;
using Modules.Settings.Application.Contract.DTOs.Footer;

namespace Modules.Settings.Application.Contract.UseCase.Footer.Queries;

public sealed record GetFooterSettingsQuery(bool IncludeInactive)
    : IQuery<FooterSettingsDto>;
