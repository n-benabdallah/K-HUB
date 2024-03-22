using Hkn.Application.Modules.Relances.Models;

namespace Hkn.Application.Modules.Relances.Services;

internal interface IRelanceService
{
    Task<List<Relance>> ListRelancesIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken);
}