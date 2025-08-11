using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Compta;

public class LienQuittance_TransactionEntityConfiguration : IEntityTypeConfiguration<LienQuittance_TransactionEntity>
{
    public void Configure(EntityTypeBuilder<LienQuittance_TransactionEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.LiensQuittances_Transactions), HokenDbContext._schemaCoucheCompta);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.QuittanceId)
            .IsRequired();

        _ = builder.Property(x => x.TransactionId)
            .IsRequired();

        _ = builder.HasOne(x => x.Quittance)
            .WithMany(x => x.LiensTransactions)
            .HasForeignKey(x => x.QuittanceId);

        _ = builder.HasOne(x => x.Transaction)
            .WithMany(x => x.LiensQuittances)
            .HasForeignKey(x => x.TransactionId);
    }
}
