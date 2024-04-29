using Hkn.Application.Common.Interfaces;
using Hkn.Domain.CoucheCourtiers.Agence.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers;
public class AgenceMomentCleEntityConfiguration : IEntityTypeConfiguration<AgenceMomentCleEntity>
{
    public void Configure(EntityTypeBuilder<AgenceMomentCleEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceMomentCle), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        _ = builder.Property(x => x.Moment)
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Date)
            .IsRequired();
    }
}
{
}
