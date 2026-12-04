namespace SharedKernel.Interface;

public interface IFileReferenceScanner
{
    Task<IReadOnlyCollection<long>> FindReferencedFileIdsAsync(
        IReadOnlyCollection<long> fileIds,
        CancellationToken cancellationToken);
}
