using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Interfaces;
public interface ITachesService
{
    Task<Tache> CreateTacheAsync(Tache tache, CancellationToken cancellationToken = default);
    Task<Tache> UpdateTacheAsync(Tache tache, CancellationToken cancellationToken = default);
}
