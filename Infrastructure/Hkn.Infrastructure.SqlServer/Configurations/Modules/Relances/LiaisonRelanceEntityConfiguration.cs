using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Modules.Taches.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Relances;
public class LiaisonRelanceEntityConfiguration : IEntityTypeConfiguration<LiaisonRelanceEntity>
{
    public void Configure(EntityTypeBuilder<LiaisonRelanceEntity> builder)
    {
        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ExterneSystemeId)
            .IsRequired();

        _ = builder.Property(x => x.ExterneSysteme)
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
