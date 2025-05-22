using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class TransactionVirementEntityConfiguration : IEntityTypeConfiguration<TransactionVirementEntity>
{
    public void Configure(EntityTypeBuilder<TransactionVirementEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.TransactionsVirement), HokenDbContext._schemaModuleTransactions);

        _ = builder.Property(x => x.ClientRibId)
            .IsRequired();

        _ = builder.Property(x => x.TransfertDate);

        _ = builder.Property(x => x.VirementDate);
    }
}
