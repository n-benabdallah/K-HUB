using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Compta;

public class QuittanceEntityConfiguration : IEntityTypeConfiguration<QuittanceEntity>
{
    public void Configure(EntityTypeBuilder<QuittanceEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Quittances), HokenDbContext._schemaCoucheCompta);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ContratId)
            .IsRequired();

        _ = builder.Property(x => x.Statut)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.StatutDate)
            .IsRequired();

        _ = builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Nature)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.ClientSommeTTC)
            .IsRequired();

        _ = builder.HasOne(x => x.Echeance)
            .WithMany(x => x.Quittances)
            .HasForeignKey(x => x.EcheanceId);

        _ = builder.ConfigureAuditableEntity();
    }
}