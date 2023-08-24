using Hkn.Domain.Projet;
using Hkn.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Persistence.SqlServer.Context;

public partial class HokenDbContext
{
    internal const string _schemaApplication = "Application";

    public DbSet<UserEntity> Users => Set<UserEntity>();

    public DbSet<ProjetEntity> Projets => Set<ProjetEntity>();
}
