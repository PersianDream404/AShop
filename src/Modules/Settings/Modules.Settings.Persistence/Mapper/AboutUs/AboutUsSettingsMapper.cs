using System.Linq.Expressions;
using Modules.Settings.Application.Contract.DTOs.AboutUs;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Mapper.AboutUs;

public static class AboutUsSettingsMapper
{
    public static Expression<Func<AboutUsSettingsEntity, AboutUsSettingsDto>> ToDto()
    {
        return settings => new AboutUsSettingsDto
        {
            Title = settings.Title,
            Content = settings.Content,
            ImageAddress = settings.ImageAddress
        };
    }
}
