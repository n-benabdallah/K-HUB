using Hkn.Application.Modules.Relances.Models;

public interface IRelancesService
{
    Task<Relance> CreateRelanceAsync(Relance relance, CancellationToken cancellationToken = default);
    Task<Relance> DeleteRelanceAsync(Relance relance, CancellationToken cancellationToken = default);
    Task<Relance> GetRelanceIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Relance> GetRelanceExterneIdAsync(Guid externeId, CancellationToken cancellationToken = default);
    Task<Relance> UpdateRelanceAsync(Relance relance, CancellationToken cancellationToken = default);
}
