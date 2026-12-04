using SharedKernel.Base;
using SharedKernel.Models;

namespace Modules.Settings.Domain.Entities;

public sealed class FooterCompanyDocumentEntity : BaseEntityIdentity
{
    public string Title { get; set; } = string.Empty;
    public FileReference Image { get; set; } = new();
    public string Link { get; set; } = string.Empty;
    public long FooterSettingsId { get; set; }
    public FooterSettingsEntity FooterSettings { get; set; } = null!;

    public void SoftDelete() => Deleted = true;
}
