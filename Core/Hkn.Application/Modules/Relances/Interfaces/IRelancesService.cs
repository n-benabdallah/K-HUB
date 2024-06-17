using Hkn.Application.Modules.Relances.Models;

public interface IRelancesService
{
    Task<Relance> CreateRelanceAsync(Relance relance, CancellationToken cancellationToken = default);
    Task<Relance> DeleteRelanceAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<Relance> GetRelanceByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Relance> GetRelanceByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default);
    Task<Relance> UpdateRelanceAsync(Relance relance, CancellationToken cancellationToken = default);
    Task<List<Relance>> FilterRelancesAsync(RelanceFiltre? filtre, CancellationToken cancellationToken = default);
    Task<List<Relance>> ListRelancesIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);

    // Spécifique hangfire
    Task<Relance> ExecuteRelanceAsync(Relance relance, CancellationToken cancellationToken);
    Task<Relance> FollowingSuccessfulExecutionAsync(Relance relance, CancellationToken cancellationToken);
    Task<Relance> FollowingFailureExecutionAsync(Relance relance, CancellationToken cancellationToken);
}
