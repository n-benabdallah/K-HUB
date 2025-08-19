using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Compta;

public class QuittanceEntity_TransactionEntityConfiguration : IEntityTypeConfiguration<QuittanceEntity_TransactionEntity>
{
    public void Configure(EntityTypeBuilder<QuittanceEntity_TransactionEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Quittances_Transactions), HokenDbContext._schemaCoucheCompta);

        _ = builder.HasKey(x => new { x.QuittanceId, x.TransactionId });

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
