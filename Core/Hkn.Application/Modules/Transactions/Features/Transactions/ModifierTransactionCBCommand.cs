using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionCBCommand : IRequest<TransactionCB>
{
    public required TransactionCB Transaction { get; set; }

    private class Handler : IRequestHandler<ModifierTransactionCBCommand, TransactionCB>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<TransactionCB> Handle(ModifierTransactionCBCommand request, CancellationToken cancellationToken)
        {
            TransactionCB transaction = await _transactionsServices
                .UpdateTransactionCBAsync(
                    request.Transaction,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}