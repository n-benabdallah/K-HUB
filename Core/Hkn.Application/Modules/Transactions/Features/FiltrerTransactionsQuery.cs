using Hkn.Application.Modules.Transactions.Features;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features;

public class FiltrerTransactionsQuery : IRequest<List<Transaction>>
{
    public required TransactionFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerTransactionsQuery, List<Transaction>>
    {
        private readonly ITransactionsService _transactionsServices;

        public Handler(ITransactionsService transactionsService)
        {
            _transactionsServices = transactionsService;
        }

        public async Task<List<Transaction>> Handle(FiltrerTransactionsQuery request, CancellationToken cancellationToken)
        {
            TransactionFiltre dto = request.Filtre;

            List<Transaction> liste = await _transactionsServices
                .FilterTransactionsAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
