using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;

public partial class HokenDbContext
{
    internal const string _schemaModuleTransactions = nameof(Transactions);

    public DbSet<TransactionEntity> Transactions => Set<TransactionEntity>();
    
    internal const string _schemaModuleTransactionsCB = nameof(TransactionsCB);

    public DbSet<TransactionCBEntity> TransactionsCB => Set<TransactionCBEntity>();
}
