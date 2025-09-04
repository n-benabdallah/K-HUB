using Hkn.Application.CoucheCompta.Models;

namespace Hkn.Application.CoucheCompta.Interfaces;

public partial interface IComptaService
{
    Task<Quittance_Transaction> CreateQuittance_TransactionAsync(Quittance_Transaction quittance_transaction, CancellationToken cancellationToken = default);
    Task<Quittance_Transaction> UpdateQuittance_TransactionAsync(Quittance_Transaction quittance_transaction, CancellationToken cancellationToken = default);
    Task<Quittance_Transaction> DeleteQuittance_TransactionAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Quittance_Transaction> GetQuittance_TransactionByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Quittance_Transaction>> FilterQuittances_TransactionsAsync(Quittance_TransactionFiltre filtre, CancellationToken cancellationToken = default);
}