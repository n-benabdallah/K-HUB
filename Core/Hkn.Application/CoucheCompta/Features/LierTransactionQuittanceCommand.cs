using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class LierTransactionQuittanceCommand : IRequest<Quittance_Transaction?>
{
    public required Guid DossierId { get; set; }
    public required Guid TransactionId { get; set; }
    public Guid? QuittanceId { get; set; }

    private class Handler : IRequestHandler<LierTransactionQuittanceCommand, Quittance_Transaction?>
    {
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMapper mapper, IMediator mediator)
        {
            _context = context;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<Quittance_Transaction?> Handle(LierTransactionQuittanceCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction contextTransaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                Quittance_Transaction? result = null;

                // TODO : vérifier qu'il n'y a pas de doublon demandé (exemple : on a payé deux fois une quittance, une transaction sur deux dossiers différents etc)
                RecupererTransactionParIdQuery transactionCommand  = new() { Id = request.TransactionId };
                Transaction transaction = await _mediator.Send(transactionCommand);

                // Cas 1 : liaison simple au dossier
                if (request.QuittanceId == null) // on veut lier la transaction au dossier
                { 
                    result = await CreerQuittance_Transaction(request, request.TransactionId, transaction.Montant, true, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);
                    await contextTransaction.CommitAsync(cancellationToken);
                    return result;
                }

                // Cas 2 : liaison à une quittance
                RecupererQuittanceParIdQuery quittanceCommand = new() { Id = (Guid)request.QuittanceId };
                Quittance quittance = await _mediator.Send(quittanceCommand);

                if (quittance.ClientSommeTTC <= transaction.Montant) // la transaction permet de payer au moins une quittance
                {
                    List<Quittance_Transaction> transactionsDossierNonAffectees = await RecupererTransactionsNonAffecteesAsync(request.DossierId, null, cancellationToken); // TODO : vérifier que liensExistants.Count <= 1 après avoir filtré par TransactionId ? si plus que ça c'est pas normal
                    Quittance_Transaction? sommeNonAffectee = transactionsDossierNonAffectees.FirstOrDefault(e => e.TransactionId == request.TransactionId);

                    if (sommeNonAffectee != null) // Cette transaction a déjà partiellement été utilisée pour payer une autre quittance, sommeNonAffectee est le solde dont on dispose ici pour payer la quittance actuelle
                    {   
                        if (quittance.ClientSommeTTC <= sommeNonAffectee.Montant) // on peut payer la quittance avec sommeNonAffectee
                        {
                            if (quittance.ClientSommeTTC < sommeNonAffectee.Montant) // le surplus retourne dans le solde du dossier
                            {
                                _ = await CreerQuittance_Transaction(request, request.TransactionId, sommeNonAffectee.Montant - quittance.ClientSommeTTC, true, cancellationToken);
                            }

                            result = await ModifierQuittance_Transaction(request, sommeNonAffectee, quittance.ClientSommeTTC, cancellationToken);
                        }
                        else // sommeNonAffectee ne suffit pas à payer la quittance, il faut compléter avec le solde du Dossier
                        {
                            List<Quittance_Transaction> transactionsDisponibles = await RecupererTransactionsNonAffecteesAsync(request.DossierId, request.TransactionId, cancellationToken);

                            result = await PayerQuittanceAvecPlusieursTransactionsAsync(request, transactionsDisponibles, sommeNonAffectee, transaction, quittance, cancellationToken);
                        }
                    }
                    else // La transaction n'a encore servi à payer aucune quittance
                    {                   
                        if (quittance.ClientSommeTTC < transaction.Montant) // le surplus retourne dans le solde du dossier
                        {
                            _ = await CreerQuittance_Transaction(request, request.TransactionId, transaction.Montant - quittance.ClientSommeTTC, true, cancellationToken);
                        }

                        result = await CreerQuittance_Transaction(request, request.TransactionId, quittance.ClientSommeTTC, false, cancellationToken);
                    }
                }
                else // La transaction ne suffit pas à payer la quittance, il faut compléter avec le solde du Dossier
                {
                    List<Quittance_Transaction> liensExistants = await RecupererTransactionsNonAffecteesAsync(request.DossierId, null, cancellationToken);

                    result = await PayerQuittanceAvecPlusieursTransactionsAsync(request, liensExistants, null, transaction, quittance, cancellationToken);
                }

                _ = await _context.SaveChangesAsync(cancellationToken);

                await contextTransaction.CommitAsync(cancellationToken);

                return result;                
            }
            catch (Exception ex)
            {
                await contextTransaction.RollbackAsync(cancellationToken);
                throw new Exception(ex.Message);
            }
        }

        private async Task<Quittance_Transaction> CreerQuittance_Transaction(
            LierTransactionQuittanceCommand request,
            Guid transactionId,
            float montant,
            bool soldeDossier,
            CancellationToken cancellationToken)
        {
            CreerQuittance_TransactionCommand creationCommand = new()
            {
                DossierId = request.DossierId,
                TransactionId = transactionId, // transaction.ModuleId
                Montant = montant,
                QuittanceId = soldeDossier? null : request.QuittanceId,
                AffectationDate = soldeDossier ? null : DateTimeOffset.Now
            };
            return await _mediator.Send(creationCommand, cancellationToken);
        }

        private async Task<Quittance_Transaction> ModifierQuittance_Transaction(
            LierTransactionQuittanceCommand request,
            Quittance_Transaction qt,
            float montant,
            CancellationToken cancellationToken)
        {
            qt.QuittanceId = request.QuittanceId;
            qt.AffectationDate = DateTimeOffset.Now;
            qt.Montant = montant;
            ModifierQuittance_TransactionCommand modificationCommand = new() { Quittance_Transaction = qt };
            return await _mediator.Send(modificationCommand, cancellationToken);
        }
        
        private (float solde, int index) CalculerSoldeDisponible(float montantInitial, float montantCible, List<Quittance_Transaction> sources)
        {
            float total = montantInitial;
            int i = 0;
            while (total < montantCible && i < sources.Count)
                total += sources[i++].Montant;
            return (total, i);
        }

        private async Task<List<Quittance_Transaction>> RecupererTransactionsNonAffecteesAsync(
            Guid dossierId,
            Guid? excludeTransactionId,
            CancellationToken cancellationToken)
        {
            Quittance_TransactionFiltre filtre = new Quittance_TransactionFiltre() { DossierId = dossierId };
            FiltrerQuittances_TransactionsQuery query = new FiltrerQuittances_TransactionsQuery { Filtre = filtre };
            List<Quittance_Transaction> transactions = await _mediator.Send(query, cancellationToken);
            return transactions.FindAll(e => e.QuittanceId == null && e.TransactionId != excludeTransactionId);
        }

        private async Task<Quittance_Transaction?> PayerQuittanceAvecPlusieursTransactionsAsync(
             LierTransactionQuittanceCommand request,
             List<Quittance_Transaction> transactionsDisponibles,
             Quittance_Transaction? transactionPartielle,
             Transaction transactionComplete,
             Quittance quittance,
             CancellationToken cancellationToken)
        {
            Quittance_Transaction? result = null;

            float montantConcerne = transactionPartielle?.Montant ?? transactionComplete.Montant;
            (float soldeDossier, int i) = CalculerSoldeDisponible(montantConcerne, quittance.ClientSommeTTC, transactionsDisponibles);

            if (soldeDossier >= quittance.ClientSommeTTC) // sommeNonAffectee + les transactions disponibles dans le dossier suffisent ensemble à payer la quittance
            {
                if (transactionPartielle != null) // on ne dispose que d'une partie de la transaction initiale
                    result = await ModifierQuittance_Transaction(request, transactionPartielle, transactionPartielle.Montant, cancellationToken);
                else
                    result = await CreerQuittance_Transaction(request, request.TransactionId, transactionComplete.Montant, false, cancellationToken);

                for (int j = 0; j < i - 1; j++)
                    _ = await ModifierQuittance_Transaction(request, transactionsDisponibles[j], transactionsDisponibles[j].Montant, cancellationToken);

                if (soldeDossier == quittance.ClientSommeTTC)
                {
                    _ = await ModifierQuittance_Transaction(request, transactionsDisponibles[i - 1], transactionsDisponibles[i - 1].Montant, cancellationToken);
                }
                else
                {
                    _ = await ModifierQuittance_Transaction(request, transactionsDisponibles[i - 1], transactionsDisponibles[i - 1].Montant - (soldeDossier - quittance.ClientSommeTTC), cancellationToken);

                    _ = await CreerQuittance_Transaction(request, transactionsDisponibles[i - 1].TransactionId, soldeDossier - quittance.ClientSommeTTC, true, cancellationToken);
                }
            }
            else
            {
                result = await CreerQuittance_Transaction(request, transactionComplete.ModuleId, transactionComplete.Montant, true, cancellationToken);
            }

            return result;
        }
    }
}