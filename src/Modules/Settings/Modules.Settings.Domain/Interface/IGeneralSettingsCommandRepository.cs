using Modules.Settings.Domain.Entities;
using SharedKernel.Interface.Repositories;

namespace Modules.Settings.Domain.Interface;

public interface IGeneralSettingsCommandRepository : ICommandRepository<GeneralSettingsEntity>
{
    Task ReplaceAsync(GeneralSettingsEntity settings, CancellationToken cancellationToken);
}
