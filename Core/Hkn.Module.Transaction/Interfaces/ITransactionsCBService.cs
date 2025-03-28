using Hkn.Application.Modules.Transactions.Models;
using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ITransactionsCBService
{
    Task<LienSystempayTransaction?> CreatePaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default);
    Task<TransactionCB?> UpdatePaymentOrder(TransactionCB newTransaction, string paymentOrderId, CancellationToken cancellationToken = default);
    Task<TransactionCB?> GetPaymentOrder(LienSystempayTransaction lien, CancellationToken cancellationToken = default);
    Task<TransactionCB?> CancelPaymentOrder(LienSystempayTransaction lien, CancellationToken cancellationToken = default);

}
