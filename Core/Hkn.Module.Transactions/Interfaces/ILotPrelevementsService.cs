using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ILotPrelevementsService
{
    Task<LotPrelevements> CreateLotPrelevementsAsync(LotPrelevements lotPrelevements, CancellationToken cancellationToken = default);
    Task<LotPrelevements> DeleteLotPrelevementsAsync(Guid moduleId, CancellationToken cancellationToken = default);
    Task<LotPrelevements> GetLotPrelevementsByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
