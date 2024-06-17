using Hkn.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Courtiers.Interlocuteur;
public class InterlocuteurTelephoneEntityConfiguration : IEntityTypeConfiguration<InterlocuteurTelephoneEntity>
{
    public void Configure(EntityTypeBuilder<InterlocuteurTelephoneEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.InterlocuteurTelephones), HokenDbContext._schemaCoucheCourtiers);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.InterlocuteurId)
            .IsRequired();

        _ = builder.ConfigureTelephoneEntity();

        _ = builder.HasOne(x => x.Interlocuteur)
            .WithMany(x => x.Telephones)
            .HasForeignKey(x => x.InterlocuteurId);

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureAuditableUserEntity();
    }
}
