using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

class TransactionEntityConfiguration : IEntityTypeConfiguration<TransactionEntity>
{
    public void Configure(EntityTypeBuilder<TransactionEntity> builder)
    {
        _ = builder.UseTptMappingStrategy();

        _ = builder.ToTable(nameof(IHokenDbContext.Transactions), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ApplicationId)
            .IsRequired();

        _ = builder.Property(x => x.Statut)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Mode)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Montant)
            .IsRequired();

        _ = builder.Property(x => x.Devise)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Libelle)
            .HasMaxLength(Constantes.StringLong);

        _ = builder.Property(x => x.HokenRibId)
            .IsRequired();

        _ = builder.Property(x => x.TransactionDate);

        _ = builder.Property(x => x.QuittanceId);

        _ = builder.Property(x => x.DossierId)
            .IsRequired();

        _ = builder.HasOne(x => x.Quittance)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.QuittanceId);

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}
