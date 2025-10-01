using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class AnnulerTransactionCommand : IRequest<Transaction>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<AnnulerTransactionCommand, Transaction>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IAbonnementsService _abonnementsServices;
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(ITransactionsService transactionsService, IAbonnementsService abonnementsService, IHokenDbContext context, IMediator mediator)
        {
            _transactionsServices = transactionsService;
            _abonnementsServices = abonnementsService;
            _context = context;
            _mediator = mediator;
        }

        public async Task<Transaction> Handle(AnnulerTransactionCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction contextTransaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                Transaction dto = await _transactionsServices.GetTransactionByIdAsync(request.Id, cancellationToken);

                dto.Statut = Enums.TransactionStatut.Annule;

                Transaction trans = await _transactionsServices
                    .UpdateTransactionAsync(
                        dto,
                        cancellationToken);

                if (trans.Mode == Enums.TransactionMode.CB)
                {
                    _ = await _transactionsServices.CancelTransactionCBAsync(request.Id, cancellationToken);
                }

                if (trans.Mode == Enums.TransactionMode.PrelevementCB)
                {
                    // TODO : A discuter la méthode. Annuler abonnement ? garder annulation abonnement dans une feature à part ? 
                    // comment gérer si premier paiement (Paiement order) ou si paiement recurrent (abonnement)?

                    // Je pense qu'il faut : vérifier si premier paiement. Si oui service annulation à part, sinon service annulation abonnement
                    TransactionPrelevementCB dtoPrelevementCB = await _transactionsServices.GetTransactionPrelevementCBByIdAsync(request.Id, cancellationToken);
                    if (dtoPrelevementCB.AbonnementId == null)
                    {
                        // Premier paiement
                        _ = await _transactionsServices.CancelTransactionPrelevementCBAsync(request.Id, cancellationToken);
                    }
                    else
                    {
                        // Paiement récurrent (abonnement)
                        //_ = await _abonnementsServices.CancelAbonnementAsync((Guid)dtoPrelevementCB.AbonnementId, cancellationToken);
                    }
                }

                Quittance_TransactionFiltre qtFiltre = new() { TransactionId = request.Id };
                FiltrerQuittances_TransactionsQuery filterCommand = new() { Filtre = qtFiltre };
                List<Quittance_Transaction> qtListeByTransId = await _mediator.Send(filterCommand, cancellationToken);

                foreach (Quittance_Transaction qtByTransId in qtListeByTransId)
                {
                    if (qtByTransId.QuittanceId != null)
                    {
                        qtFiltre = new() { QuittanceId = qtByTransId.QuittanceId };
                        filterCommand = new() { Filtre = qtFiltre };
                        List<Quittance_Transaction> qtListeByQuittId = await _mediator.Send(filterCommand, cancellationToken);

                        foreach (Quittance_Transaction qtByQuittId in qtListeByQuittId)
                        {
                            qtByQuittId.QuittanceId = null;
                            qtByQuittId.AffectationDate = null;
                            ModifierQuittance_TransactionCommand modifierQTCommand = new() { Quittance_Transaction = qtByQuittId };
                            _ = await _mediator.Send(modifierQTCommand, cancellationToken);
                        }
                    }

                    SupprimerQuittance_TransactionCommand supprimerCommand = new() { Id = qtByTransId.Id };
                    Quittance_Transaction qt = await _mediator.Send(supprimerCommand, cancellationToken);
                }

                _ = await _context.SaveChangesAsync(cancellationToken);

                await contextTransaction.CommitAsync(cancellationToken);

                return trans;
            }
            catch (Exception ex)
            {
                await contextTransaction.RollbackAsync(cancellationToken);
                throw new Exception(ex.Message);
            }
        }
    }
}