using SharedKernel.Base;
using SharedKernel.Models;

namespace Modules.Settings.Domain.Entities;

public sealed class GeneralSettingsEntity : BaseEntityIdentity
{
    public const long SingletonId = 1;

    public FileReference? Logo { get; set; }
    public string SiteTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool HomePageShowLatestProducts { get; set; } = true;
    public bool HomePageShowArticles { get; set; } = true;
    public bool HomePageShowBrands { get; set; } = true;
    public bool HomePageShowRecommendedProducts { get; set; } = true;
    public bool HomePageShowCategories { get; set; } = true;

    public void UpdateFrom(GeneralSettingsEntity settings)
    {
        Logo = settings.Logo;
        SiteTitle = settings.SiteTitle;
        Description = settings.Description;
        HomePageShowLatestProducts = settings.HomePageShowLatestProducts;
        HomePageShowArticles = settings.HomePageShowArticles;
        HomePageShowBrands = settings.HomePageShowBrands;
        HomePageShowRecommendedProducts = settings.HomePageShowRecommendedProducts;
        HomePageShowCategories = settings.HomePageShowCategories;
        Status = true;
    }
}
