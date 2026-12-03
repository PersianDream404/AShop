using SharedKernel.Base;

namespace Modules.Settings.Domain.Entities;

public sealed class FooterStoreBenefitEntity : BaseEntityIdentity
{
    public string Title { get; set; } = string.Empty;
    public string IconName { get; set; } = string.Empty;
    public long FooterSettingsId { get; set; }
    public FooterSettingsEntity FooterSettings { get; set; } = null!;

    public void SoftDelete() => Deleted = true;
}
