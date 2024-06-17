using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers.Agence;
public class AgenceCoordonneesBancairesEntityConfiguration : IEntityTypeConfiguration<AgenceCoordonneesBancairesEntity>
{
    public void Configure(EntityTypeBuilder<AgenceCoordonneesBancairesEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.AgenceCoordonneesBancaires), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.AgenceId)
            .IsRequired();

        _ = builder.ConfigureCoordonneesBancairesEntity();

        _ = builder.HasOne(x => x.Agence)
            .WithMany(x => x.CoordonneesBancaires)
            .HasForeignKey(x => x.AgenceId);

        _ = builder.ConfigureBornableEntity();

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}