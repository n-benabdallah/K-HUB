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
/*
 {
  "transaction": {
    "id": "BB102A55-CC36-47CD-8A93-9F15819C7343",
    "moduleId": "1F7C03C0-E223-4EBF-891B-08DD76B08690",
    "statut": "Attente",
    "type": "Debit",
    "mode": "CB",
    "montant": 4444,
    "devise": "Euro",
    "libelle": "Paiment par CB 4 modifié",
    "hokenRibId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "creationDate": "2025-04-08T13:56:42.142Z",
    "modificationDate": "2025-08-11T13:56:42.142Z",
    "estSupprime": false,
    "creationUserId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "modificationUserId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "dateExpirationLien": "2025-04-18T13:56:42.142Z"
  }
}
*/