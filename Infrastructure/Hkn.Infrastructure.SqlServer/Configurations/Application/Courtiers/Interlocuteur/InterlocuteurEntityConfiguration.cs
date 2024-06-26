using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers.Interlocuteur;
public class InterlocuteurEntityConfiguration : IEntityTypeConfiguration<InterlocuteurEntity>
{
    public void Configure(EntityTypeBuilder<InterlocuteurEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Interlocuteurs), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        _ = builder.Property(x => x.Nom)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.Property(x => x.Prenom)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.Property(x => x.Civilite)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Role)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.Statut)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.Interlocuteurs)
            .HasForeignKey(x => x.AgenceId);

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}