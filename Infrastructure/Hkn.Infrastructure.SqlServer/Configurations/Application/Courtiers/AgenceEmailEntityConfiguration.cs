using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers;
public class AgenceEmailEntityConfiguration : IEntityTypeConfiguration<AgenceEmailEntity>
{
    public void Configure(EntityTypeBuilder<AgenceEmailEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceEmails), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        _ = builder.Property(x => x.Libelle)
            .HasMaxLength(Constantes.StringLong)
            .IsRequired();

        _ = builder.Property(x => x.AdresseMail)
            .HasMaxLength(Constantes.StringCourt)
            .IsRequired();

        _ = builder.Property(x => x.Fonction)
            .HasMaxLength(Constantes.Enum)
            .IsRequired();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.Emails)
            .HasForeignKey(x => x.AgenceId)
            .OnDelete(DeleteBehavior.ClientNoAction);
    }
}
