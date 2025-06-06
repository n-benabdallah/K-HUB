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
/* test:
{
  "transaction": {
    "id": "92023F09-971A-47AE-9AFC-C2F9B6451582",
    "moduleId": "07E92891-56B6-4E4D-0171-08DD78E61FD6",
    "statut": "Attente",
    "type": "Debit",
    "mode": "Virement",
    "montant": 2222,
    "devise": "Euro",
    "libelle": "Pemier virement",
    "hokenRibId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "creationDate": "2025-04-11T13:26:12.376Z",
    "modificationDate": "2025-04-11T13:26:12.376Z",
    "estSupprime": false,
    "clientRibId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "dateTransfert": "2025-04-11T13:21:17.325Z",
    "dateVirement": "2025-04-11T13:21:17.325Z"
  }
}
*/