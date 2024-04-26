using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Hkn.Infrastructure.SqlServer.Interceptors;
public class TrimInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is null)
            return base.SavingChanges(eventData, result);

        foreach (EntityEntry entry in eventData.Context.ChangeTracker.Entries())
        {
            foreach (PropertyEntry property in entry.Properties.ToList()
                .Where(o => !o.Metadata.IsKey()
                    && o.Metadata.PropertyInfo != null
                    && o.Metadata.PropertyInfo.PropertyType == typeof(string)))
            {
                string? currentValue = property.CurrentValue?.ToString();

                if (!string.IsNullOrWhiteSpace(currentValue))
                    property.CurrentValue = currentValue.Trim();
            }
        }

        foreach (EntityEntry entry in eventData.Context.ChangeTracker.Entries())
        {
            if (entry is { State: EntityState.Added, Entity: IAuditableEntity added })
            {
                added.CreationDate = DateTimeOffset.UtcNow;
                added.ModificationDate = DateTimeOffset.UtcNow;
            }
            else if (entry is { State: EntityState.Modified, Entity: IAuditableEntity modified })
            {
                modified.ModificationDate = DateTimeOffset.UtcNow;
            }
            else if (entry is { State: EntityState.Deleted, Entity: IAuditableEntity deleted })
            {
                entry.State = EntityState.Modified;
                deleted.EstSupprime = true;
                deleted.SuppressionDate = DateTimeOffset.UtcNow;
                deleted.ModificationDate = DateTimeOffset.UtcNow;
            }
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}