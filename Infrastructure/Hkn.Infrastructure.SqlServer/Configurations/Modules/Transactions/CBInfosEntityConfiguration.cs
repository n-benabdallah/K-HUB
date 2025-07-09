using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class CBInfosEntityConfiguration : IEntityTypeConfiguration<CBInfosEntity>
{
    public void Configure(EntityTypeBuilder<CBInfosEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.CBInfos), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Alias)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = builder.Property(x => x.Pan)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = builder.ConfigureBornableEntity();
    }
}