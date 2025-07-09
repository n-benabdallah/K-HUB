using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class TransactionPrelevementCBEntityConfiguration : IEntityTypeConfiguration<TransactionPrelevementCBEntity>
{
    public void Configure(EntityTypeBuilder<TransactionPrelevementCBEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.TransactionsPrelevementCB), HokenDbContext._schemaModuleTransactions);

        _ = builder.Property(x => x.PrelevementDate)
            .IsRequired();

        _ = builder.Property(x => x.AbonnementId);

        _ = builder.HasOne(x => x.Abonnement)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.AbonnementId);
    }
}