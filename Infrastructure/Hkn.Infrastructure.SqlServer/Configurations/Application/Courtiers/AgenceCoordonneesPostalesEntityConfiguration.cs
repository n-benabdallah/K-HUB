using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers;
public class AgenceCoordonneesPostalesEntityConfiguration : IEntityTypeConfiguration<AgenceCoordonneesPostalesEntity>
{
    public void Configure(EntityTypeBuilder<AgenceCoordonneesPostalesEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceCoordonneesPostales), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        // TODO : créer une configuration partagée
        _ = builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.NumeroVoie)
            .IsRequired();

        _ = builder.Property(x => x.Bis)
            .HasMaxLength(Constantes.StringCourt);

        _ = builder.Property(x => x.TypeVoie)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.Property(x => x.LibelleVoie)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = builder.Property(x => x.ComplementAdresse)
            .HasMaxLength(Constantes.StringLong);

        _ = builder.Property(x => x.CodeCommune)
            .HasMaxLength(Constantes.StringCourt);

        _ = builder.Property(x => x.CodePostal)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.Property(x => x.LibelleCommune)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.Property(x => x.Cedex)
            .HasMaxLength(Constantes.StringCourt);

        _ = builder.Property(x => x.CodePaysEtranger)
            .HasMaxLength(Constantes.StringCourt);

        _ = builder.Property(x => x.Adresse)
            .HasMaxLength(Constantes.StringLong);

        _ = builder.Property(x => x.Latitude)
            .HasMaxLength(Constantes.StringLong);

        _ = builder.Property(x => x.Longitude)
            .HasMaxLength(Constantes.StringLong);

        //_ = builder.ConfigureCoordonneesPostalesEntity();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.CoordonneesPostales)
            .HasForeignKey(x => x.AgenceId);

        _ = builder.ConfigureBornableEntity();

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}