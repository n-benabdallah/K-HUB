using Hkn.Domain.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.SqlServer.Interceptors;
internal class AuditableInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is null)
            return await base.SavingChangesAsync(eventData, result, cancellationToken);

        foreach (Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry in eventData.Context.ChangeTracker.Entries())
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
