using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.LiaisonsNotes.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application;
public class LiaisonNoteEntityConfiguration : IEntityTypeConfiguration<LiaisonNoteEntity>
{
    public void Configure(EntityTypeBuilder<LiaisonNoteEntity> builder)
    {
        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ExterneSystemeId)
            // Vérifier si il a pas la valeur par défault d'un GUID (empty)
            .IsRequired();

        _ = builder.Property(x => x.ExterneSysteme)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.UtilisateurId)
            .IsRequired();

        _ = builder.Property(x => x.CoucheMetier)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.CoucheMetierId)
            .IsRequired();
    }
}
