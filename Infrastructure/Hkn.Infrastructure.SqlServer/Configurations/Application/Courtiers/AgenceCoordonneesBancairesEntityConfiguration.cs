using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers;
public class AgenceCoordonneesBancairesEntityConfiguration : IEntityTypeConfiguration<AgenceCoordonneesBancairesEntity>
{
    public void Configure(EntityTypeBuilder<AgenceCoordonneesBancairesEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceCoordonneesBancaires), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        _ = builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Titulaire)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = builder.Property(x => x.Domiciliation)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = builder.Property(x => x.Iban)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.Property(x => x.Bic)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.CoordonneesBancaires)
            .HasForeignKey(x => x.AgenceId)
            .OnDelete(DeleteBehavior.ClientNoAction);
    }
}