using Hkn.Application.Modules.Relances.Models;

public interface IRelancesService
{
    Task<Relance> CreateRelanceAsync(Relance relance, CancellationToken cancellationToken = default);
}
