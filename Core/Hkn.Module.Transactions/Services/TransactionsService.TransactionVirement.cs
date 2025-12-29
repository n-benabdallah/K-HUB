using Hkn.Application.Modules.Transactions.Enums;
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
            ArgumentNullException.ThrowIfNull(transaction);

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

            ArgumentNullException.ThrowIfNull(entity);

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

            ArgumentNullException.ThrowIfNull(entity);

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

    public async Task GenerateXmlVirementsFileAsync(
        DateTimeOffset debutVirementDate,
        DateTimeOffset finVirementDate,
        DateTimeOffset? newVirementDate,
        CancellationToken cancellationToken = default)
    {
        TransactionVirementFiltre filtreTransactions = new TransactionVirementFiltre
        {
            Mode = TransactionMode.Virement,
            Statut = TransactionStatut.Attente,
            DebutVirementDate = debutVirementDate,
            FinVirementDate = finVirementDate
        };

        List<TransactionVirement> transactionsSepa = await FilterTransactionsAsync<TransactionVirement, TransactionVirementFiltre>(filtreTransactions, cancellationToken);

        List<List<TransactionVirement>> transactionsSepaGroupee;

        DateTimeOffset transfertDateNow = DateTimeOffset.UtcNow;

        if (newVirementDate == null)
        {
            transactionsSepaGroupee = transactionsSepa
                .Where(t => t.VirementDate != null)
                .GroupBy(t => t.VirementDate!.Value.Date)
                .Select(g => g.ToList())
                .ToList();

            foreach (List<TransactionVirement> groupe in transactionsSepaGroupee)
            {
                LotVirements lot = new LotVirements
                {
                    TransfertDate = transfertDateNow,
                    SommeTotale = groupe.Sum(e => e.Montant),
                    NombreTransactions = groupe.Count,
                    CreationDate = DateTimeOffset.UtcNow,
                    ModificationDate = DateTimeOffset.UtcNow,
                    EstSupprime = false
                };

                LotVirements dbLot = await _lotsVirementsService.CreateLotVirementsAsync(lot, cancellationToken);

                foreach (TransactionVirement transaction in groupe)
                {
                    transaction.Statut = TransactionStatut.Transfere;
                    transaction.TransfertDate = transfertDateNow;
                    transaction.LotId = dbLot.Id;

                    await UpdateTransactionVirementAsync(transaction, cancellationToken);
                }
            }
        }
        else
        {
            LotVirements lot = new LotVirements
            {
                TransfertDate = transfertDateNow,
                SommeTotale = transactionsSepa.Sum(e => e.Montant),
                NombreTransactions = transactionsSepa.Count,
                CreationDate = DateTimeOffset.UtcNow,
                ModificationDate = DateTimeOffset.UtcNow,
                EstSupprime = false
            };

            LotVirements dbLot = await _lotsVirementsService.CreateLotVirementsAsync(lot, cancellationToken);

            foreach (TransactionVirement transaction in transactionsSepa)
            {
                transaction.Statut = TransactionStatut.Transfere;
                transaction.TransfertDate = transfertDateNow;
                transaction.VirementDate = newVirementDate;
                transaction.LotId = dbLot.Id;

                await UpdateTransactionVirementAsync(transaction, cancellationToken);
            }

            transactionsSepaGroupee = new() { transactionsSepa };
        }

        await _xmlSepaGeneratorService.GenerateXmlVirement(transactionsSepaGroupee, cancellationToken);
    }
}