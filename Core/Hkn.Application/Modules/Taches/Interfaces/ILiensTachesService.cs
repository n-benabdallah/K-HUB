using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Interfaces;
public interface ILiensTachesService
{
    Task<LienTache> CreateLienTacheAsync(LienTache lien, CancellationToken cancellationToken = default);
    Task<LienTache> GetLienTacheByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<LienTache> DeleteLienTacheAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<LienTache> RestoreLienTacheAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LienTache> UpdateLienTacheAsync(LienTache lien, CancellationToken cancellationToken = default);
    Task<List<LienTache>> FilterLiensTachesAsync(LienTacheFiltre filtre, CancellationToken cancellationToken = default);
    List<LienTache> FiltrerLiensAvecTaches(List<LienTache> liens, TacheFiltre? filtre, CancellationToken cancellationToken = default);
    Task<Guid?> GetLienTacheSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default);
}
