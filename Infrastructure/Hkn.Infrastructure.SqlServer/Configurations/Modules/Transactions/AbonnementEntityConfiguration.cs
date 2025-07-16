using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class AbonnementEntityConfiguration : IEntityTypeConfiguration<AbonnementEntity>
{
    public void Configure(EntityTypeBuilder<AbonnementEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Abonnements), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.MontantInitial)
            .IsRequired();

        _ = builder.Property(x => x.MontantRecurrent)
            .IsRequired();

        _ = builder.Property(x => x.DebutDate)
            .IsRequired();

        _ = builder.Property(x => x.FinDate)
            .IsRequired();

        _ = builder.Property(x => x.Frequence)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.PrelevementJour)
            .IsRequired();

        _ = builder.Property(x => x.CBInfosId);

        _ = builder.ConfigureBornableEntity();
    }
}
