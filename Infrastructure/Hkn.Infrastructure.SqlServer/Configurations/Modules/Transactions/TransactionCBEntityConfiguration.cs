using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class TransactionCBEntityConfiguration : IEntityTypeConfiguration<TransactionCBEntity>
{
    public void Configure(EntityTypeBuilder<TransactionCBEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.TransactionsCB), HokenDbContext._schemaModuleTransactionsCB);


        _ = builder.Property(x => x.DateExpirationLien)
            .IsRequired();
    }
}
