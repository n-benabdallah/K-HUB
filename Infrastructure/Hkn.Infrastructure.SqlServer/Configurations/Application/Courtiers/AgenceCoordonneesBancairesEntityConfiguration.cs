using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers;
public class AgenceCoordonneesBancairesEntityConfiguration : IEntityTypeConfiguration<AgenceCoordonneesBancairesEntity>
{
    public void Configure(EntityTypeBuilder<AgenceCoordonneesBancairesEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceCoordonneesBancaires), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        // TODO : créer une configuration partagée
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
            .HasMaxLength(Constantes.Iban)
            .IsRequired();

        _ = builder.Property(x => x.Bic)
            .HasMaxLength(Constantes.Bic)
            .IsRequired();

        //_ = builder.ConfigureCoordonneesBancairesEntity();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.CoordonneesBancaires)
            .HasForeignKey(x => x.AgenceId);

        _ = builder.ConfigureBornableEntity();

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}