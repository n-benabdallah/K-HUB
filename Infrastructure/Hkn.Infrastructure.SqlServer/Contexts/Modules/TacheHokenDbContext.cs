using Hkn.Domain.Modules.LiaisonsTaches.Taches.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext
{
    internal const string _schemaModuleTaches = nameof(Taches);

    public DbSet<TacheEntity> Taches => Set<TacheEntity>();
}
