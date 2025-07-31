using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Interfaces;

public interface ITransactionsRibService
{
    Task<TransactionRib> CreateTransactionRibAsync(TransactionRib transactionRib, CancellationToken cancellationToken = default);
    Task<TransactionRib> SoftDeleteTransactionRibAsync(Guid moduleId, CancellationToken cancellationToken = default);
    Task<TransactionRib> GetTransactionRibByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TransactionRib> UpdateTransactionRibAsync(TransactionRib transactionRib, CancellationToken cancellationToken = default);
    Task<List<TransactionRib>> FilterTransactionsRibsAsync(TransactionRibFiltre filtre, CancellationToken cancellationToken = default);
}