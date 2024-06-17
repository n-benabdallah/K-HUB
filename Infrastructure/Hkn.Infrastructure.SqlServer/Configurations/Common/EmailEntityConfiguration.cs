using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Common;
public static class EmailEntityConfiguration
{
    public static EntityTypeBuilder<T> ConfigureEmailEntity<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, IEmailEntity
    {
        _ = entityTypeBuilder.Property(x => x.Libelle)
            .HasMaxLength(Constantes.StringLong);

        _ = entityTypeBuilder.Property(x => x.AdresseMail)
            .HasMaxLength(Constantes.AdresseEmail)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.Fonction)
            .HasConversion<string>()
            .HasMaxLength(Constantes.Enum)
            .IsRequired();

        return entityTypeBuilder;
    }
}
