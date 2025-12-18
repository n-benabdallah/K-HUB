using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Module.Transactions.Services;

public partial class TransactionsService : ITransactionsService
{
    public async Task<TransactionPrelevementSepa> CreateTransactionPrelevementSepaAsync(TransactionPrelevementSepa transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(transaction);

            TransactionPrelevementSepaEntity entity = _mapper.Map<TransactionPrelevementSepaEntity>(transaction);

            _ = await _context.Transactions.AddAsync(entity, cancellationToken);

            TransactionPrelevementSepa transactionCree = _mapper.Map<TransactionPrelevementSepa>(entity);

            return transactionCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la transaction prelevement sepa.", ex);
        }
    }

    public async Task<TransactionPrelevementSepa> GetTransactionPrelevementSepaByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionPrelevementSepaEntity? entity = await _context.TransactionsPrelevementSepa.FindAsync([id], cancellationToken: cancellationToken);

            ArgumentNullException.ThrowIfNull(entity);

            return _mapper.Map<TransactionPrelevementSepa>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la transaction par son Id.", ex);
        }
    }

    public async Task<TransactionPrelevementSepa> UpdateTransactionPrelevementSepaAsync(TransactionPrelevementSepa transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionPrelevementSepaEntity? entity = await _context.TransactionsPrelevementSepa.FindAsync([transaction.ModuleId], cancellationToken: cancellationToken);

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

            return _mapper.Map<TransactionPrelevementSepa>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la transaction prelevement sepa.", ex);
        }
    }

    public async Task GenerateXmlPrelevementsFileAsync(
        string ics,
        string hokenIban,
        DateTimeOffset debutPrelevementDate,
        DateTimeOffset finPrelevementDate,
        DateTimeOffset? newPrelevementDate,
        CancellationToken cancellationToken = default)
    {
        MandatFiltre filtreMandatFirst = new() { FirstPrelevement = true, InclureSupprime = false, InclureNonActif = false, ICS = ics };
        MandatFiltre filtreMandatRecurr = new() { FirstPrelevement = false, InclureSupprime = false, InclureNonActif = false, ICS = ics };

        TransactionPrelevementSepaFiltre filtreTransactionsFirst = new TransactionPrelevementSepaFiltre
        {
            Mode = TransactionMode.Prelevement,
            Statut = TransactionStatut.Attente,
            DebutPrelevementDate = debutPrelevementDate,
            FinPrelevementDate = finPrelevementDate,
            MandatFiltre = filtreMandatFirst
        };

        TransactionPrelevementSepaFiltre filtreTransactionsRecurr = new TransactionPrelevementSepaFiltre
        {
            Mode = TransactionMode.Prelevement,
            Statut = TransactionStatut.Attente,
            DebutPrelevementDate = debutPrelevementDate,
            FinPrelevementDate = finPrelevementDate,
            MandatFiltre = filtreMandatRecurr
        };

        List<TransactionPrelevementSepa> transactionsSepaFirst = await FilterTransactionsAsync<TransactionPrelevementSepa, TransactionPrelevementSepaFiltre>(filtreTransactionsFirst, cancellationToken);
        List<TransactionPrelevementSepa> transactionsSepaRecurr = await FilterTransactionsAsync<TransactionPrelevementSepa, TransactionPrelevementSepaFiltre>(filtreTransactionsRecurr, cancellationToken);

        DateTimeOffset transfertDateNow = DateTimeOffset.UtcNow;

        if (newPrelevementDate is null)
        {
            List<List<TransactionPrelevementSepa>> firstGroupes = transactionsSepaFirst
                .Where(t => t.PrelevementDate != null)
                .GroupBy(t => t.PrelevementDate!.Value.UtcDateTime.Date)
                .Select(g => g.ToList())
                .ToList();

            foreach (List<TransactionPrelevementSepa>? groupe in firstGroupes)
            {
                LotPrelevements lot = new LotPrelevements
                {
                    TransfertDate = transfertDateNow,
                    SommeTotale = groupe.Sum(e => e.Montant),
                    NombreTransactions = groupe.Count,
                    CreationDate = DateTimeOffset.UtcNow,
                    ModificationDate = DateTimeOffset.UtcNow,
                    EstSupprime = false
                };

                LotPrelevements dbLot = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lot, cancellationToken);

                foreach (TransactionPrelevementSepa? transaction in groupe)
                {
                    transaction.Statut = TransactionStatut.Transfere;
                    transaction.TransfertDate = transfertDateNow;
                    transaction.LotId = dbLot.Id;

                    await UpdateTransactionPrelevementSepaAsync(transaction, cancellationToken);
                }
            }

            await _xmlSepaGeneratorService.GenerateXmlPrelevement(firstGroupes, true, cancellationToken);

            List<List<TransactionPrelevementSepa>> recurrGroupes = transactionsSepaRecurr
                .Where(t => t.PrelevementDate != null)
                .GroupBy(t => t.PrelevementDate!.Value.UtcDateTime.Date)
                .Select(g => g.ToList())
                .ToList();

            foreach (List<TransactionPrelevementSepa> groupe in recurrGroupes)
            {
                LotPrelevements lot = new LotPrelevements
                {
                    TransfertDate = transfertDateNow,
                    SommeTotale = groupe.Sum(e => e.Montant),
                    NombreTransactions = groupe.Count,
                    CreationDate = DateTimeOffset.UtcNow,
                    ModificationDate = DateTimeOffset.UtcNow,
                    EstSupprime = false
                };

                LotPrelevements dbLot = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lot, cancellationToken);

                foreach (TransactionPrelevementSepa? transaction in groupe)
                {
                    transaction.Statut = TransactionStatut.Transfere;
                    transaction.TransfertDate = transfertDateNow;
                    transaction.LotId = dbLot.Id;

                    await UpdateTransactionPrelevementSepaAsync(transaction, cancellationToken);
                }
            }

            await _xmlSepaGeneratorService.GenerateXmlPrelevement(recurrGroupes, false, cancellationToken);
        }
        else
        {
            if (transactionsSepaFirst.Count > 0)
            {
                LotPrelevements lot = new LotPrelevements
                {
                    TransfertDate = transfertDateNow,
                    SommeTotale = transactionsSepaFirst.Sum(e => e.Montant),
                    NombreTransactions = transactionsSepaFirst.Count,
                    CreationDate = DateTimeOffset.UtcNow,
                    ModificationDate = DateTimeOffset.UtcNow,
                    EstSupprime = false
                };

                LotPrelevements dbLot = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lot, cancellationToken);

                foreach (TransactionPrelevementSepa transaction in transactionsSepaFirst)
                {
                    transaction.Statut = TransactionStatut.Transfere;
                    transaction.TransfertDate = transfertDateNow;
                    transaction.PrelevementDate = newPrelevementDate;
                    transaction.LotId = dbLot.Id;

                    await UpdateTransactionPrelevementSepaAsync(transaction, cancellationToken);
                }

                await _xmlSepaGeneratorService.GenerateXmlPrelevement(new() { transactionsSepaFirst }, true, cancellationToken);
            }

            if (transactionsSepaRecurr.Count > 0)
            {
                LotPrelevements lot = new LotPrelevements
                {
                    TransfertDate = transfertDateNow,
                    SommeTotale = transactionsSepaRecurr.Sum(e => e.Montant),
                    NombreTransactions = transactionsSepaRecurr.Count,
                    CreationDate = DateTimeOffset.UtcNow,
                    ModificationDate = DateTimeOffset.UtcNow,
                    EstSupprime = false
                };

                LotPrelevements dbLot = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lot, cancellationToken);

                foreach (TransactionPrelevementSepa transaction in transactionsSepaRecurr)
                {
                    transaction.Statut = TransactionStatut.Transfere;
                    transaction.TransfertDate = transfertDateNow;
                    transaction.PrelevementDate = newPrelevementDate;
                    transaction.LotId = dbLot.Id;

                    await UpdateTransactionPrelevementSepaAsync(transaction, cancellationToken);
                }

                await _xmlSepaGeneratorService.GenerateXmlPrelevement(new() { transactionsSepaRecurr }, false, cancellationToken);
            }
        }
    }

    public async Task TansactionsPrelevees(List<Guid> idsTransactionsPrelevees, DateTimeOffset datePrelevement, CancellationToken cancellationToken = default)
    {
        // TODO: une fonction qui recup un fichier xml de transactions prelevees et qui met à jour les datesDernierPrelevement dans les mandats
        IQueryable<MandatEntity> query = _context.Mandats.OfType<MandatEntity>().Where(x => true);

        var queryTransactionsWithMandat = from mandat in query
                                          join transaction in _context.TransactionsPrelevementSepa
                                          on mandat.HokenRibId equals transaction.HokenRibId
                                          where mandat.EstSupprime == false && mandat.EstActif == true
                                          select new { mandat, transaction };

        queryTransactionsWithMandat = queryTransactionsWithMandat.Where(x => idsTransactionsPrelevees.Contains(x.transaction.Id));

        query = queryTransactionsWithMandat.Select(t => t.mandat);

        List<MandatEntity> mandatsEntityList = await query.ToListAsync(cancellationToken: cancellationToken);

        foreach(MandatEntity mandatEntity in mandatsEntityList)
        {
            mandatEntity.DernierPrelevementDate = datePrelevement;
        }
    }
}