using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features;

public class AnnulerTransactionCommand : IRequest<Transaction>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<AnnulerTransactionCommand, Transaction>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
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
                // TODO : cancel subscription
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}
