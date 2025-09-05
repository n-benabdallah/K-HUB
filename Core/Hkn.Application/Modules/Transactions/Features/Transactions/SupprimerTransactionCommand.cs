using Hkn.Application.Common.Interfaces;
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

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<Transaction> Handle(SupprimerTransactionCommand request, CancellationToken cancellationToken)
        {
            Transaction dto = await _transactionsServices.GetTransactionByIdAsync(request.Id, cancellationToken);

            if (dto.Statut is TransactionStatut.Transfere or TransactionStatut.Effectue)
            {
                throw new Exception("On ne peut pas supprimer une transaction qui a été transférée ou validée.");
            }

            Transaction transaction = await _transactionsServices
                .SoftDeleteTransactionAsync(
                    dto.ModuleId,
                    cancellationToken);

            Quittance_TransactionFiltre filtre = new() { TransactionId = request.Id };
            List<Quittance_Transaction> listeQT = await _comptaServices
                .FilterQuittances_TransactionsAsync(
                    filtre,
                    cancellationToken);

            foreach(Quittance_Transaction quittance_transaction in listeQT)
            {
                _ = await _comptaServices.DeleteQuittance_TransactionAsync(
                    quittance_transaction.Id,
                    cancellationToken);
            }

            _ = await _transactionsServices.CancelTransactionCBAsync(request.Id, cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}