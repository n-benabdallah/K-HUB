using Hkn.Application.Common;
using Hkn.Domain.Notes;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Persistence.SqlServer.Configurations.Modules.Notes
{
    public class NoteEntityConfiguration : IEntityTypeConfiguration<NoteEntity>
    {
        public void Configure(EntityTypeBuilder<NoteEntity> builder)
        {
            _ = builder.ToTable(nameof(IHokenDbContext.Notes), HokenDbContext._schemaModuleNotes);

            _ = builder.HasKey(x => x.Id);

            _ = builder.Property(x => x.Statut).HasConversion<string>()
                .HasMaxLength(50);
            _ = builder.Property(x => x.Severity).HasConversion<string>()
                .HasMaxLength(50);
            _ = builder.Property(x => x.AccessLevel).HasConversion<string>()
                .IsRequired()
                .HasMaxLength(50);

            _ = builder.Property(x => x.Related)
                // Vérifier si il a pas la valeur par défault d'un GUID (empty)
                .IsRequired();

            _ = builder.Property(x => x.Category)
                .IsRequired()
                // Définir un minimum aussi: 2
                .HasMaxLength(20);

            _ = builder.Property(x => x.Text)
                .IsRequired();
            // Définir le datatype à multiline aussi.

            _ = builder.HasOne(x => x.CreatedBy)
                .WithMany(x => x.Notes)
                .HasForeignKey(x => x.CreatedById)
                .IsRequired(); // Pas sûr que je rend seulement CreatedById required et pas CreatedBy aussi

            _ = builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasDefaultValue(DateTimeOffset.UtcNow);

            _ = builder.Property(x => x.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            _ = builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
