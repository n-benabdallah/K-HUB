using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Common;
public static class AuditableEntityConfiguration
{
    public static EntityTypeBuilder<T> ConfigureAuditable<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, IAuditableEntity
    {
        _ = entityTypeBuilder.Property(x => x.CreationDate)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.ModificationDate);
        _ = entityTypeBuilder.Property(x => x.SuppressionToken);

        return entityTypeBuilder;
    }
}
