using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Rib;

public class SupprimerTransactionRibCommand : IRequest<TransactionRib>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerTransactionRibCommand, TransactionRib>
    {
        private readonly ITransactionsRibService _transactionsRibServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsRibService transactionsRibService, IHokenDbContext context)
        {
            _transactionsRibServices = transactionsRibService;
            _context = context;
        }

        public async Task<TransactionRib> Handle(SupprimerTransactionRibCommand request, CancellationToken cancellationToken)
        {
            TransactionRib rib = await _transactionsRibServices
                .SoftDeleteTransactionRibAsync(
                    request.Id,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return rib;
        }
    }
}