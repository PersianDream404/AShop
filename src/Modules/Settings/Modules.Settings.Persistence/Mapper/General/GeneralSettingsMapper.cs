using System.Linq.Expressions;
using Modules.Settings.Application.Contract.DTOs.General;
using Modules.Settings.Domain.Entities;

namespace Modules.Settings.Persistence.Mapper.General;

public static class GeneralSettingsMapper
{
    public static Expression<Func<GeneralSettingsEntity, GeneralSettingsDto>> ToDto()
    {
        return settings => new GeneralSettingsDto
        {
            Logo = settings.Logo,
            SiteTitle = settings.SiteTitle,
            Description = settings.Description,
            HomePageShowLatestProducts = settings.HomePageShowLatestProducts,
            HomePageShowArticles = settings.HomePageShowArticles,
            HomePageShowBrands = settings.HomePageShowBrands,
            HomePageShowRecommendedProducts = settings.HomePageShowRecommendedProducts,
            HomePageShowCategories = settings.HomePageShowCategories
        };
    }
}
