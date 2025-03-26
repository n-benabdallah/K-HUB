using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class LienSystempayTransactionEntityConfiguration : IEntityTypeConfiguration<LienSystempayTransactionEntity>
{
    public void Configure(EntityTypeBuilder<LienSystempayTransactionEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.LiensSystempayTransactions), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => new { x.ModuleId, x.SystempayId });

        _ = builder.Property(x => x.LienTransaction)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();
    }
}
