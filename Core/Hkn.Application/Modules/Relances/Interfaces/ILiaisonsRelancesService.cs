using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;

namespace Hkn.Application.Modules.Relances.Interfaces;
public interface ILiaisonsRelancesService
{
    Task<LiaisonRelance> CreateLiaisonRelanceAsync(LiaisonRelance liaison, CancellationToken cancellationToken = default);
    Task<LiaisonRelance> UpdateLiaisonRelanceAsync(LiaisonRelance liaison, CancellationToken cancellationToken = default);
    Task<LiaisonRelance> GetLiaisonRelanceIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LiaisonRelance> GetLiaisonRelanceExterneIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<LiaisonRelance>> FilterLiaisonsRelancesAsync(LiaisonRelanceFiltre? filtre, CancellationToken cancellationToken = default);
    List<LiaisonRelance> FiltrerLiaisonsAvecRelances(List<LiaisonRelance> liaisons, RelanceFiltre? filtre, CancellationToken cancellationToken = default);
    List<LiaisonRelance> GetLiaisonsRelancesCoucheMetier(Guid idCoucheMetier, LiaisonRelanceCoucheMetier coucheMetier, CancellationToken cancellationToken);
}
