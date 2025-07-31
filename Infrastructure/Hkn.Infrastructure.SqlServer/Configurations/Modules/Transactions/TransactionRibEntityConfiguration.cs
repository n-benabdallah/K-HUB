using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class TransactionRibEntityConfiguration : IEntityTypeConfiguration<TransactionRibEntity>
{
    public void Configure(EntityTypeBuilder<TransactionRibEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.TransactionsRib), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => x.Id);

        _ = builder.ConfigureCoordonneesBancairesEntity();

        _ = builder.ConfigureAuditableEntity();
    }
}
