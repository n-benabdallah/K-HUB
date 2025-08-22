using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionVirementCommand : IRequest<TransactionVirement>
{
    public required TransactionVirement Transaction { get; set; }

    private class Handler : IRequestHandler<ModifierTransactionVirementCommand, TransactionVirement>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<TransactionVirement> Handle(ModifierTransactionVirementCommand request, CancellationToken cancellationToken)
        {
            TransactionVirement dto = request.Transaction;

            TransactionVirement transaction = await _transactionsServices
                .UpdateTransactionVirementAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}