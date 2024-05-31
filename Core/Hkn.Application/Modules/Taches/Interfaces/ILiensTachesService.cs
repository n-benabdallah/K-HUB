using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Interfaces;
public interface ILiensTachesService
{
    Task<LienTache> CreateLienTacheAsync(LienTache lien, CancellationToken cancellationToken = default);
    Task<LienTache> GetLienTacheIdAsync(Guid id, CancellationToken cancellationToken);
    Task<LienTache> DeleteLienTacheAsync(LienTache tache, Guid suppressionToken, CancellationToken cancellationToken = default); // TODO via id
    Task<LienTache> RestoreLienTacheAsync(LienTache tache, CancellationToken cancellationToken = default); // TODO via id
    Task<LienTache> UpdateLienTacheAsync(LienTache lien, CancellationToken cancellationToken = default);
    Task<List<LienTache>> FilterLiensTachesAsync(LienTacheFiltre filtre, CancellationToken cancellationToken = default);
    List<LienTache> FiltrerLiensAvecTaches(List<LienTache> liens, TacheFiltre? filtre, CancellationToken cancellationToken = default);
    Task<Guid?> GetLienTacheSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default);
}
