using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;
using Hkn.Module.Transactions.Models;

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

            LienSystempayTransactionCB lien = await _systempayService.CreatePaymentOrder(transactionCree, cancellationToken);

            LienSystempayTransactionCBEntity lienEntity = _mapper.Map<LienSystempayTransactionCBEntity>(lien);

            _ = await _context.LiensSystempayTransactionsCB.AddAsync(lienEntity, cancellationToken);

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

    public async Task<TransactionCB> UpdateTransactionCBAsync(TransactionCB transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionCBEntity? entity = await _context.TransactionsCB.FindAsync([transaction.ModuleId], cancellationToken: cancellationToken);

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

            if (await CheckIfExistInSystempayAsync(transaction.ModuleId))
            {
                await _systempayService.UpdatePaymentOrder(transaction, cancellationToken);
            }

            _ = _mapper.Map(transaction, entity);

            return _mapper.Map<TransactionCB>(entity);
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
            TransactionCBEntity? entity = await _context.TransactionsCB.FindAsync([id], cancellationToken: cancellationToken);
            TransactionCB transaction = _mapper.Map<TransactionCB>(entity);

            TransactionCB? canceledTransaction = await _systempayService.CancelPaymentOrder(transaction, cancellationToken);

            return canceledTransaction;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'annulation de la transaction CB.", ex);
        }
    }

    public async Task<List<Transaction>> CheckCBLinksAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<Transaction> transactionsSuspectes = [];

            TransactionCBFiltre filtre = new TransactionCBFiltre() { Mode = TransactionMode.CB, Statut = TransactionStatut.Attente };
            List<TransactionCB> transactionsAVerifier = await FilterTransactionsAsync<TransactionCB, TransactionCBFiltre>(filtre, cancellationToken);

            foreach (TransactionCB transactionAVerifier in transactionsAVerifier)
            {
                bool existInSystempay = await CheckIfExistInSystempayAsync(transactionAVerifier.ModuleId);
                if (existInSystempay)
                {
                    TransactionStatut statut = await GetSystempayStatutAsync(transactionAVerifier);
                    if (transactionAVerifier.Statut != statut)
                    {
                        transactionsSuspectes.Add(transactionAVerifier);
                    }
                }
                else
                {
                    transactionsSuspectes.Add(transactionAVerifier);
                }
            }

            return transactionsSuspectes;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la vérification de la conformité des transactions CB.", ex);
        }
    }

    //public async Task UpdateTransactionsStatusAsync(List<Guid> oldTransactionsId, CancellationToken cancellationToken = default)
    //{
    //    try
    //    {
    //        foreach (Guid id in oldTransactionsId)
    //        {
    //            TransactionCBEntity? entity = await _context.TransactionsCB.FindAsync([id], cancellationToken: cancellationToken);

    //            if (entity == null)
    //            {
    //                throw new ArgumentException(
    //                    "Cette transaction n'existe pas.");
    //            }

    //            TransactionCB oldTransaction = _mapper.Map<TransactionCB>(entity);

    //            if (await _systempayService.CheckIfExist(oldTransaction.ModuleId, cancellationToken))
    //            {
    //                Transaction? transactionCB = await _systempayService.GetPaymentOrder(oldTransaction, cancellationToken);

    //                entity.Statut = _mapper.Map<TransactionStatutEnum>(transactionCB.Statut);
    //            }
    //            else
    //            {
    //                entity.Statut = TransactionStatutEnum.Expire;
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new Exception("Erreur lors de la mise à jour du statut de la transaction CB.", ex);
    //    }
    //}
    
    //public async Task UpdateTransactionsStatusAsync(List<Guid> oldTransactionsId, CancellationToken cancellationToken = default)
    //{
    //    try
    //    {
    //        foreach (Guid id in oldTransactionsId)
    //        {
    //            TransactionCBEntity? entity = await _context.TransactionsCB.FindAsync([id], cancellationToken: cancellationToken);

    //            if (entity == null)
    //            {
    //                throw new ArgumentException(
    //                    "Cette transaction n'existe pas.");
    //            }

    //            TransactionCB oldTransaction = _mapper.Map<TransactionCB>(entity);
                
    //            bool existInSystempay = await CheckIfExistInSystempayAsync(oldTransaction.ModuleId);
    //            if (existInSystempay)
    //            {
    //                TransactionStatut statut = await GetTransactionCBSystempayStatutAsync(oldTransaction);
    //                entity.Statut = _mapper.Map<TransactionStatutEnum>(statut);
    //            }
    //            else
    //            {
    //                entity.Statut = TransactionStatutEnum.Expire;
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new Exception("Erreur lors de la mise à jour du statut de la transaction CB.", ex);
    //    }
    //}

    public async Task<bool> CheckIfExistInSystempayAsync(Guid transactionId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _systempayService.CheckIfExist(transactionId, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la vérification de l'existence de la transaction dans systempay.", ex);
        }
    }

    public async Task<TransactionStatut> GetSystempayStatutAsync(TransactionCB transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            Transaction? transactionSystempay = await _systempayService.GetPaymentOrder(transaction, cancellationToken);

            return transactionSystempay.Statut;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du statut de la transaction dans systempay.", ex);
        }
    }
}