using Hkn.Domain.Modules.LiaisonsNotes.Entities;
using Hkn.Domain.Modules.LiaisonsTaches.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext
{
    public DbSet<LiaisonNoteEntity> LiaisonsNotes => Set<LiaisonNoteEntity>();
    public DbSet<LiaisonTacheEntity> LiaisonsTaches => Set<LiaisonTacheEntity>();
}
