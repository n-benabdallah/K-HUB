using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Interfaces;

public interface IMandatsService
{
    Task<Mandat> CreateMandatAsync(Mandat mandat, CancellationToken cancellationToken = default);
    Task<Mandat> DeleteMandatAsync(Guid moduleId, CancellationToken cancellationToken = default);
    Task<Mandat> GetMandatByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Mandat> UpdateMandatAsync(Mandat mandat, CancellationToken cancellationToken = default);
}
