using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class AnnulerQuittanceCommand : IRequest<Quittance>
{
    public required Guid QuittanceId { get; set; }

    private class Handler : IRequestHandler<AnnulerQuittanceCommand, Quittance>
    {
        private readonly IComptaService _comptaServices;
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IComptaService comptaService, ITransactionsService transactionsService, IHokenDbContext context, IMediator mediator)
        {
            _comptaServices = comptaService;
            _transactionsServices = transactionsService;
            _context = context;
            _mediator = mediator;
        }

        public async Task<Quittance> Handle(AnnulerQuittanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance_TransactionFiltre filtre = new() { QuittanceId = request.QuittanceId };
                List<Quittance_Transaction> listQuittances_Transactions = await _comptaServices
                    .FilterQuittances_TransactionsAsync(
                        filtre,
                        cancellationToken);

                List<Transaction> transactions = [];

                foreach(Quittance_Transaction quittance_transaction in listQuittances_Transactions)
                {
                    Transaction trans = await _transactionsServices
                        .GetTransactionByIdAsync(
                            quittance_transaction.TransactionId,
                            cancellationToken);

                    if (trans.Statut is TransactionStatut.Effectue or TransactionStatut.Transfere)
                    {
                        throw new Exception("Vous ne pouvez pas annuler une quittance dont une des transactions associées a été effectuée ou transférée.");
                    }

                    transactions.Add(trans);
                }
                
                foreach(Transaction trans in transactions)
                {
                    if (trans.Statut == TransactionStatut.Attente)
                    {
                        AnnulerTransactionCommand annulerTransactionCommand = new() { Id = trans.ModuleId };
                        _ = await _mediator.Send(annulerTransactionCommand, cancellationToken);
                    }
                }

                Quittance quittanceDto = await _comptaServices
                    .GetQuittanceByIdAsync(
                        request.QuittanceId,
                        cancellationToken);

                quittanceDto.Statut = QuittanceStatut.Annule;

                Quittance quittance = await _comptaServices
                    .UpdateQuittanceAsync(
                        quittanceDto,
                        cancellationToken);

                _ = await _context.SaveChangesAsync();

                return quittance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}