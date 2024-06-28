using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers.Groupement;
public class GroupementEntityConfiguration : IEntityTypeConfiguration<GroupementEntity>
{
    public void Configure(EntityTypeBuilder<GroupementEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Groupements), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Libelle)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}