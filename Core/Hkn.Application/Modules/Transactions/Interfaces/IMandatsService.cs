using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Interfaces;

public interface IMandatsService
{
    Task<Mandat> CreateMandatAsync(Mandat mandat, CancellationToken cancellationToken = default);
    Task<Mandat> SoftDeleteMandatAsync(Guid moduleId, CancellationToken cancellationToken = default);
    Task<Mandat> GetMandatByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Mandat> UpdateMandatAsync(Mandat mandat, CancellationToken cancellationToken = default);
    Task<List<Mandat>> FilterMandatsAsync(MandatFiltre filtre, CancellationToken cancellationToken = default);
    Task<Mandat> DeactivateMandatAsync(Guid mandatId, CancellationToken cancellationToken = default);
}
