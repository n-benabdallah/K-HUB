using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Interfaces;
public interface ITachesService
{
    Task<Tache> CreateTacheAsync(Tache tache, CancellationToken cancellationToken = default);
    Task<Tache> UpdateTacheAsync(Tache tache, CancellationToken cancellationToken = default);
    Task<Tache> GetTacheIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Tache> GetTacheApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default);
    Task<Tache> DeleteTacheAsync(Tache tache, CancellationToken cancellationToken = default); // TODO via id
    Task<Tache> RestoreTacheAsync(Tache tache, CancellationToken cancellationToken = default); // TODO via id
    Task<List<Tache>> FilterTachesAsync(TacheFiltre tache, CancellationToken cancellationToken = default);
    Task<List<Tache>> ListTachesApplicationIdAsync(IEnumerable<Guid> applicationIds, CancellationToken cancellationToken = default);
}
