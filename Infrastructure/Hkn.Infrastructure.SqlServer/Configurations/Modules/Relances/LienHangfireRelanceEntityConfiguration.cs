using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Relances.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Relances;
public class LienHangfireRelanceEntityConfiguration : IEntityTypeConfiguration<LienHangfireRelanceEntity>
{
    public void Configure(EntityTypeBuilder<LienHangfireRelanceEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.LiensHangfireRelances), HokenDbContext._schemaModuleRelances);

        _ = builder.HasKey(x => new { x.ModuleId, x.HangfireId });

        _ = builder.Property(x => x.DateExecution)
            .IsRequired();
    }
}
