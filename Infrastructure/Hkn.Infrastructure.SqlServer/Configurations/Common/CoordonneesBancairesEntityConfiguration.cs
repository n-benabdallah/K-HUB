using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Common;
public static class CoordonneesBancairesEntityConfiguration 
{
    public static EntityTypeBuilder<T> ConfigureCoordonneesBancairesEntity<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, ICoordonneesBancairesEntity
    {
        _ = entityTypeBuilder.Property(x => x.Type)
           .HasConversion<string>()
           .IsRequired()
           .HasMaxLength(Constantes.Enum);

        _ = entityTypeBuilder.Property(x => x.Titulaire)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.Domiciliation)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.Iban)
            .HasMaxLength(Constantes.Iban)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.Bic)
            .HasMaxLength(Constantes.Bic)
            .IsRequired();

        return entityTypeBuilder;
    }
}