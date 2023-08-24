using Hkn.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

// Inspired from :
// https://blog.jetbrains.com/dotnet/2023/06/14/how-to-implement-a-soft-delete-strategy-with-entity-framework-core/

namespace Hkn.Persistence.SqlServer.Interceptors;

public class SoftDeleteSaveChangesInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is null)
            return base.SavingChanges(eventData, result);

        foreach (Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry in eventData.Context.ChangeTracker.Entries())
        {
            if (entry is not { State: EntityState.Deleted, Entity: ISupprimableEntity delete })
                continue;
            entry.State = EntityState.Modified;
            delete.EstSupprime = true;
            delete.SuppressionDate = DateTimeOffset.UtcNow;
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
