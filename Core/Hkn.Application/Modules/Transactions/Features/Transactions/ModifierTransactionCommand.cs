using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionCommand : IRequest<Transaction>
{
    public required Transaction Transaction { get; set; }

    private class Handler : IRequestHandler<ModifierTransactionCommand, Transaction>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<Transaction> Handle(ModifierTransactionCommand request, CancellationToken cancellationToken)
        {
            Transaction transaction = await _transactionsServices
                .UpdateTransactionAsync(
                    request.Transaction,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}
