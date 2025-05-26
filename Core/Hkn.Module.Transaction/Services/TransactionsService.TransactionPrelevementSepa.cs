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
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            TransactionPrelevementSepaEntity entity = _mapper.Map<TransactionPrelevementSepaEntity>(transaction);

            _ = await _context.Transactions.AddAsync(entity, cancellationToken);

            TransactionPrelevementSepa transactionCree = _mapper.Map<TransactionPrelevementSepa>(entity);

            return transactionCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la transaction virement.", ex);
        }
    }

    public async Task<TransactionPrelevementSepa> GetTransactionPrelevementSepaByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionPrelevementSepaEntity? entity = await _context.TransactionsPrelevementSepa.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette transaction n'existe pas.");
            }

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

            return _mapper.Map<TransactionPrelevementSepa>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la transaction virement.", ex);
        }
    }
     
    public async Task GenerateXmlFileAsync(string ics, string hokenIban, DateTimeOffset debutPrelevementDate, DateTimeOffset finPrelevementDate, DateTimeOffset? newPrelevementDate, CancellationToken cancellationToken = default)
    {
        // Filtrage des transactions SEPA en attente split en deux groupes (first et recurr)
        MandatFiltre filtreMandatFirst = new MandatFiltre() { FirstPrelevement = true, InclureSupprime = false, EstActif = true, ICS = ics };
        MandatFiltre filtreMandatRecurr = new MandatFiltre() { FirstPrelevement = false, InclureSupprime = false, EstActif = true, ICS = ics };

        TransactionPrelevementSepaFiltre filtreTransactionsFirst = new TransactionPrelevementSepaFiltre() { Mode = TransactionMode.Prelevement, Statut = TransactionStatut.Attente, DebutPrelevementDate = debutPrelevementDate, FinPrelevementDate = finPrelevementDate, MandatFiltre = filtreMandatFirst };
        TransactionPrelevementSepaFiltre filtreTransactionsRecurr = new TransactionPrelevementSepaFiltre() { Mode = TransactionMode.Prelevement, Statut = TransactionStatut.Attente, DebutPrelevementDate = debutPrelevementDate, FinPrelevementDate = finPrelevementDate, MandatFiltre = filtreMandatRecurr };

        List<TransactionPrelevementSepa> transactionsSepaFirst = await FilterTransactionsAsync<TransactionPrelevementSepa, TransactionPrelevementSepaFiltre>(filtreTransactionsFirst, cancellationToken);
        List<TransactionPrelevementSepa> transactionsSepaRecurr = await FilterTransactionsAsync<TransactionPrelevementSepa, TransactionPrelevementSepaFiltre>(filtreTransactionsRecurr, cancellationToken);

        List<List<TransactionPrelevementSepa>> transactionsSepaFirstGroupee = [];
        List<List<TransactionPrelevementSepa>> transactionsSepaRecurrGroupee = [];

        // TODO : Trouver moyen de créer un lot sans passer par command ?? nouveau service ? autre solution?
        if (newPrelevementDate == null)
        {
            transactionsSepaFirstGroupee = transactionsSepaFirst.Where(t => t.PrelevementDate != null).GroupBy(t => t.PrelevementDate.Value.Date).Select(g => g.ToList()).ToList();
            transactionsSepaFirstGroupee.ForEach(async groupe =>
            {
                LotPrelevements lotFirst = new() { TransfertDate = DateTimeOffset.Now, SommeTotale = transactionsSepaFirst.Sum(e => e.Montant), NombreTransactions = transactionsSepaFirst.Count }; // à remplacer
                LotPrelevements dbLotFirst = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lotFirst, cancellationToken);
                groupe.ForEach(async transaction =>
                {
                    transaction.LotId = dbLotFirst.Id;
                    transaction = await UpdateTransactionPrelevementSepaAsync(transaction);
                });
            });
            transactionsSepaRecurrGroupee = transactionsSepaRecurr.Where(t => t.PrelevementDate != null).GroupBy(t => t.PrelevementDate.Value.Date).Select(g => g.ToList()).ToList();
            transactionsSepaRecurrGroupee.ForEach(async groupe =>
            {
                LotPrelevements lotRecurr = new() { TransfertDate = DateTimeOffset.Now, SommeTotale = transactionsSepaFirst.Sum(e => e.Montant), NombreTransactions = transactionsSepaRecurr.Count };// à remplacer
                LotPrelevements dbLotRecurr = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lotRecurr, cancellationToken);
                groupe.ForEach(async transaction =>
                {
                    transaction.LotId = dbLotRecurr.Id;
                    transaction = await UpdateTransactionPrelevementSepaAsync(transaction);
                });
            });
        }
        else
        {
            LotPrelevements lotFirst = new() { TransfertDate = DateTimeOffset.Now, SommeTotale = transactionsSepaFirst.Sum(e => e.Montant), NombreTransactions = transactionsSepaFirst.Count };// à remplacer
            LotPrelevements dbLotFirst = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lotFirst, cancellationToken);
            transactionsSepaFirst.ForEach(async transaction =>
            {
                transaction.PrelevementDate = newPrelevementDate;
                transaction.LotId = dbLotFirst.Id;
                transaction = await UpdateTransactionPrelevementSepaAsync(transaction);
            });
            transactionsSepaFirstGroupee = [transactionsSepaFirst];


            LotPrelevements lotRecurr = new() { TransfertDate = DateTimeOffset.Now, SommeTotale = transactionsSepaRecurr.Sum(e => e.Montant), NombreTransactions = transactionsSepaRecurr.Count };// à remplacer
            LotPrelevements dbLotRecurr = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lotRecurr, cancellationToken);
            transactionsSepaRecurr.ForEach(async transaction =>
            {
                transaction.PrelevementDate = newPrelevementDate;
                transaction.LotId = dbLotRecurr.Id;
                transaction = await UpdateTransactionPrelevementSepaAsync(transaction);
            });
            transactionsSepaRecurrGroupee = [transactionsSepaRecurr];
        }

        // Génération d'un xml sepa pour chaque groupe de lots
        await _xmlSepaGeneratorService.GenerateXml(transactionsSepaFirstGroupee, true, cancellationToken);
        await _xmlSepaGeneratorService.GenerateXml(transactionsSepaRecurrGroupee, false, cancellationToken);
    }

    public async Task XmlDeposes(Guid idLot, CancellationToken cancellationToken = default)
    {
        // TODO : pour chaque transaction mettre à jour le staut = transfere, mettre à jour dateTransfert
        LotPrelevements lot = await _lotsPrelevementsService.GetLotPrelevementsByIdAsync(idLot, cancellationToken);

        //foreach (Guid transactionId in lot.Transactions)
        //{
        //    TransactionPrelevementSepa transaction = await GetTransactionPrelevementSepaByIdAsync(transactionId);
        //    transaction.Statut = TransactionStatut.Transfere;
        //    transaction.TransfertDate = DateTimeOffset.Now;
        //}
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

        List<MandatEntity> mandatsEntityList = await query.ToListAsync();

        foreach(MandatEntity mandatEntity in mandatsEntityList)
        {
            mandatEntity.DernierPrelevementDate = datePrelevement;
        }
    }
}