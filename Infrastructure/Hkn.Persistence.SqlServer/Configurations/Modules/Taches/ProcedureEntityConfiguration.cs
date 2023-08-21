using Hkn.Application.Common;
using Hkn.Domain.Taches;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Persistence.SqlServer.Configurations.Modules.Taches
{
    public class ProcedureEntityConfiguration : IEntityTypeConfiguration<ProcedureEntity>
    {
        public void Configure(EntityTypeBuilder<ProcedureEntity> builder)
        {
            _ = builder.ToTable(nameof(IHokenDbContext.Procedures), HokenDbContext._schemaModuleTaches);

            _ = builder.HasKey(x => x.Id);

            _ = builder.Property(x => x.Statut).HasConversion<string>()
                .HasMaxLength(50);
            _ = builder.Property(x => x.Severity).HasConversion<string>()
                .HasMaxLength(50);
            _ = builder.Property(x => x.AccessLevel).HasConversion<string>()
                .IsRequired()
                .HasMaxLength(50);

            _ = builder.Property(x => x.PointClefs);
            // Type a quelque chose de multiline

            _ = builder.Property(x => x.Titre)
                .IsRequired()
                // Définir un minimum aussi: 2
                .HasMaxLength(512);

            _ = builder.Property(x => x.Synopsis)
                .IsRequired()
                .HasMaxLength(4096);
            // Définir un minimum aussi: 2

            _ = builder.Property(x => x.Corpus)
                .IsRequired();
            // Définir un minimum aussi: 2
            // Type a quelque chose de multiline

            _ = builder.Property(x => x.RelatedTacheType)
                .IsRequired();
            // Vérifier qu'il n'est pas sa valeur par défaut aussi (empty).

            _ = builder.HasOne(x => x.CreatedBy)
                .WithMany()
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
