using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers;
public class AgenceEmailEntityConfiguration : IEntityTypeConfiguration<AgenceEmailEntity>
{
    public void Configure(EntityTypeBuilder<AgenceEmailEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceEmails), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        // TODO : créer une configuration partagée
        _ = builder.Property(x => x.Libelle)
            .HasMaxLength(Constantes.StringLong);

        _ = builder.Property(x => x.AdresseMail)
            .HasMaxLength(Constantes.AdresseEmail)
            .IsRequired();

        _ = builder.Property(x => x.Fonction)
            .HasConversion<string>()
            .HasMaxLength(Constantes.Enum)
            .IsRequired();

        //_ = builder.ConfigureEmailEntity();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.Emails)
            .HasForeignKey(x => x.AgenceId);

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}
