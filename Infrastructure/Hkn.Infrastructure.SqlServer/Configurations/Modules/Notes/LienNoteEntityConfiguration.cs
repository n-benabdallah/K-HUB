using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Notes;
public class LienNoteEntityConfiguration : IEntityTypeConfiguration<LienNoteEntity>
{
    public void Configure(EntityTypeBuilder<LienNoteEntity> builder)
    {
        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ModuleId)
            .IsRequired();

        _ = builder.Property(x => x.Module)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.CoucheMetier)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.CoucheMetierId)
            .IsRequired();

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}
