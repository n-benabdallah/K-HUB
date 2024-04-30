using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers;
public class AgenceCompagnieEntityConfiguration : IEntityTypeConfiguration<AgenceCompagnieEntity>
{
    public void Configure(EntityTypeBuilder<AgenceCompagnieEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceCompagnies), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        _ = builder.Property(x => x.Libelle)
            .IsRequired()
            .HasMaxLength(Constantes.StringLong);
    }
}