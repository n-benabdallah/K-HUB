using Hkn.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Common;
public interface IHokenDbContext
{
    DbSet<T> Set<T>() where T : class;

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
