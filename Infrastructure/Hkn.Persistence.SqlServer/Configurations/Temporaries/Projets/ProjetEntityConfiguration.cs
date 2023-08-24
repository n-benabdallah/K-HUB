using Hkn.Application.Common;
using Hkn.Domain.Temporaries.Projets;
using Hkn.Persistence.SqlServer.Configurations.Extensions;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Temporaries.Projets;

public class ProjetEntityConfiguration : IEntityTypeConfiguration<ProjetEntity>
{
    public void Configure(EntityTypeBuilder<ProjetEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Projets), HokenDbContext._schemaApplication);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Nom)
            .IsRequired()
            // Définir un minimum aussi: 2
            .HasMaxLength(250);

        _ = builder.ConfigureAuditable();

        _ = builder.ConfigureSupprimable();
    }
}
