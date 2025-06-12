using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class LotVirementsEntityConfiguration : IEntityTypeConfiguration<LotVirementsEntity>
{
    public void Configure(EntityTypeBuilder<LotVirementsEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.LotsVirements), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.TransfertDate)
            .IsRequired();

        _ = builder.Property(x => x.NombreTransactions)
            .IsRequired();

        _ = builder.Property(x => x.SommeTotale)
            .IsRequired();

        _ = builder.ConfigureAuditableEntity();
    }
}
