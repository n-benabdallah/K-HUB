using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Application.LienTaches.Entities;
using Hkn.Domain.Modules.Relances.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext
{
    public DbSet<LiaisonNoteEntity> LiaisonsNotes => Set<LiaisonNoteEntity>();
    public DbSet<LiaisonTacheEntity> LiaisonsTaches => Set<LiaisonTacheEntity>();
    public DbSet<LiaisonRelanceEntity> LiaisonsRelances => Set<LiaisonRelanceEntity>();
    public DbSet<LiaisonHangfireRelanceEntity> LiaisonsHangfireRelances => Set<LiaisonHangfireRelanceEntity>();
}
