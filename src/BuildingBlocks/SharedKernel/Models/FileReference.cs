using SharedKernel.Interface;

namespace SharedKernel.Models;

public sealed class FileReference : IFileIdReference
{
    public string? Url { get; set; }
    public long? FileId { get; set; }
}
