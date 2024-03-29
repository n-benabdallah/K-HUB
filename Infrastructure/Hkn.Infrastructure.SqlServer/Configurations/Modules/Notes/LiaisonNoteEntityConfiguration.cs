using Hkn.Domain.Application.LienNotes.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Notes;
public class LiaisonNoteEntityConfiguration : IEntityTypeConfiguration<LiaisonNoteEntity>
{
    public void Configure(EntityTypeBuilder<LiaisonNoteEntity> builder)
    {
        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ExterneSystemeId)
            .IsRequired();

        _ = builder.Property(x => x.ExterneSysteme)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.CreateurId)
            .IsRequired();

        _ = builder.Property(x => x.CoucheMetier)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.CoucheMetierId)
            .IsRequired();
    }
}
