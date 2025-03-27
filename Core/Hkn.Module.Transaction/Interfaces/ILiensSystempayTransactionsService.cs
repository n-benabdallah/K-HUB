using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ILiensSystempayTransactionsService
{
    Task<LienSystempayTransaction> CreateLienSystempayTransactionAsync(LienSystempayTransaction lien, CancellationToken cancellationToken = default);
}
