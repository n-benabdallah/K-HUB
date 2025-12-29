using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Hkn.Module.Transactions.IntegrationTests.Common;

internal abstract class SqliteTestDbContextBase : DbContext
{
    protected SqliteTestDbContextBase(DbContextOptions options) : base(options)
    {
    }

    // Les DbContext de test peuvent surcharger ça au lieu de OnModelCreating
    protected virtual void OnModelCreatingCore(ModelBuilder modelBuilder)
    {
    }

    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        OnModelCreatingCore(modelBuilder);

        ApplySqliteDateTimeOffsetConverters(modelBuilder);
    }

    private static void ApplySqliteDateTimeOffsetConverters(ModelBuilder modelBuilder)
    {
        var dtoConverter = new ValueConverter<DateTimeOffset, long>(
            v => v.ToUnixTimeMilliseconds(),
            v => DateTimeOffset.FromUnixTimeMilliseconds(v));

        var dtoNullableConverter = new ValueConverter<DateTimeOffset?, long?>(
            v => v.HasValue ? v.Value.ToUnixTimeMilliseconds() : null,
            v => v.HasValue ? DateTimeOffset.FromUnixTimeMilliseconds(v.Value) : null);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTimeOffset))
                {
                    property.SetValueConverter(dtoConverter);
                    property.SetColumnType("INTEGER");
                }
                else if (property.ClrType == typeof(DateTimeOffset?))
                {
                    property.SetValueConverter(dtoNullableConverter);
                    property.SetColumnType("INTEGER");
                }
            }
        }
    }
}
