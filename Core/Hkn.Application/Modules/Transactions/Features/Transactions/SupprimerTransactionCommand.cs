using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class SupprimerTransactionCommand : IRequest<Transaction>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerTransactionCommand, Transaction>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(ITransactionsService transactionsService, IComptaService comptaService, IHokenDbContext context, IMediator mediator)
        {
            _transactionsServices = transactionsService;
            _comptaServices = comptaService;
            _context = context;
            _mediator = mediator;
        }

        public async Task<Transaction> Handle(SupprimerTransactionCommand request, CancellationToken cancellationToken)
        {
            Transaction dto = await _transactionsServices.GetTransactionByIdAsync(request.Id, cancellationToken);

            if (dto.Statut is TransactionStatut.Transfere or TransactionStatut.Effectue)
            {
                throw new Exception("On ne peut pas supprimer une transaction qui a été transférée ou validée.");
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
                _ = await _mediator.Send(supprimerCommand, cancellationToken);
            }

            Transaction transaction = await _transactionsServices
                .SoftDeleteTransactionAsync(
                    dto.ModuleId,
                    cancellationToken);

            if (transaction.Mode == TransactionMode.CB)
                _ = await _transactionsServices.CancelTransactionCBAsync(request.Id, cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}