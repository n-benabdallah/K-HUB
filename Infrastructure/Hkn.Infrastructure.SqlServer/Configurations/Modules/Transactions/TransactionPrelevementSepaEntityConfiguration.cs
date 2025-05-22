using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class TransactionPrelevementSepaEntityConfiguration : IEntityTypeConfiguration<TransactionPrelevementSepaEntity>
{
    public void Configure(EntityTypeBuilder<TransactionPrelevementSepaEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.TransactionsPrelevementSepa), HokenDbContext._schemaModuleTransactions);

        _ = builder.Property(x => x.MandatId);
            
        _ = builder.Property(x => x.TransfertDate);

        _ = builder.Property(x => x.PrelevementDate);

        _ = builder.Property(x => x.LotId);

        _ = builder.HasOne(x => x.Lot)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.LotId);
    }
}
