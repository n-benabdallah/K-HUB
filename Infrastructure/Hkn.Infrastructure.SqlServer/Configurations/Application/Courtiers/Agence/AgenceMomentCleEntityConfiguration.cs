using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers.Agence;
public class AgenceMomentCleEntityConfiguration : IEntityTypeConfiguration<AgenceMomentCleEntity>
{
    public void Configure(EntityTypeBuilder<AgenceMomentCleEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceMomentsCles), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        _ = builder.Property(x => x.Evenement)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.MomentDate)
            .IsRequired();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.MomentsCles)
            .HasForeignKey(x => x.AgenceId);
    }
}
