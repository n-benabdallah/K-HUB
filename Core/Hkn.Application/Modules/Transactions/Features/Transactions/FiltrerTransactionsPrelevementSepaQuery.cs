using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsPrelevementSepaQuery : IRequest<List<TransactionPrelevementSepa>>
{
    public required TransactionPrelevementSepaFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerTransactionsPrelevementSepaQuery, List<TransactionPrelevementSepa>>
    {
        private readonly ITransactionsService _transactionsServices;

        public Handler(ITransactionsService transactionsService)
        {
            _transactionsServices = transactionsService;
        }

        public async Task<List<TransactionPrelevementSepa>> Handle(FiltrerTransactionsPrelevementSepaQuery request, CancellationToken cancellationToken)
        {
            TransactionPrelevementSepaFiltre dto = request.Filtre;

            List<TransactionPrelevementSepa> liste = await _transactionsServices
                .FilterTransactionsAsync<TransactionPrelevementSepa, TransactionPrelevementSepaFiltre>(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
