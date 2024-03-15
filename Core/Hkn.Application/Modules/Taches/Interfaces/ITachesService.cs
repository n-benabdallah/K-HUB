using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Interfaces;
public interface ITachesService
{
    Task<Tache> CreateTacheAsync(Tache tache, CancellationToken cancellationToken = default);
    Task<Tache> UpdateTacheAsync(Tache tache, CancellationToken cancellationToken = default);
    Task<Tache> GetTacheIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Tache> GetTacheExterneIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Tache> DeleteTacheAsync(Tache tache, CancellationToken cancellationToken = default);
    Task<Tache> RestoreTacheAsync(Tache tache, CancellationToken cancellationToken = default);
    Task<List<Tache>> FilterTachesAsync(TacheFiltre tache, CancellationToken cancellationToken = default);
    Task<List<Tache>> ListTachesIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
}
