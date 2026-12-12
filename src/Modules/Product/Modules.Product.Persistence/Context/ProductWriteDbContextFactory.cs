using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SharedKernel.Constants;

namespace Modules.Product.Persistence.Context;

public sealed class ProductWriteDbContextFactory
    : IDesignTimeDbContextFactory<ProductWriteDbContext>
{
    public ProductWriteDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<BaseDbContext>()
            .UseSqlServer(
                AppSetting.ConnectionString)
            .Options;

        return new ProductWriteDbContext(options);
    }
}
