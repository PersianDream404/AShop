using Microsoft.EntityFrameworkCore;
using Modules.Settings.Application.Contract.DTOs.General;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Persistence.Context;
using Modules.Settings.Persistence.Mapper.General;

namespace Modules.Settings.Persistence.Repositories;

public sealed class GeneralSettingsQueryRepository(SettingsReadDbContext context)
    : IGeneralSettingsQueryRepository
{
    public Task<GeneralSettingsDto?> GetAsync(CancellationToken cancellationToken)
    {
        return context.GeneralSettings
            .AsNoTracking()
            .Where(settings =>
                settings.Id == GeneralSettingsEntity.SingletonId && settings.Status)
            .Select(GeneralSettingsMapper.ToDto())
            .SingleOrDefaultAsync(cancellationToken);
    }
}
