using SharedKernel.Base;

namespace Modules.Settings.Domain.Entities;

public sealed class FooterQuickLinkEntity : BaseEntityIdentity
{
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int Order { get; set; }
    public long FooterSettingsId { get; set; }
    public FooterSettingsEntity FooterSettings { get; set; } = null!;

    public void SoftDelete() => Deleted = true;
}
