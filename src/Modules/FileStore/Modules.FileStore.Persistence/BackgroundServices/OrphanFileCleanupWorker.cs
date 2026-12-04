using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Modules.FileStore.Application.Contract.Interface.Services;
using Modules.FileStore.Domain.Enums;
using Modules.FileStore.Persistence.Context;
using SharedKernel.Interface;

namespace Modules.FileStore.Persistence.BackgroundServices;

public sealed class OrphanFileCleanupWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OrphanFileCleanupWorker> logger) : BackgroundService
{
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromHours(6);
    private static readonly TimeSpan UnreferencedGracePeriod = TimeSpan.FromHours(24);
    private const int BatchSize = 100;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to clean up orphaned files.");
            }

            await Task.Delay(CleanupInterval, stoppingToken);
        }
    }

    private async Task CleanupBatchAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<FileStoreWriteDbContext>();
        var storage = services.GetRequiredService<IFileStorageService>();
        var scanners = services.GetServices<IFileReferenceScanner>().ToArray();

        if (scanners.Length == 0)
        {
            logger.LogError("No file reference scanners are registered; cleanup was skipped.");
            return;
        }

        var cutoff = DateTime.UtcNow - UnreferencedGracePeriod;
        var candidates = await context.FileStores
            .Where(file =>
                file.IsCleanupEligible &&
                file.FileProvider == FileProvider.Local &&
                file.UploadDate <= cutoff)
            .OrderBy(file => file.UploadDate)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        if (candidates.Count == 0)
            return;

        var fileIds = candidates.Select(file => file.Id).ToArray();
        var referencedIds = new HashSet<long>();
        foreach (var scanner in scanners)
        {
            var foundIds = await scanner.FindReferencedFileIdsAsync(fileIds, cancellationToken);
            referencedIds.UnionWith(foundIds);
        }

        foreach (var file in candidates)
        {
            if (referencedIds.Contains(file.Id))
                continue;

            if (string.IsNullOrWhiteSpace(file.FilePath))
            {
                logger.LogWarning("Skipping orphaned file record {FileId} because it has no path.", file.Id);
                continue;
            }

            await storage.DeleteAsync(file.FilePath, cancellationToken);
            context.FileStores.Remove(file);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
