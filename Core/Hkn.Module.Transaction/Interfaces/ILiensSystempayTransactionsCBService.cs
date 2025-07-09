using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ILiensSystempayTransactionsCBService
{
    Task<LienSystempayTransactionCB> CreateLienSystempayTransactionAsync(LienSystempayTransactionCB lien, CancellationToken cancellationToken = default);
    Task<LienSystempayTransactionCB> GetLienByTransactionIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LienSystempayTransactionCB> GetLienBySystempayIdAsync(string id, CancellationToken cancellationToken = default);
}
