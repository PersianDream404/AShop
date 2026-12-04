using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Modules.Faq.Persistence.Context;

public sealed class FaqWriteDbContextFactory : IDesignTimeDbContextFactory<FaqWriteDbContext>
{
    public FaqWriteDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseSqlServer(
                "Server=localhost;Database=FaqDesignTime;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new FaqWriteDbContext(options);
    }
}
