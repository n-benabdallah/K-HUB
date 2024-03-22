using Hkn.Application.Modules.Relances.Models;

namespace Hkn.Application.Modules.Relances.Interfaces;
public interface ILiaisonsRelancesService
{
    Task<LiaisonRelance> CreateLiaisonRelanceAsync(LiaisonRelance liaison, CancellationToken cancellationToken = default);
    Task<LiaisonRelance> UpdateLiaisonRelanceAsync(LiaisonRelance liaison, CancellationToken cancellationToken = default);
    Task<LiaisonRelance> GetLiaisonRelanceIdAsync(Guid id, CancellationToken cancellationToken = default);
}
