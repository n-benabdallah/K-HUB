using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features;

public class MettreAJourTransactionCommand : IRequest<TransactionCB>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<MettreAJourTransactionCommand, TransactionCB>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<TransactionCB> Handle(MettreAJourTransactionCommand request, CancellationToken cancellationToken)
        {
            TransactionCB transaction = await _transactionsServices
                .UpdateTransactionStatusAsync(
                    request.Id,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}
