using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Taches;
public class TacheEntityConfiguration : IEntityTypeConfiguration<TacheEntity>
{
    public void Configure(EntityTypeBuilder<TacheEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Taches), HokenDbContext._schemaModuleTaches);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ApplicationId)
            // Vérifier si il a pas la valeur par défault d'un GUID (empty)
            .IsRequired();

        _ = builder.Property(x => x.Titre)
            .IsRequired()
            .HasMaxLength(Constantes.StringLong);

        _ = builder.Property(x => x.Description)
            .IsRequired();

        _ = builder.Property(x => x.Statut)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Criticite)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Categorie)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.PersonneAffecteeId);
            // Vérifier si il a pas la valeur par défault d'un GUID (empty);

        _ = builder.Property(x => x.PublicationDate);

        _ = builder.Property(x => x.AffectationDate);

        _ = builder.Property(x => x.DebutTraitementDate);

        _ = builder.Property(x => x.FinTraitementDate);

        // Définir le datatype à multiline aussi.

        _ = builder.ConfigureAuditableEntity();
    }
}
