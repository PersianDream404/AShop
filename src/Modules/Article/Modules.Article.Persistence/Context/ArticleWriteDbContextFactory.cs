using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Modules.Article.Persistence.Context;

public sealed class ArticleWriteDbContextFactory
    : IDesignTimeDbContextFactory<ArticleWriteDbContext>
{
    public ArticleWriteDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseSqlServer(
                "Server=localhost;Database=ArticleDesignTime;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new ArticleWriteDbContext(options);
    }
}
