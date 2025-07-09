using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class LienSystempayTransactionCBEntityConfiguration : IEntityTypeConfiguration<LienSystempayTransactionCBEntity>
{
    public void Configure(EntityTypeBuilder<LienSystempayTransactionCBEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.LiensSystempayTransactionsCB), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => new { x.ModuleId, x.SystempayId });

        _ = builder.Property(x => x.UrlTransaction)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();
    }
}
