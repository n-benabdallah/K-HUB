using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Interfaces;

public interface ITransactionsService
{
    Task<Transaction> CreateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task<Transaction> SoftDeleteTransactionAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Transaction> GetTransactionByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Transaction> GetTransactionByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default);
    Task<Transaction> UpdateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task<List<T>> FilterTransactionsAsync<T, F>(F filtre, CancellationToken cancellationToken = default) where T : Transaction where F : TransactionFiltre;

    // Transaction CB
    Task<TransactionCB> CreateTransactionCBAsync(TransactionCB transaction, CancellationToken cancellationToken = default);
    Task<TransactionCB> GetTransactionCBByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TransactionCB> UpdateTransactionCBAsync(TransactionCB transactionCB, CancellationToken cancellationToken = default);
    Task<TransactionCB?> CancelTransactionCBAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Transaction>> CheckCBLinksAsync(CancellationToken cancellationToken = default);
    //Task UpdateTransactionsStatusAsync(List<Guid> oldTransactionsId, CancellationToken cancellationToken = default);
    Task<bool> CheckIfExistInSystempayAsync(Guid transactionId, CancellationToken cancellationToken = default);
    Task<TransactionStatut> GetSystempayStatutAsync(TransactionCB transaction, CancellationToken cancellationToken = default);

    // Transaction Virement
    Task<TransactionVirement> CreateTransactionVirementAsync(TransactionVirement transaction, CancellationToken cancellationToken = default);
    Task<TransactionVirement> GetTransactionVirementByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TransactionVirement> UpdateTransactionVirementAsync(TransactionVirement transaction, CancellationToken cancellationToken = default);
    Task GenerateXmlVirementsFileAsync(DateTimeOffset debutVirementDate, DateTimeOffset finVirementDate, DateTimeOffset? newVirementDate, CancellationToken cancellationToken = default);

    // Transaction Prelevement CB
    Task<TransactionPrelevementCB> CreateTransactionPrelevementCBAsync(TransactionPrelevementCB transaction, string email, CancellationToken cancellationToken = default);
    Task<TransactionPrelevementCB> GetTransactionPrelevementCBByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TransactionPrelevementCB> UpdateTransactionPrelevementCBAsync(TransactionPrelevementCB transaction, CancellationToken cancellationToken = default);
    Task<TransactionPrelevementCB> CancelTransactionPrelevementCBAsync(Guid id, CancellationToken cancellationToken = default);
    Task CreateAliasSystempayAsync(TransactionPrelevementCB transaction, string email, CancellationToken cancellationToken = default);

    // Transaction Prelevement Sepa
    Task<TransactionPrelevementSepa> CreateTransactionPrelevementSepaAsync(TransactionPrelevementSepa transaction, CancellationToken cancellationToken = default);
    Task<TransactionPrelevementSepa> GetTransactionPrelevementSepaByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TransactionPrelevementSepa> UpdateTransactionPrelevementSepaAsync(TransactionPrelevementSepa transaction, CancellationToken cancellationToken = default);
    Task GenerateXmlPrelevementsFileAsync(string ics, string hokenIban, DateTimeOffset debutPrelevementDate, DateTimeOffset finPrelevementDate, DateTimeOffset? newPrelevementDate, CancellationToken cancellationToken = default);
    Task TansactionsPrelevees(List<Guid> idsTransactionsPrelevees, DateTimeOffset datePrelevement, CancellationToken cancellationToken = default);
}