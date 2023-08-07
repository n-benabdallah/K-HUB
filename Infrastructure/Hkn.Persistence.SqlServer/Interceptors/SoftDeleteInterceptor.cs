using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Hkn.Domain.Common;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Hkn.Persistence.SqlServer.Context;
using Hkn.Application.Common;
using Hkn.Application.Temporaries.Projets.Models;

// Inspired from :
// https://blog.jetbrains.com/dotnet/2023/06/14/how-to-implement-a-soft-delete-strategy-with-entity-framework-core/

namespace Hkn.Persistence.SqlServer.Interceptors
{
    public class SoftDeleteInterceptor : SaveChangesInterceptor
    {
        private readonly IHokenDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SoftDeleteInterceptor(
            IHokenDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData, 
            InterceptionResult<int> result)
        {
            throw new NotImplementedException();
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, 
            InterceptionResult<int> result, 
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null) return base.SavingChanges(eventData, result);

            if (_httpContextAccessor.HttpContext.User?.Identity?.IsAuthenticated == true)
            {
                var userEmail = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;
                var user = await _context.Users.Where(x => x.Email == userEmail).SingleAsync(cancellationToken);

                foreach (var entry in eventData.Context.ChangeTracker.Entries())
                {
                    if (entry is not { State: EntityState.Deleted, Entity: ISoftDeletableEntity delete }) continue;
                    entry.State = EntityState.Modified;
                    delete.IsDeleted = true;
                    delete.DeletedAt = DateTimeOffset.UtcNow;
                    delete.DeletedBy = user.Id;
                }
            }

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
