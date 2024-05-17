using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers;
public class AgenceEntityConfiguration : IEntityTypeConfiguration<AgenceEntity>
{
    public void Configure(EntityTypeBuilder<AgenceEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Agences), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.Navigation(a => a.Emails).AutoInclude();

        _ = builder.Navigation(a => a.Telephones).AutoInclude();

        _ = builder.Navigation(a => a.CoordonneesBancaires).AutoInclude();

        _ = builder.Navigation(a => a.CoordonneesPostales).AutoInclude();

        _ = builder.Navigation(a => a.MomentsCles).AutoInclude();

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.RaisonSociale)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = builder.Property(x => x.NomCommercial)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = builder.Property(x => x.Orias)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.Property(x => x.Siren)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.Property(x => x.CompagnieId);

        _ = builder.Property(x => x.Statut)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(Constantes.Enum);

        _ = builder.Property(x => x.CapitalSocial)
            .HasMaxLength(Constantes.StringCourt);

        _ = builder.Property(x => x.RCS)
            .HasMaxLength(Constantes.StringLong);

        // TODO : supprimer les listes et déclarer clé étrangère dans chaque autre entity + migration

        //_ = builder.Property(x => x.CoordonneesPostalesIds)
        //    .IsRequired();

        //_ = builder.Property(x => x.CoordonneesBancairesIds)
        //    .IsRequired();

        //_ = builder.Property(x => x.EmailsIds)
        //    .IsRequired();

        //_ = builder.Property(x => x.TelephonesIds)
        //    .IsRequired();

        //_ = builder.Property(x => x.MomentsClesIds)
        //    .IsRequired();

        _ = builder.Property(x => x.Groupements_AgencesIds)
            .IsRequired();
    }
}