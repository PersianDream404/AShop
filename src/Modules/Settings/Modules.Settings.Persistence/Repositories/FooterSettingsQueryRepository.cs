using Microsoft.EntityFrameworkCore;
using Modules.Settings.Application.Contract.DTOs.Footer;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Domain.Entities;
using Modules.Settings.Persistence.Context;
using Modules.Settings.Persistence.Mapper.Footers;

namespace Modules.Settings.Persistence.Repositories;

public sealed class FooterSettingsQueryRepository(SettingsReadDbContext context)
    : IFooterSettingsQueryRepository
{
    public async Task<FooterSettingsDto?> GetAsync(
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        return await context.FooterSettings
            .AsNoTracking()
            .Where(item => item.Id == FooterSettingsEntity.SingletonId && item.Status)
            .Select(FooterSettingsMapper.ToDto(includeInactive))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
