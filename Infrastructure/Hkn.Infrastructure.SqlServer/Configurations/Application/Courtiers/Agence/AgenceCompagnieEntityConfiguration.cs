using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Common;
using Hkn.Infrastructure.SqlServer.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers.Agence;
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

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();

        // new DateTimeOffset(new DateTime(2024, 6, 6, 11, 0, 33, 338, DateTimeKind.Unspecified)

        _ = builder.HasData(new AgenceCompagnieEntity() { Id = new Guid("7476a95a-c624-4f20-bbbc-81361310989e"), Libelle = "AXA", CreationDate = DateTimeOffset.MinValue, ModificationDate = DateTimeOffset.MinValue, EstSupprime = false, CreationUserId = DefaultUser.Id, ModificationUserId = DefaultUser.Id });
        _ = builder.HasData(new AgenceCompagnieEntity() { Id = new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"), Libelle = "ALLIANZ", CreationDate = DateTimeOffset.MinValue, ModificationDate = DateTimeOffset.MinValue, EstSupprime = false, CreationUserId = DefaultUser.Id, ModificationUserId = DefaultUser.Id });
        _ = builder.HasData(new AgenceCompagnieEntity() { Id = new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"), Libelle = "MATMUT", CreationDate = DateTimeOffset.MinValue, ModificationDate = DateTimeOffset.MinValue, EstSupprime = false, CreationUserId = DefaultUser.Id, ModificationUserId = DefaultUser.Id });
    }
}