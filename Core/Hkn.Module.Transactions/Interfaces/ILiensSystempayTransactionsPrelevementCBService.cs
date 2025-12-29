using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ILiensSystempayTransactionsPrelevementCBService
{
    Task<LienSystempayTransactionPrelevementCB> CreateLienSystempayTransactionAsync(LienSystempayTransactionPrelevementCB lien, CancellationToken cancellationToken = default);
    Task<LienSystempayTransactionPrelevementCB> GetLienByTransactionIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LienSystempayTransactionPrelevementCB> GetLienBySystempayIdAsync(string id, CancellationToken cancellationToken = default);
}
