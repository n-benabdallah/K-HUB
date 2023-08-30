using Hkn.Domain.Modules.Notes.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Persistence.SqlServer.Context;

public partial class HokenDbContext
{
    internal const string _schemaModuleNotes = nameof(Notes);

    public DbSet<NoteEntity> Notes => Set<NoteEntity>();
}