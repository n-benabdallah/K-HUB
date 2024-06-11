using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Notes;
public class NoteEntityConfiguration : IEntityTypeConfiguration<NoteEntity>
{
    public void Configure(EntityTypeBuilder<NoteEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Notes), HokenDbContext._schemaModuleNotes);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ApplicationId)
            // Vérifier si il a pas la valeur par défault d'un GUID (empty)
            .IsRequired();

        _ = builder.Property(x => x.Statut)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Criticite)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Visibilite)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Commentaire)
            .IsRequired();

        _ = builder.Property(x => x.PublicationDate);
        // Définir le datatype à multiline aussi.

        _ = builder.ConfigureAuditableEntity();
    }
}
