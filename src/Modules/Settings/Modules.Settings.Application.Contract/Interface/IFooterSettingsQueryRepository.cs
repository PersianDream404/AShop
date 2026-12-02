using Modules.Settings.Application.Contract.DTOs.Footer;

namespace Modules.Settings.Application.Contract.Interface;

public interface IFooterSettingsQueryRepository
{
    Task<FooterSettingsDto?> GetAsync(
        bool includeInactive,
        CancellationToken cancellationToken);
}
