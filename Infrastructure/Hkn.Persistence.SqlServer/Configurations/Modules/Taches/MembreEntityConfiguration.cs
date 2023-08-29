using Hkn.Application.Common;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Persistence.SqlServer.Configurations.Extensions;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Modules.Taches;

public class MembreEntityConfiguration : IEntityTypeConfiguration<MembreEntity>
{
    public void Configure(EntityTypeBuilder<MembreEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Membres), HokenDbContext._schemaModuleTaches);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Role);

        _ = builder.Property(x => x.UserId)
            .IsRequired();

        _ = builder.HasOne(x => x.Equipe)
            .WithMany(x => x.Membres)
            .HasForeignKey(x => x.EquipeId);

        _ = builder.ConfigureAuditable();

        _ = builder.ConfigureSupprimable();
    }
}
