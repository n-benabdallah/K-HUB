using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Relances.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Relances;
public class RelanceEntityConfiguration : IEntityTypeConfiguration<RelanceEntity>
{
    public void Configure(EntityTypeBuilder<RelanceEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Relances), HokenDbContext._schemaModuleRelances);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ApplicationId)
            .IsRequired();

        _ = builder.Property(x => x.Statut)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.Frequence)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.Methode)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.Message)
            .IsRequired();

        _ = builder.Property(x => x.EmetteurId)
            .IsRequired();

        _ = builder.Property(x => x.DestinataireId)
            .IsRequired();

        _ = builder.Property(x => x.EstAutomatique)
           .IsRequired();

        _ = builder.Property(x => x.DebutDate);

        _ = builder.Property(x => x.FinDate)
           .IsRequired();
    }
}
