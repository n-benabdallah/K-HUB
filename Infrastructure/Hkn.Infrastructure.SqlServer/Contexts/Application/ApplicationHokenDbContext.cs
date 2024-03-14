using Hkn.Domain.Application.LiaisonsNotes.Entities;
using Hkn.Domain.Application.LiaisonsTaches.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext
{
    public DbSet<LiaisonNoteEntity> LiaisonsNotes => Set<LiaisonNoteEntity>();
    public DbSet<LiaisonTacheEntity> LiaisonsTaches => Set<LiaisonTacheEntity>();
}
