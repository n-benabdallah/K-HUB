using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Infrastructure.SqlServer.Interceptors;
public class AuditableUserInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is null)
            return await base.SavingChangesAsync(eventData, result, cancellationToken);

        // TODO : à modifier quand on aura les user sessions
        Guid userId = new Guid();

        foreach (Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry in eventData.Context.ChangeTracker.Entries())
        {
            if (entry is { State: EntityState.Added, Entity: IAuditableUserEntity added })
            {
                
                added.CreationUserId = userId;
                added.ModificationUserId = userId;
            }
            else if (entry is { State: EntityState.Modified, Entity: IAuditableUserEntity modified })
            {
                modified.ModificationUserId = userId;
            }
            else if (entry is { State: EntityState.Deleted, Entity: IAuditableUserEntity deleted })
            {
                entry.State = EntityState.Modified;
                deleted.SuppressionUserId = userId;
                deleted.ModificationUserId = userId;
            }
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
