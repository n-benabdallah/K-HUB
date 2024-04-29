using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Common;
public static class BornableEntityConfiguration
{
    public static EntityTypeBuilder<T> ConfigureBornableEntity<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, IBornableEntity
    {
        _ = entityTypeBuilder.Property(x => x.EstActif)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.DebutDate)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.FinDate);

        return entityTypeBuilder;
    }
}