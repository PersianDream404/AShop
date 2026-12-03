using SharedKernel.Base;

namespace Modules.Settings.Domain.Entities;

public sealed class FooterCompanyDocumentEntity : BaseEntityIdentity
{
    public string Title { get; set; } = string.Empty;
    public string ImageAddress { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
    public long FooterSettingsId { get; set; }
    public FooterSettingsEntity FooterSettings { get; set; } = null!;

    public void SoftDelete() => Deleted = true;
}
