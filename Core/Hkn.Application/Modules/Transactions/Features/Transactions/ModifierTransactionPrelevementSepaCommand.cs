using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionPrelevementSepaCommand : IRequest<TransactionPrelevementSepa>
{
    public required TransactionPrelevementSepa Transaction { get; set; }

    private class Handler : IRequestHandler<ModifierTransactionPrelevementSepaCommand, TransactionPrelevementSepa>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<TransactionPrelevementSepa> Handle(ModifierTransactionPrelevementSepaCommand request, CancellationToken cancellationToken)
        {
            TransactionPrelevementSepa dto = request.Transaction;

            TransactionPrelevementSepa transaction = await _transactionsServices
                .UpdateTransactionPrelevementSepaAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}
