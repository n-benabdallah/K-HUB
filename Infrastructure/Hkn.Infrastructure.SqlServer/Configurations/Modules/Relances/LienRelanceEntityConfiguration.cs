using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Modules.Taches.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Relances;
public class LienRelanceEntityConfiguration : IEntityTypeConfiguration<LienRelanceEntity>
{
    public void Configure(EntityTypeBuilder<LienRelanceEntity> builder)
    {
        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ModuleId)
            .IsRequired();

        _ = builder.Property(x => x.Module)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.CoucheMetier)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.CoucheMetierId)
            .IsRequired();
    }
}
