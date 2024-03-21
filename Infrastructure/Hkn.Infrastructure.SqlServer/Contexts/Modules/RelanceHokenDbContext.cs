using Hkn.Domain.Modules.Relances.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext
{
    internal const string _schemaModuleRelances = nameof(Relances);

    public DbSet<RelanceEntity> Relances => Set<RelanceEntity>();
}
