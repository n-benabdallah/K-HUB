using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;

namespace Hkn.Application.Modules.Siren.Interfaces;
public interface ISirenService
{
    Task<Siege?> GetSiegeAsync(string siren, CancellationToken cancellationToken = default);
    Task<List<Dirigeant>?> GetDirigeantsAsync(string siren, CancellationToken cancellationToken = default);
}
