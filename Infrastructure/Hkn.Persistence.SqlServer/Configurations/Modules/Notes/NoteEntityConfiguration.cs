using Hkn.Application.Common;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Persistence.SqlServer.Configurations.Extensions;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Modules.Notes;

public class NoteEntityConfiguration : IEntityTypeConfiguration<NoteEntity>
{
    public void Configure(EntityTypeBuilder<NoteEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Notes), HokenDbContext._schemaModuleNotes);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Related)
            // Vérifier si il a pas la valeur par défault d'un GUID (empty)
            .IsRequired();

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

        _ = builder.Property(x => x.Commentaire)
            .IsRequired();
        // Définir le datatype à multiline aussi.

        _ = builder.ConfigureAuditable();

        _ = builder.ConfigureSupprimable();
    }
}
