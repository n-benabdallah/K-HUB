using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Interfaces;

public interface ITachesService
{
    Task<IEnumerable<Tache>> GetTachesAsync(
        CancellationToken cancellationToken = default);

    Task<Tache> GetTacheAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Tache>> GetTachesByUtilisateurAffecteAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Tache>> GetTachesByDateAsync(
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Tache>> GetTachesByRelatedAsync(
        Guid relatedId,
        CancellationToken cancellationToken = default);

    Task<Tache> CreateTacheAsync(
        Tache tache,
        CancellationToken cancellationToken = default);

    Task<Tache> UpdateTacheAsync(
        Tache tache, 
        CancellationToken cancellationToken = default);

    Task<Tache> DeleteTacheAsync(
        Guid id, 
        CancellationToken cancellationToken = default);
}
