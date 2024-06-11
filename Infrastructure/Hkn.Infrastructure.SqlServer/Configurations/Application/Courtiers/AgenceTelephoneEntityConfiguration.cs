using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers;
public class AgenceTelephoneEntityConfiguration : IEntityTypeConfiguration<AgenceTelephoneEntity>
{
    public void Configure(EntityTypeBuilder<AgenceTelephoneEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceTelephones), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        // TODO : créer une configuration partagée
        _ = builder.Property(x => x.Libelle)
            .HasMaxLength(Constantes.StringLong);

        _ = builder.Property(x => x.NumeroTelephone)
            .HasMaxLength(Constantes.NumeroTelephone)
            .IsRequired();

        _ = builder.Property(x => x.Fonction)
            .HasConversion<string>()
            .HasMaxLength(Constantes.Enum)
            .IsRequired();

        //_ = builder.ConfigureTelephoneEntity();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.Telephones)
            .HasForeignKey(x => x.AgenceId);

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}
