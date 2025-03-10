using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features;

public class ValiderTransactionCommand : IRequest<Transaction>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<ValiderTransactionCommand, Transaction>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<Transaction> Handle(ValiderTransactionCommand request, CancellationToken cancellationToken)
        {
            Transaction dto = await _transactionsServices.GetTransactionByIdAsync(request.Id, cancellationToken);

            if (dto.Statut == Enums.TransactionStatut.Effectue)
            {
                throw new ArgumentException("La transaction a déjà été validée");
            }

            dto.Statut = Enums.TransactionStatut.Effectue;

            Transaction transaction = await _transactionsServices
                .UpdateTransactionAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}
