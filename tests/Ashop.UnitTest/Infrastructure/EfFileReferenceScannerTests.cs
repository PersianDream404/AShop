using FluentAssertions;
using Infrastructure.Context;
using Infrastructure.FileReferences;
using Microsoft.EntityFrameworkCore;
using Modules.Article.Domain.Entities;
using Modules.Article.Persistence.Context;
using SharedKernel.Models;

namespace Ashop.UnitTest.Infrastructure;

public sealed class EfFileReferenceScannerTests
{
    [Fact]
    public async Task FindReferencedFileIdsAsync_ReturnsOnlyLiveReferencesMatchingCandidates()
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ArticleWriteDbContext(options);
        context.Articles.AddRange(
            new ArticleEntity { Image = new FileReference { FileId = 42 } },
            new ArticleEntity { Image = new FileReference { FileId = 43 }, Deleted = true },
            new ArticleEntity());
        await context.SaveChangesAsync();

        var scanner = new EfFileReferenceScanner<ArticleWriteDbContext>(context);
        var result = await scanner.FindReferencedFileIdsAsync([42, 43, 44], CancellationToken.None);

        result.Should().BeEquivalentTo([42L]);
    }
}
