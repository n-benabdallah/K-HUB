using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsPrelevementCBQuery : IRequest<List<TransactionPrelevementCB>>
{
    public required TransactionPrelevementCBFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerTransactionsPrelevementCBQuery, List<TransactionPrelevementCB>>
    {
        private readonly ITransactionsService _transactionsServices;

        public Handler(ITransactionsService transactionsService)
        {
            _transactionsServices = transactionsService;
        }

        public async Task<List<TransactionPrelevementCB>> Handle(FiltrerTransactionsPrelevementCBQuery request, CancellationToken cancellationToken)
        {
            TransactionPrelevementCBFiltre dto = request.Filtre;

            List<TransactionPrelevementCB> liste = await _transactionsServices
                .FilterTransactionsAsync<TransactionPrelevementCB, TransactionPrelevementCBFiltre>(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
