using Hkn.Application.Common;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Persistence.SqlServer.Configurations.Extensions;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Modules.Taches;

public class TacheEntityConfiguration : IEntityTypeConfiguration<TacheEntity>
{
    public void Configure(EntityTypeBuilder<TacheEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Taches), HokenDbContext._schemaModuleTaches);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Related)
            .IsRequired();
        // Vérifier qu'il n'est pas sa valeur par défaut aussi (empty).

        _ = builder.Property(x => x.RelatedType)
            .HasMaxLength(64);

        _ = builder.Property(x => x.Statut)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.Criticite)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.Visibilite)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.Titre)
            .IsRequired()
            // Définir un minimum aussi: 2
            .HasMaxLength(20);

        _ = builder.Property(x => x.Description)
            .IsRequired();
        // Définir un minimum aussi: 2
        // Type a quelque chose de multiline

        _ = builder.ConfigureAuditable();

        _ = builder.ConfigureSupprimable();
    }
}
