using Hkn.Application.Modules.LiaisonsTaches.Models;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Models;

namespace Hkn.Application.Modules.LiaisonsTaches.Interfaces;
public interface ILiaisonsTachesService
{
    Task<LiaisonTache> CreateLiaisonTacheAsync(LiaisonTache liaison, CancellationToken cancellationToken = default);
    Task<LiaisonTache> GetLiaisonTacheIdAsync(Guid id, CancellationToken cancellationToken);
    Task<LiaisonTache> UpdateLiaisonTacheAsync(LiaisonTache liaison, CancellationToken cancellationToken = default);
    Task<List<LiaisonTache>> FilterLiaisonsTachesAsync(LiaisonTacheFiltre filtre, CancellationToken cancellationToken = default);
    List<LiaisonTache> FiltrerLiaisonsAvecTaches(List<LiaisonTache> liaisons, TacheFiltre? filtre, CancellationToken cancellationToken = default);
}
