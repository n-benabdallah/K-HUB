using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class LotPrelevementsEntityConfiguration : IEntityTypeConfiguration<LotPrelevementsEntity>
{
    public void Configure(EntityTypeBuilder<LotPrelevementsEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.LotsPrelevements), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Transactions)
            .IsRequired();

        _ = builder.Property(x => x.DateTransfert)
            .IsRequired();
    }
}