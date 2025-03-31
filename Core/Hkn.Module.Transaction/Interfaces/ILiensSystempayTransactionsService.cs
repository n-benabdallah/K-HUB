using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ILiensSystempayTransactionsService
{
    Task<LienSystempayTransaction> CreateLienSystempayTransactionAsync(LienSystempayTransaction lien, CancellationToken cancellationToken = default);
    Task<LienSystempayTransaction> GetLienByTransactionIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LienSystempayTransaction> GetLienBySystempayIdAsync(string id, CancellationToken cancellationToken = default);
}
