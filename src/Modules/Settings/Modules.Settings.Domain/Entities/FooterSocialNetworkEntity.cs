using SharedKernel.Base;
using SharedKernel.Models;

namespace Modules.Settings.Domain.Entities;

public sealed class FooterSocialNetworkEntity : BaseEntityIdentity
{
    public string Type { get; set; } = string.Empty;
    public FileReference? Logo { get; set; }
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int Order { get; set; }
    public long FooterSettingsId { get; set; }
    public FooterSettingsEntity FooterSettings { get; set; } = null!;

    public void SoftDelete() => Deleted = true;
}
