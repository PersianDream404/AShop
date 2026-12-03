using Microsoft.EntityFrameworkCore;
using Modules.Settings.Application.Contract.DTOs.AboutUs;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Persistence.Context;
using Modules.Settings.Persistence.Mapper.AboutUs;

namespace Modules.Settings.Persistence.Repositories;

public sealed class AboutUsSettingsQueryRepository(SettingsReadDbContext context)
    : IAboutUsSettingsQueryRepository
{
    public Task<AboutUsSettingsDto?> GetAsync(CancellationToken cancellationToken)
    {
        return context.AboutUsSettings
            .AsNoTracking()
            .Where(settings =>
                settings.Id == AboutUsSettingsEntity.SingletonId && settings.Status)
            .Select(AboutUsSettingsMapper.ToDto())
            .SingleOrDefaultAsync(cancellationToken);
    }
}
