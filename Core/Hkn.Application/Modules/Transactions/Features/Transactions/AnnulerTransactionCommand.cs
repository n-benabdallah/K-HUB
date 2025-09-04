using Hkn.Application.Common.Interfaces;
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

        public Handler(ITransactionsService transactionsService, IAbonnementsService abonnementsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _abonnementsServices = abonnementsService;
            _context = context;
        }

        public async Task<Transaction> Handle(AnnulerTransactionCommand request, CancellationToken cancellationToken)
        {
            Transaction dto = await _transactionsServices.GetTransactionByIdAsync(request.Id, cancellationToken);

            dto.Statut = Enums.TransactionStatut.Annule;

            Transaction transaction = await _transactionsServices
                .UpdateTransactionAsync(
                    dto,
                    cancellationToken);

            if (transaction.Mode == Enums.TransactionMode.CB)
            {
                _ = await _transactionsServices.CancelTransactionCBAsync(request.Id, cancellationToken);
            }

            if (transaction.Mode == Enums.TransactionMode.PrelevementCB)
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

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}