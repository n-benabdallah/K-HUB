using Hkn.Domain.Modules.Notes.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Persistence.SqlServer.Context;

public partial class HokenDbContext
{
    internal const string _schemaModuleNotes = nameof(Notes);

    public DbSet<NoteEntity> Notes => Set<NoteEntity>();
}