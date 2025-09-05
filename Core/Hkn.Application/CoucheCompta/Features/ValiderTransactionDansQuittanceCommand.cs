using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class ValiderTransactionDansQuittanceCommand : IRequest<Transaction>
{
    public required Guid TransactionId { get; set; }

    private class Handler : IRequestHandler<ValiderTransactionDansQuittanceCommand, Transaction>
    {
        private readonly IComptaService _comptaServices;
        private readonly IMediator _mediator;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, , IMediator mediator, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _mediator = mediator;
            _context = context;
        }

        public async Task<Transaction> Handle(ValiderTransactionDansQuittanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                ValiderTransactionCommand transactionCommand = new() { Id = request.TransactionId };
                Transaction transaction = await _mediator.Send(transactionCommand, cancellationToken);

                Quittance_TransactionFiltre qtFiltre = new() { TransactionId = request.TransactionId };
                FiltrerQuittances_TransactionsQuery filterCommand = new() { Filtre = qtFiltre };
                List<Quittance_Transaction> qtListeByTransId = await _mediator.Send(filterCommand, cancellationToken);
                qtListeByTransId = qtListeByTransId.Where(e => e.QuittanceId != null).ToList();

                foreach (Quittance_Transaction qtByTransId in qtListeByTransId)
                {
                    qtFiltre = new() { QuittanceId = qtByTransId.QuittanceId };
                    filterCommand = new() { Filtre = qtFiltre };
                    List<Quittance_Transaction> qtListeByQuittId = await _mediator.Send(filterCommand, cancellationToken);

                    float sommeTransactions = 0;
                    foreach (Quittance_Transaction qtByQuittId in qtListeByQuittId)
                    {
                        RecupererTransactionParIdQuery transCommand = new() { Id = qtByQuittId.TransactionId };
                        Transaction trans = await _mediator.Send(transCommand, cancellationToken);

                        if (!trans.EstSupprime && trans.Statut == TransactionStatut.Effectue)
                        {
                            sommeTransactions += qtByQuittId.Montant;
                        }
                    }
                    RecupererQuittanceParIdQuery quittCommand = new() { Id = (Guid)qtByTransId.QuittanceId! };
                    Quittance quitt = await _mediator.Send(quittCommand, cancellationToken);
                    if (sommeTransactions == quitt.ClientSommeTTC)
                    {
                        ValiderQuittanceCommand quittanceCommand = new() { QuittanceId = quitt.Id };
                        Quittance quittance = await _mediator.Send(quittanceCommand, cancellationToken);
                    }
                }

                _ = await _context.SaveChangesAsync(cancellationToken);

                return transaction;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}