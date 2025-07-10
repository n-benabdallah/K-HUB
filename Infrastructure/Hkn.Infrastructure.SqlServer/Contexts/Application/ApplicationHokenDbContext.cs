using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Application.LienTaches.Entities;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext
{
    public DbSet<LienNoteEntity> LiensNotes => Set<LienNoteEntity>();
    public DbSet<LienTacheEntity> LiensTaches => Set<LienTacheEntity>();
    public DbSet<LienRelanceEntity> LiensRelances => Set<LienRelanceEntity>();
    public DbSet<LienHangfireRelanceEntity> LiensHangfireRelances => Set<LienHangfireRelanceEntity>();
    public DbSet<LienSystempayTransactionCBEntity> LiensSystempayTransactionsCB => Set<LienSystempayTransactionCBEntity>();
    public DbSet<LienSystempayTransactionPrelevementCBEntity> LiensSystempayTransactionsPrelevementCB => Set<LienSystempayTransactionPrelevementCBEntity>();
    public DbSet<LienSystempayAbonnementEntity> LiensSystempayAbonnements => Set<LienSystempayAbonnementEntity>();
}
