using Modules.Settings.Application.Contract.DTOs.AboutUs;

namespace Modules.Settings.Application.Contract.Interface;

public interface IAboutUsSettingsQueryRepository
{
    Task<AboutUsSettingsDto?> GetAsync(CancellationToken cancellationToken);
}
