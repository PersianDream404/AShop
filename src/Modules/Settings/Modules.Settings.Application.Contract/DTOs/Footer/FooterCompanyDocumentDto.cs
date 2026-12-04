using SharedKernel.Models;

namespace Modules.Settings.Application.Contract.DTOs.Footer;

public sealed class FooterCompanyDocumentDto
{
    public string Title { get; set; } = string.Empty;
    public FileReference? Image { get; set; }
    public string Link { get; set; } = string.Empty;
}
