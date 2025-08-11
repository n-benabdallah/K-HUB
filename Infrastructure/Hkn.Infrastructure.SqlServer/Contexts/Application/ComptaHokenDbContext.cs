using Hkn.Domain.Application.CoucheCompta.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;

public partial class HokenDbContext
{
    internal const string _schemaCoucheCompta = "Compta";

    public DbSet<EcheanceEntity> Echeances => Set<EcheanceEntity>();
    public DbSet<QuittanceEntity> Quittances => Set<QuittanceEntity>();
    public DbSet<QuittanceAssuranceEntity> QuittancesAssurance => Set<QuittanceAssuranceEntity>();
    public DbSet<LienQuittance_TransactionEntity> LiensQuittances_Transactions => Set<LienQuittance_TransactionEntity>();
}
