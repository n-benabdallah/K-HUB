using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers.Groupement;
public class GroupementEntity_AgenceEntityConfiguration : IEntityTypeConfiguration<GroupementEntity_AgenceEntity>
{
    public void Configure(EntityTypeBuilder<GroupementEntity_AgenceEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Groupements_Agences), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => new { x.GroupementId, x.AgenceId });

        _ = builder.Property(x => x.GroupementId)
            .IsRequired();
        
        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.Groupements)
            .HasForeignKey(x => x.AgenceId);

        _ = builder.HasOne(x => x.Groupement)
            .WithMany(x => x.Agences)
            .HasForeignKey(x => x.GroupementId);
    }
}