using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;

namespace Hkn.Module.Transactions.Services;

public partial class TransactionsService : ITransactionsService
{
    public async Task<TransactionVirement> CreateTransactionVirementAsync(TransactionVirement transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            TransactionVirementEntity entity = _mapper.Map<TransactionVirementEntity>(transaction);

            _ = await _context.Transactions.AddAsync(entity, cancellationToken);

            TransactionVirement transactionCree = _mapper.Map<TransactionVirement>(entity);

            return transactionCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la transaction virement.", ex);
        }
    }

    public async Task<TransactionVirement> GetTransactionVirementByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionVirementEntity? entity = await _context.TransactionsVirement.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette transaction n'existe pas.");
            }

            return _mapper.Map<TransactionVirement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la transaction virement par son Id.", ex);
        }
    }

    public async Task<TransactionVirement> UpdateTransactionVirementAsync(TransactionVirement transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionVirementEntity? entity = await _context.TransactionsVirement.FindAsync([transaction.ModuleId], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette transaction n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette transaction a été supprimée.");
            }

            if (entity.Statut == TransactionStatutEnum.Expire)
            {
                throw new ArgumentException(
                    "Le lien de la transaction a expiré.");
            }
            else if (entity.Statut == TransactionStatutEnum.Annule)
            {
                throw new ArgumentException(
                    "La transaction a été annulée");
            }

            _ = _mapper.Map(transaction, entity);

            return _mapper.Map<TransactionVirement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la transaction virement.", ex);
        }
    }
}
