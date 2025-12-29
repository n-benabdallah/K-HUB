using Hkn.Application.Modules.Transactions.Models;
using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ISystempayService
{
    Task<LienSystempayTransactionCB?> CreatePaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default);
    Task<TransactionCB> UpdatePaymentOrder(TransactionCB newTransaction, CancellationToken cancellationToken = default);
    Task<Transaction> GetPaymentOrder(Transaction transaction, CancellationToken cancellationToken = default);
    Task<TransactionCB> CancelPaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default);
    Task<TransactionCB> GetTransaction(string transactionId, CancellationToken cancellationToken = default);
    Task<bool> CheckIfExist(Guid transactionId, CancellationToken cancellationToken = default);
    Task<LienSystempayTransactionPrelevementCB> CreateAliasWithPayment(TransactionPrelevementCB transaction, string email, CancellationToken cancellationToken = default);
    Task<LienSystempayAbonnement> CreateSubscription(Abonnement abonnement, string alias, CancellationToken cancellationToken = default);
    Task<TransactionPrelevementCB> UpdatePaymentOrder(TransactionPrelevementCB newTransaction, CancellationToken cancellationToken = default);
    Task<Abonnement> GetSubscription(Guid abonnementId, CancellationToken cancellationToken = default);
    Task<CBInfos> GetCBInfosByAlias(string alias, CancellationToken cancellationToken = default);
    Task<string?> GetAliasByTransactionId(Guid transactionId, CancellationToken cancellationToken = default);
    Task<bool> CancelSubscription(Guid abonnementId, CancellationToken cancellationToken = default);
    Task<LienSystempayAbonnement> UpdateSubscription(Abonnement abonnement, string alias, CancellationToken cancellationToken = default);
    Task<TransactionPrelevementCB> CancelPaymentOrder(TransactionPrelevementCB transaction, CancellationToken cancellationToken = default);
}
