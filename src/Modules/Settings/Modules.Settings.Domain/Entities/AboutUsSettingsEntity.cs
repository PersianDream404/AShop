using SharedKernel.Base;

namespace Modules.Settings.Domain.Entities;

public sealed class AboutUsSettingsEntity : BaseEntityIdentity
{
    public const long SingletonId = 1;

    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ImageAddress { get; set; }

    public void UpdateFrom(AboutUsSettingsEntity settings)
    {
        Title = settings.Title;
        Content = settings.Content;
        ImageAddress = settings.ImageAddress;
        Status = true;
    }
}
