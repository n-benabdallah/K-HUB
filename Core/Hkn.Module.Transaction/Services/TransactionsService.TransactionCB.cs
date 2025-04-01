using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;
using Hkn.Module.Transactions.Models;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Module.Transactions.Services;

public partial class TransactionsService : ITransactionsService
{
    public async Task<TransactionCB> CreateTransactionCBAsync(TransactionCB transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            TransactionCBEntity entity = _mapper.Map<TransactionCBEntity>(transaction);

            _ = await _context.TransactionsCB.AddAsync(entity, cancellationToken);

            TransactionCB transactionCree = _mapper.Map<TransactionCB>(entity);

            LienSystempayTransaction lien = await _transactionsCBService.CreatePaymentOrder(transactionCree, cancellationToken);

            LienSystempayTransactionEntity lienEntity = _mapper.Map<LienSystempayTransactionEntity>(lien);

            _ = await _context.LiensSystempayTransactions.AddAsync(lienEntity, cancellationToken);

            return transactionCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la transaction CB.", ex);
        }
    }

    public async Task<TransactionCB> GetTransactionCBByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionCBEntity? entity = await _context.TransactionsCB.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette transaction n'existe pas.");
            }

            return _mapper.Map<TransactionCB>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la transaction par son Id.", ex);
        }
    }

    public async Task<TransactionCB> UpdateTransactionCBAsync(TransactionCB transactionCB, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionCBEntity? entity = await _context.TransactionsCB.FindAsync([transactionCB.ModuleId], cancellationToken: cancellationToken);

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

            LienSystempayTransaction? lienEntity = await _liensSystempayTransactionsService.GetLienByTransactionIdAsync(transactionCB.ModuleId);

            TransactionCB? updatedTransaction = await _transactionsCBService.UpdatePaymentOrder(transactionCB, lienEntity.SystempayId, cancellationToken);

            return _mapper.Map<TransactionCB>(updatedTransaction);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la transaction.", ex);
        }
    }

    public async Task<TransactionCB?> CancelTransactionCBAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionEntity? entity = await _context.Transactions.FirstOrDefaultAsync(q => q.ApplicationId == id, cancellationToken: cancellationToken);

            TransactionCB? transactionCB = await _transactionsCBService.CancelPaymentOrder(id, cancellationToken);

            return transactionCB;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la transaction par son Id Externe.", ex);
        }
    }

    public async Task<List<Transaction>> CheckCBLinksAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<Transaction> transactionsSuspectes = [];

            TransactionFiltre filtre = new TransactionFiltre() { Mode = TransactionMode.CB, Statut = TransactionStatut.Attente };
            List<Transaction>  transactionsAVerifier = await FilterTransactionsAsync(filtre, cancellationToken);

            for (int i=0; i<transactionsAVerifier.Count; i++)
            {
                TransactionCB? transactionCB = await _transactionsCBService.GetPaymentOrder(transactionsAVerifier[i].Id, cancellationToken);

                if (transactionCB?.Statut != transactionsAVerifier[i].Statut)
                {
                    transactionsSuspectes.Add(transactionsAVerifier[i]);
                }
            }                        

            return transactionsSuspectes;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la vérification de la conformité des transactions CB.", ex);
        }
    }
}
