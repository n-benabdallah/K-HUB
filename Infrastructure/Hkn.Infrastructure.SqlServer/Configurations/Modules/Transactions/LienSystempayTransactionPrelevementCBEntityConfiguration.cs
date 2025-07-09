using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class LienSystempayTransactionPrelevementCBEntityConfiguration : IEntityTypeConfiguration<LienSystempayTransactionPrelevementCBEntity>
{
    public void Configure(EntityTypeBuilder<LienSystempayTransactionPrelevementCBEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.LiensSystempayTransactionsPrelevementCB), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => new { x.ModuleId, x.SystempayId });

        _ = builder.Property(x => x.UrlTransaction)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();
    }
}