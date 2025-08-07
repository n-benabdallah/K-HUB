using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Compta;

public class EcheanceEntityConfiguration : IEntityTypeConfiguration<EcheanceEntity>
{
    public void Configure(EntityTypeBuilder<EcheanceEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Echeances), HokenDbContext._schemaCoucheCompta);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.DossierId)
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

        _ = builder.Property(x => x.MontantTotal)
            .IsRequired();

        _ = builder.Property(x => x.RestantDu)
            .IsRequired();

        _ = builder.Property(x => x.DebutDate)
            .IsRequired();

        _ = builder.Property(x => x.FinDate)
            .IsRequired();

        _ = builder.Property(x => x.MEDDate);

        _ = builder.Property(x => x.SUSPDate);

        _ = builder.Property(x => x.RNPPDate);

        _ = builder.ConfigureAuditableEntity();
    }
}