using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Persistence.SqlServer.Factory;
internal class HokenDbContextFactory : DesignTimeDbContextFactoryBase<HokenDbContext>
{
    protected override HokenDbContext CreateNewInstance(DbContextOptions<HokenDbContext> options)
    {
        return new HokenDbContext(options);
    }
}
