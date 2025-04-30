using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;
using Hkn.Module.Transactions.Models;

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

    public async void GenerateXmlFileAsync(CancellationToken cancellationToken = default)
    {
        // Filtrage des transactions SEPA en attente split en deux groupes (first et recurr)
        MandatFiltre filtreMandatFirst = new MandatFiltre() { FirstPrelevement = true, InclureSupprime = false, EstActif = true };
        MandatFiltre filtreMandatRecurr = new MandatFiltre() { FirstPrelevement = false, InclureSupprime = false, EstActif = true };

        TransactionPrelevementSepaFiltre filtreTransactionsFirst = new TransactionPrelevementSepaFiltre() { Mode = TransactionMode.Prelevement, Statut = TransactionStatut.Attente, MandatFiltre = filtreMandatFirst };
        TransactionPrelevementSepaFiltre filtreTransactionsRecurr = new TransactionPrelevementSepaFiltre() { Mode = TransactionMode.Prelevement, Statut = TransactionStatut.Attente, MandatFiltre = filtreMandatRecurr };

        List<TransactionPrelevementSepa> transactionsSepaFirst = await FilterTransactionsAsync<TransactionPrelevementSepa, TransactionPrelevementSepaFiltre>(filtreTransactionsFirst, cancellationToken);
        List<TransactionPrelevementSepa> transactionsSepaRecurr = await FilterTransactionsAsync<TransactionPrelevementSepa, TransactionPrelevementSepaFiltre>(filtreTransactionsRecurr, cancellationToken);

        List<Guid> idsTransactionsSepaFirst = transactionsSepaFirst.Select(e => e.Id).ToList();
        List<Guid> idsTransactionsSepaRecurr = transactionsSepaRecurr.Select(e => e.Id).ToList();

        // Création d'un lot pour chaque groupe
        LotPrelevements lotFirst = new() { DateTransfert = DateTimeOffset.Now, Transactions = idsTransactionsSepaFirst };
        LotPrelevements lotRecurr = new() { DateTransfert = DateTimeOffset.Now, Transactions = idsTransactionsSepaRecurr };

        LotPrelevements dbLotFirst = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lotFirst, cancellationToken);
        LotPrelevements dbLotRecurr = await _lotsPrelevementsService.CreateLotPrelevementsAsync(lotRecurr, cancellationToken);

        // Génération d'un xml sepa pour chaque lot
        _xmlSepaGeneratorService.GenerateXml(dbLotFirst, cancellationToken);
        _xmlSepaGeneratorService.GenerateXml(dbLotRecurr, cancellationToken);
    }

    public async void XmlDeposes(Guid idLot, CancellationToken cancellationToken = default)
    {
        // TODO : pour chaque transaction mettre à jour le staut = transfere, mettre à jour dateTransfert
    }

    // TODO: une fonction qui recup un fichier xml de transactions prelevees et qui met à jour les datesDernierPrelevement dans les mandats
    // TODO : une fonction qui filtre les mandats seuls + fonction de maj des mandats

}