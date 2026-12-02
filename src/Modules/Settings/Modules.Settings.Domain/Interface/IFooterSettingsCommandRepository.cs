using Modules.Settings.Domain.Entities;
using SharedKernel.Interface.Repositories;

namespace Modules.Settings.Domain.Interface;

public interface IFooterSettingsCommandRepository : ICommandRepository<FooterSettingsEntity>
{
    Task ReplaceAsync(FooterSettingsEntity settings, CancellationToken cancellationToken);
}
