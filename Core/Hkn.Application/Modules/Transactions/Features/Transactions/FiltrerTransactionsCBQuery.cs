using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsCBQuery : IRequest<List<TransactionCB>>
{
    public required TransactionCBFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerTransactionsCBQuery, List<TransactionCB>>
    {
        private readonly ITransactionsService _transactionsServices;

        public Handler(ITransactionsService transactionsService)
        {
            _transactionsServices = transactionsService;
        }

        public async Task<List<TransactionCB>> Handle(FiltrerTransactionsCBQuery request, CancellationToken cancellationToken)
        {
            TransactionCBFiltre dto = request.Filtre;

            List<TransactionCB> liste = await _transactionsServices
                .FilterTransactionsAsync<TransactionCB, TransactionCBFiltre>(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
