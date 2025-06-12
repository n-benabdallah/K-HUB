using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ILotVirementsService
{
    Task<LotVirements> CreateLotVirementsAsync(LotVirements lotVirements, CancellationToken cancellationToken = default);
    Task<LotVirements> DeleteLotVirementsAsync(Guid moduleId, CancellationToken cancellationToken = default);
    Task<LotVirements> GetLotVirementsByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
