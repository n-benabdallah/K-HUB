using Hkn.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Extensions;

public static class SupprimableEntityExtensions
{
    public static EntityTypeBuilder<T> ConfigureSupprimable<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, ISupprimableEntity
    {
        _ = entityTypeBuilder.Property(x => x.EstSupprime)
            .IsRequired()
            .HasDefaultValue(false);

        _ = entityTypeBuilder.HasQueryFilter(x => !x.EstSupprime);

        _ = entityTypeBuilder.Property(x => x.SuppressionDate);

        return entityTypeBuilder;
    }
}
