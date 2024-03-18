using Hkn.Domain.Modules.LiaisonsNotes.Notes.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext
{
    internal const string _schemaModuleNotes = nameof(Notes);

    public DbSet<NoteEntity> Notes => Set<NoteEntity>();
}