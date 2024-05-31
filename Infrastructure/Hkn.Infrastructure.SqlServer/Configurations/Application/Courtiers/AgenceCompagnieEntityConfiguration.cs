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

        //_ = builder.Navigation(a => a.Agences).AutoInclude();

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Libelle)
            .IsRequired()
            .HasMaxLength(Constantes.StringLong);

        _ = builder.HasData(new AgenceCompagnieEntity() { Id = new Guid("7476a95a-c624-4f20-bbbc-81361310989e"), Libelle = "AXA" });
        _ = builder.HasData(new AgenceCompagnieEntity() { Id = new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"), Libelle = "ALLIANZ" });
        _ = builder.HasData(new AgenceCompagnieEntity() { Id = new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"), Libelle = "MATMUT" });
    }
}