using SharedKernel.Models;

namespace Modules.Settings.Application.Contract.DTOs.General;

public sealed class GeneralSettingsDto
{
    public FileReference? Logo { get; set; }
    public string SiteTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool HomePageShowLatestProducts { get; set; } = true;
    public bool HomePageShowArticles { get; set; } = true;
    public bool HomePageShowBrands { get; set; } = true;
    public bool HomePageShowRecommendedProducts { get; set; } = true;
    public bool HomePageShowCategories { get; set; } = true;
}
