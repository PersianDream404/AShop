using Modules.Settings.Domain.Entities;
using SharedKernel.Interface.Repositories;

namespace Modules.Settings.Domain.Interface;

public interface IAboutUsSettingsCommandRepository : ICommandRepository<AboutUsSettingsEntity>
{
    Task ReplaceAsync(AboutUsSettingsEntity settings, CancellationToken cancellationToken);
}
