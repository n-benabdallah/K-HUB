using Hkn.Application.Modules.Transactions.Models;
using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ITransactionsCBService
{
    Task<LienSystempayTransaction?> CreatePaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default);
    Task<TransactionCB> UpdatePaymentOrder(TransactionCB newTransaction, string paymentOrderId, CancellationToken cancellationToken = default);
    Task<TransactionCB> GetPaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default);
    Task<TransactionCB> CancelPaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default);
    Task<TransactionCB> GetTransaction(string transactionId, CancellationToken cancellationToken = default);
    Task<bool> CheckIfExist(Guid transactionId, CancellationToken cancellationToken = default);
}
