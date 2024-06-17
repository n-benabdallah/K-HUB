using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Common;
public static class CoordonneesPostalesEntityConfiguration
{
    public static EntityTypeBuilder<T> ConfigureCoordonneesPostalesEntity<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, ICoordonneesPostalesEntity
    {
        _ = entityTypeBuilder.Property(x => x.NumeroVoie)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.Bis)
            .HasMaxLength(Constantes.StringCourt);

        _ = entityTypeBuilder.Property(x => x.TypeVoie)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.LibelleVoie)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.ComplementAdresse)
            .HasMaxLength(Constantes.StringLong);

        _ = entityTypeBuilder.Property(x => x.CodeCommune)
            .HasMaxLength(Constantes.StringCourt);

        _ = entityTypeBuilder.Property(x => x.CodePostal)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.LibelleCommune)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.Cedex)
            .HasMaxLength(Constantes.StringCourt);

        _ = entityTypeBuilder.Property(x => x.CodePaysEtranger)
            .HasMaxLength(Constantes.StringCourt);

        _ = entityTypeBuilder.Property(x => x.Adresse)
            .HasMaxLength(Constantes.StringLong);

        _ = entityTypeBuilder.Property(x => x.Latitude)
            .HasMaxLength(Constantes.StringLong);

        _ = entityTypeBuilder.Property(x => x.Longitude)
            .HasMaxLength(Constantes.StringLong);

        return entityTypeBuilder;
    }
}
