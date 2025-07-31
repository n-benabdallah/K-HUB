using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Rib;

public class ModifierTransactionRibCommand : IRequest<TransactionRib>
{
    public required TransactionRib TransactionRib { get; set; }

    private class Handler : IRequestHandler<ModifierTransactionRibCommand, TransactionRib>
    {
        private readonly ITransactionsRibService _transactionsRibServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsRibService transactionsRibService, IHokenDbContext context)
        {
            _transactionsRibServices = transactionsRibService;
            _context = context;
        }

        public async Task<TransactionRib> Handle(ModifierTransactionRibCommand request, CancellationToken cancellationToken)
        {
            TransactionRib transactionRib = await _transactionsRibServices
                .UpdateTransactionRibAsync(
                    request.TransactionRib,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transactionRib;
        }
    }
}
