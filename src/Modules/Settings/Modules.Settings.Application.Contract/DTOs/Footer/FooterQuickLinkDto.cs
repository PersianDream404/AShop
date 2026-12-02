namespace Modules.Settings.Application.Contract.DTOs.Footer;

public sealed class FooterQuickLinkDto
{
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int Order { get; set; }
}
