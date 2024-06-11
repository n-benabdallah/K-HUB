using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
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
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Frequence)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Methode)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        //_ = builder.Property(x => x.Data)
        //    .IsRequired();

        //_ = builder.OwnsOne(x => x.Data, o => 
        //    {
        //        o.ToJson();
        //    });

        _ = builder.Property(x => x.DebutDate)
            .IsRequired();

        _ = builder.Property(x => x.FinDate)
           .IsRequired();

        _ = builder.ConfigureAuditableEntity();
    }
}
