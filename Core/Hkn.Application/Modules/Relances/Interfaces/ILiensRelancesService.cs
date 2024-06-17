using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;

namespace Hkn.Application.Modules.Relances.Interfaces;
public interface ILiensRelancesService
{
    Task<LienRelance> CreateLienRelanceAsync(LienRelance lien, CancellationToken cancellationToken = default);
    Task<LienRelance> UpdateLienRelanceAsync(LienRelance lien, CancellationToken cancellationToken = default);
    Task<LienRelance> GetLienRelanceByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LienRelance> GetLienRelanceByExterneIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<LienRelance>> FilterLiensRelancesAsync(LienRelanceFiltre? filtre, CancellationToken cancellationToken = default);
    List<LienRelance> FiltrerLiensAvecRelances(List<LienRelance> liens, RelanceFiltre? filtre, CancellationToken cancellationToken = default);
    List<LienRelance> GetLiensRelancesByCoucheMetier(Guid idCoucheMetier, LienRelanceCoucheMetier coucheMetier, CancellationToken cancellationToken);
    Task<LienRelance> DeleteLienRelanceAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
}
