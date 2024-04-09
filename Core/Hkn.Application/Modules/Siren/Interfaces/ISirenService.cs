using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;
using System.Linq.Expressions;

namespace Hkn.Application.Modules.Siren.Interfaces;
public interface ISirenService
{
    Task<Siege?> GetSiegeAsync(string siren, CancellationToken cancellationToken = default);
    Task<List<Dirigeant>?> GetDirigeantsAsync(string siren, CancellationToken cancellationToken = default);
    Task<bool?> GetFermeeAsync(string siren, CancellationToken cancellationToken = default);
    Task<CoordonneesPostales?> GetCoordonneesPostalesAsync(string siren, CancellationToken cancellationToken = default);
}
