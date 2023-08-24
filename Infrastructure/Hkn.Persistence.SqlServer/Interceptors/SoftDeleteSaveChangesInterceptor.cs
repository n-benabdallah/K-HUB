using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Hkn.Domain.Common;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Hkn.Persistence.SqlServer.Context;
using Hkn.Application.Common;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Interfaces;

// Inspired from :
// https://blog.jetbrains.com/dotnet/2023/06/14/how-to-implement-a-soft-delete-strategy-with-entity-framework-core/

namespace Hkn.Persistence.SqlServer.Interceptors
{
    public class SoftDeleteSaveChangesInterceptor : SaveChangesInterceptor
    {
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, 
            InterceptionResult<int> result, 
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null) return base.SavingChanges(eventData, result);

            foreach (var entry in eventData.Context.ChangeTracker.Entries())
            {
                if (entry is not { State: EntityState.Deleted, Entity: ISupprimableEntity delete }) continue;
                entry.State = EntityState.Modified;
                delete.EstSupprime = true;
                delete.SuppressionDate = DateTimeOffset.UtcNow;
            }

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
