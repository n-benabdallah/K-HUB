using Hkn.Application.Application.LiaisonsTaches.Models;

namespace Hkn.Application.Application.LiaisonsTaches.Interfaces;
public interface ILiaisonsTachesService
{
    Task<LiaisonTache> CreateLiaisonTacheAsync(LiaisonTache liaison, CancellationToken cancellationToken = default);
    Task<LiaisonTache> GetLiaisonTacheIdAsync(Guid id, CancellationToken cancellationToken);
    Task<LiaisonTache> UpdateLiaisonTacheAsync(LiaisonTache liaison, CancellationToken cancellationToken = default);
    Task<List<LiaisonTache>> FilterLiaisonsTachesAsync(LiaisonTacheFiltre filtre, CancellationToken cancellationToken = default);
}
