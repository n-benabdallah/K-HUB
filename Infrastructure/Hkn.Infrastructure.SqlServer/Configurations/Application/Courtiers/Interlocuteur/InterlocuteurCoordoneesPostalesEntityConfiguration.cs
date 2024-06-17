using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers.Interlocuteur;
public class InterlocuteurCoordonneesPostalesEntityConfiguration : IEntityTypeConfiguration<InterlocuteurCoordonneesPostalesEntity>
{
    public void Configure(EntityTypeBuilder<InterlocuteurCoordonneesPostalesEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.InterlocuteurCoordonneesPostales), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.InterlocuteurId)
            .IsRequired();

        _ = builder.Property(x => x.Type)
           .HasConversion<string>()
           .IsRequired()
           .HasMaxLength(Constantes.Enum);

        _ = builder.ConfigureCoordonneesPostalesEntity();

        _ = builder.HasOne(x => x.Interlocuteur)
            .WithMany(x => x.CoordonneesPostales)
            .HasForeignKey(x => x.InterlocuteurId);

        _ = builder.ConfigureBornableEntity();

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}