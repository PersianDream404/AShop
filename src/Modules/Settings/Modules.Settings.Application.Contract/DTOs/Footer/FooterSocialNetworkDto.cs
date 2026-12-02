namespace Modules.Settings.Application.Contract.DTOs.Footer;

public sealed class FooterSocialNetworkDto
{
    public string Type { get; set; } = string.Empty;
    public string? LogoAddress { get; set; }
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int Order { get; set; }
}
