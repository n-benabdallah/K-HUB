using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Infrastructure.SqlServer.Interceptors;
public class AuditableInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is null)
            return await base.SavingChangesAsync(eventData, result, cancellationToken);

        DateTimeOffset date = DateTimeOffset.UtcNow;

        foreach (Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry in eventData.Context.ChangeTracker.Entries())
        {
            if (entry is { State: EntityState.Added, Entity: IAuditableEntity added })
            {
                added.CreationDate = date;
                added.ModificationDate = date;
            }
            else if (entry is { State: EntityState.Modified, Entity: IAuditableEntity modified })
            {
                modified.ModificationDate = date;
            }
            else if (entry is { State: EntityState.Deleted, Entity: IAuditableEntity deleted })
            {
                entry.State = EntityState.Modified;
                deleted.EstSupprime = true;
                deleted.SuppressionDate = date;
                deleted.ModificationDate = date;
            }
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
