using Hkn.Domain.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Extensions;

public static class AuditableEntityExtensions
{
    public static EntityTypeBuilder<T> ConfigureAuditable<T>(
        this EntityTypeBuilder<T> entityTypeBuilder)
        where T : class, IAuditableEntity
    {
        _ = entityTypeBuilder.Property(x => x.CreationDate)
            .IsRequired();

        _ = entityTypeBuilder.Property(x => x.DerniereModificationDate);

        return entityTypeBuilder;
    }
}
