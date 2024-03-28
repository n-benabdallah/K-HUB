using Hkn.Domain.Modules.Relances.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Relances;
public class LiaisonHangfireRelanceEntityConfiguration : IEntityTypeConfiguration<LiaisonHangfireRelanceEntity>
{
    public void Configure(EntityTypeBuilder<LiaisonHangfireRelanceEntity> builder)
    {
        _ = builder.HasKey(x => x.ApplicationId);

        _ = builder.HasKey(x => x.HangfireId);

        _ = builder.Property(x => x.Statut)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.DateExecution)
            .IsRequired();
    }
}
