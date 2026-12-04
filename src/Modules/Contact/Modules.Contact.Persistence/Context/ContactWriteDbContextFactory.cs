using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Modules.Contact.Persistence.Context;

public sealed class ContactWriteDbContextFactory
    : IDesignTimeDbContextFactory<ContactWriteDbContext>
{
    public ContactWriteDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseSqlServer(
                "Server=localhost;Database=ContactDesignTime;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new ContactWriteDbContext(options);
    }
}
