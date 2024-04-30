using Hkn.Application.CoucheCourtiers.Agences.Models;

namespace Hkn.Application.CoucheCourtiers.Agences.Interfaces;
public interface IAgenceService
{
    Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> UpdateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> DeleteAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> GetAgenceIdAsync(Guid id, CancellationToken cancellationToken = default);
}
