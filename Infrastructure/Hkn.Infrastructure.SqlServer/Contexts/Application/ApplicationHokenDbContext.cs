using Hkn.Domain.Application.LiaisonsNotes.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext
{
    public DbSet<LiaisonNoteEntity> LiaisonNotes => Set<LiaisonNoteEntity>();
}
