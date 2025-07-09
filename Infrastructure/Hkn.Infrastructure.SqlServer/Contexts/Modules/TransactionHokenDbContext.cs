using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;

public partial class HokenDbContext
{
    internal const string _schemaModuleTransactions = nameof(Transactions);

    public DbSet<TransactionEntity> Transactions => Set<TransactionEntity>();
    public DbSet<TransactionCBEntity> TransactionsCB => Set<TransactionCBEntity>();
    public DbSet<TransactionVirementEntity> TransactionsVirement => Set<TransactionVirementEntity>();
    public DbSet<TransactionPrelevementCBEntity> TransactionsPrelevementCB => Set<TransactionPrelevementCBEntity>();
    public DbSet<TransactionPrelevementSepaEntity> TransactionsPrelevementSepa => Set<TransactionPrelevementSepaEntity>();
    public DbSet<MandatEntity> Mandats => Set<MandatEntity>();
    public DbSet<LotPrelevementsEntity> LotsPrelevements => Set<LotPrelevementsEntity>();
    public DbSet<TransactionRibEntity> TransactionsRib => Set<TransactionRibEntity>();
    public DbSet<LotVirementsEntity> LotsVirements => Set<LotVirementsEntity>();
    public DbSet<CBInfosEntity> CBInfos => Set<CBInfosEntity>();
    public DbSet<AbonnementEntity> Abonnements => Set<AbonnementEntity>();
}
