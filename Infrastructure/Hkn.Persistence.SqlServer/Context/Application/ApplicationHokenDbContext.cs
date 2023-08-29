using Hkn.Domain.Temporaries.Projets;
using Hkn.Domain.Temporaries.Users;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Persistence.SqlServer.Context;

public partial class HokenDbContext
{
    internal const string _schemaApplication = "Application";

    public DbSet<UserEntity> Users => Set<UserEntity>();

    public DbSet<ProjetEntity> Projets => Set<ProjetEntity>();

    public DbSet<ProjetNoteEntity> ProjetNotes => Set<ProjetNoteEntity>();

    public DbSet<ProjetTacheEntity> ProjetTaches => Set<ProjetTacheEntity>();
}
