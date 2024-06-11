using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Common;
public static class AuditableEntityConfiguration
{
    public static EntityTypeBuilder<T> ConfigureAuditableEntity<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, IAuditableEntity
    {
        _ = entityTypeBuilder.Property(x => x.CreationDate)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.ModificationDate)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.EstSupprime)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.SuppressionDate);

        _ = entityTypeBuilder.Property(x => x.SuppressionToken);

        return entityTypeBuilder;
    }
}
