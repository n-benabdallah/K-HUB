using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class LienSystempayAbonnementEntityConfiguration : IEntityTypeConfiguration<LienSystempayAbonnementEntity>
{
    public void Configure(EntityTypeBuilder<LienSystempayAbonnementEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.LiensSystempayAbonnements), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => new { x.ModuleId, x.SystempayId });

        _ = builder.Property(x => x.Alias)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = builder.ConfigureAuditableEntity();
    }
}
