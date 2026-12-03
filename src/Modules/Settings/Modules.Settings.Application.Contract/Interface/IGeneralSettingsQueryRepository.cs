using Modules.Settings.Application.Contract.DTOs.General;

namespace Modules.Settings.Application.Contract.Interface;

public interface IGeneralSettingsQueryRepository
{
    Task<GeneralSettingsDto?> GetAsync(CancellationToken cancellationToken);
}
