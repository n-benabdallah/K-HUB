using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;

namespace Hkn.Application.Modules.Relances.Interfaces;
public interface ILiensRelancesService
{
    Task<LienRelance> CreateLienRelanceAsync(LienRelance lien, CancellationToken cancellationToken = default);
    Task<LienRelance> UpdateLienRelanceAsync(LienRelance lien, CancellationToken cancellationToken = default);
    Task<LienRelance> GetLienRelanceIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LienRelance> GetLienRelanceExterneIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<LienRelance>> FilterLiensRelancesAsync(LienRelanceFiltre? filtre, CancellationToken cancellationToken = default);
    List<LienRelance> FiltrerLiensAvecRelances(List<LienRelance> liens, RelanceFiltre? filtre, CancellationToken cancellationToken = default);
    List<LienRelance> GetLiensRelancesCoucheMetier(Guid idCoucheMetier, LienRelanceCoucheMetier coucheMetier, CancellationToken cancellationToken);
    Task<LienRelance> DeleteLienRelanceAsync(LienRelance LienRelance, Guid suppressionToken, CancellationToken cancellationToken = default); // TODO via id
}
