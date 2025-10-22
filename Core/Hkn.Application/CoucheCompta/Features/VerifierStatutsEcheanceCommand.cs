using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class VerifierStatutsEcheanceCommand : IRequest<Echeance>
{
    public required Guid EcheanceId { get; set; }

    private class Handler : IRequestHandler<VerifierStatutsEcheanceCommand, Echeance>
    {
        private readonly IMediator _mediator;

        public Handler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<Echeance> Handle(VerifierStatutsEcheanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                VerifierPuisMAJTransactionsCBCommand verificationTransactionscommand = new() { };
                _ = await _mediator.Send(verificationTransactionscommand, cancellationToken);


                RecupererEcheanceParIdQuery recupererEcheanceParIdQuery = new() { Id = request.EcheanceId };
                Echeance echeance = await _mediator.Send(recupererEcheanceParIdQuery, cancellationToken);

                QuittanceFiltre quittanceFiltre = new() { EcheanceId = request.EcheanceId, InclureSupprime = false };
                FiltrerQuittancesQuery filtrerQuittancesQuery = new() { Filtre = quittanceFiltre };
                List<Quittance> quittances = await _mediator.Send(filtrerQuittancesQuery, cancellationToken);
                quittances = quittances.Where(e => e.Statut != QuittanceStatut.Annule).ToList();

                bool payeEcheance = true;
                foreach (Quittance quittance in quittances)
                {
                    bool payeQuittance = true;

                    Quittance_TransactionFiltre qtFiltre = new() { QuittanceId = quittance.Id };
                    FiltrerQuittances_TransactionsQuery filtrerQTQuery = new() { Filtre = qtFiltre };
                    List<Quittance_Transaction> qtList = await _mediator.Send(filtrerQTQuery, cancellationToken);
                    List<List<Quittance_Transaction>> qtListByQuittId = qtList.GroupBy(e => e.QuittanceId).Select(g => g.ToList()).ToList();

                    if (!qtList.Any()) // Il n'y a encore eu aucun paiement pour cette quittance
                        (quittance.Statut, echeance.Statut, payeQuittance, payeEcheance) = PasserQuittanceImpaye(quittance, echeance);
                    
                    foreach (Quittance_Transaction quittance_transaction in qtList)
                    {
                        RecupererTransactionParIdQuery recupererTransactionParIdQuery = new() { Id = quittance_transaction.TransactionId };
                        Transaction transaction = await _mediator.Send(recupererTransactionParIdQuery, cancellationToken);

                        if (transaction.EstSupprime || transaction.Statut is TransactionStatut.Annule or TransactionStatut.Expire)
                        // transaction annulée ou supprimée; il faut vider la quittance dans qt
                            (quittance.Statut, echeance.Statut, payeQuittance, payeEcheance) = PasserQuittanceImpaye(quittance, echeance);
                        else if (transaction.Statut is TransactionStatut.Attente or TransactionStatut.Transfere)
                            (quittance.Statut, echeance.Statut, payeQuittance, payeEcheance) = PasserQuittanceImpaye(quittance, echeance);
                    }

                    if (payeQuittance)
                        quittance.Statut = QuittanceStatut.Paye;

                    ModifierQuittanceCommand modifierQuittanceCommand = new() { Quittance = quittance };
                    _ = await _mediator.Send(modifierQuittanceCommand, cancellationToken);
                }

                if (payeEcheance)
                    echeance.Statut = EcheanceStatut.Paye;

                ModifierEcheanceCommand modifierEcheanceCommand = new() { Echeance = echeance };
                _ = await _mediator.Send(modifierEcheanceCommand, cancellationToken);

                return echeance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private (QuittanceStatut, EcheanceStatut, bool, bool) PasserQuittanceImpaye(Quittance quittance, Echeance echeance)
        {
            if (quittance.Statut is QuittanceStatut.Paye)
            {
                quittance.Statut = QuittanceStatut.Impaye;

                if (echeance.Statut is not EcheanceStatut.Bloque)
                    echeance.Statut = EcheanceStatut.Impaye;
            }

            if (echeance.Statut is EcheanceStatut.Paye)
                echeance.Statut = EcheanceStatut.Impaye;

            return (quittance.Statut, echeance.Statut, false, false);
        }
    }
}