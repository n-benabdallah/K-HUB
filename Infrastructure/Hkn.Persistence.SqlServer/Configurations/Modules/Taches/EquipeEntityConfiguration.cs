using Hkn.Application.Common;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Persistence.SqlServer.Configurations.Extensions;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Modules.Taches;

public class EquipeEntityConfiguration : IEntityTypeConfiguration<EquipeEntity>
{
    public void Configure(EntityTypeBuilder<EquipeEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Equipes), HokenDbContext._schemaModuleTaches);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Nom)
            .IsRequired()
            .HasMaxLength(255);

        _ = builder.ConfigureAuditable();

        _ = builder.ConfigureSupprimable();
    }
}
