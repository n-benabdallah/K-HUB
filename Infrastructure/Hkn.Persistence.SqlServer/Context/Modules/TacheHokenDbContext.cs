using Hkn.Domain.Modules.Taches.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Persistence.SqlServer.Context;

public partial class HokenDbContext
{
    internal const string _schemaModuleTaches = nameof(Taches);

    public DbSet<TacheEntity> Taches => Set<TacheEntity>();

    public DbSet<ProcedureEntity> Procedures => Set<ProcedureEntity>();

    public DbSet<MembreEntity> Membres => Set<MembreEntity>();

    public DbSet<EquipeEntity> Equipes => Set<EquipeEntity>();
}
