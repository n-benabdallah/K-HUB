using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Common;
public static class TelephoneEntityConfiguration
{
    public static EntityTypeBuilder<T> ConfigureTelephoneEntity<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, ITelephoneEntity
    {
        _ = entityTypeBuilder.Property(x => x.Libelle)
           .HasMaxLength(Constantes.StringLong);

        _ = entityTypeBuilder.Property(x => x.NumeroTelephone)
            .HasMaxLength(Constantes.NumeroTelephone)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.Fonction)
            .HasConversion<string>()
            .HasMaxLength(Constantes.Enum)
            .IsRequired();

        return entityTypeBuilder;
    }
}
