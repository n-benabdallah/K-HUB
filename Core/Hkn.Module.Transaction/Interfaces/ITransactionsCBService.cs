using Hkn.Application.Modules.Transactions.Models;
using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ITransactionsCBService
{
    Task<LienSystempayTransaction?> CreatePaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default);
}
