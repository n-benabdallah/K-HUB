using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Interfaces;

public interface ICBInfosService
{
    Task<CBInfos> CreateCBInfosAsync(CBInfos cbInfos, CancellationToken cancellationToken = default);
    Task<CBInfos> GetCBInfosByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CBInfos> GetCBInfosByTransactionIdAsync(Guid transactionId, CancellationToken cancellationToken = default);
    Task<CBInfos> UpdateCBInfos(CBInfos cbInfos, CancellationToken cancellationToken = default);
    Task<CBInfos> GetCBInfosAsync(string alias, CancellationToken cancellationToken = default);
}
