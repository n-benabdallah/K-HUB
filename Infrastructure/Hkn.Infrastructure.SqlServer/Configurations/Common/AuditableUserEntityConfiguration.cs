using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Common;
public static class AuditableUserEntityConfiguration
{
    public static EntityTypeBuilder<T> ConfigureAuditableUserEntity<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, IAuditableUserEntity
    {
        _ = entityTypeBuilder.Property(x => x.CreationUserId)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.ModificationUserId)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.SuppressionUserId);

        return entityTypeBuilder;
    }
}
