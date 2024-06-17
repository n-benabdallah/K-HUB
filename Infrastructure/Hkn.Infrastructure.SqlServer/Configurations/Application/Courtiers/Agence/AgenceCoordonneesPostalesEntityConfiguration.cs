using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers.Agence;
public class AgenceCoordonneesPostalesEntityConfiguration : IEntityTypeConfiguration<AgenceCoordonneesPostalesEntity>
{
    public void Configure(EntityTypeBuilder<AgenceCoordonneesPostalesEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceCoordonneesPostales), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        _ = builder.Property(x => x.Type)
           .HasConversion<string>()
           .IsRequired()
           .HasMaxLength(Constantes.Enum);

        _ = builder.ConfigureCoordonneesPostalesEntity();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.CoordonneesPostales)
            .HasForeignKey(x => x.AgenceId);

        _ = builder.ConfigureBornableEntity();

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}