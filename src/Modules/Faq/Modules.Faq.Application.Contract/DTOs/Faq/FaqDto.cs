namespace Modules.Faq.Application.Contract.DTOs.Faq;

public sealed class FaqDto
{
    public long Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}
