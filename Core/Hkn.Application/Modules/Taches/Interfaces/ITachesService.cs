using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Interfaces;
public interface ITachesService
{
    Task<Tache> CreateTacheAsync(Tache tache, CancellationToken cancellationToken = default);
    Task<Tache> UpdateTacheAsync(Tache tache, CancellationToken cancellationToken = default);
    Task<Tache> GetTacheByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Tache> GetTacheByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default);
    Task<Tache> DeleteTacheAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Tache> RestoreTacheAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Tache>> FilterTachesAsync(TacheFiltre tache, CancellationToken cancellationToken = default);
    Task<List<Tache>> ListTachesByApplicationIdsAsync(IEnumerable<Guid> applicationIds, CancellationToken cancellationToken = default);
}
