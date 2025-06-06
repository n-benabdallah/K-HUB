using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsVirementQuery : IRequest<List<TransactionVirement>>
{
    public required TransactionVirementFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerTransactionsVirementQuery, List<TransactionVirement>>
    {
        private readonly ITransactionsService _transactionsServices;

        public Handler(ITransactionsService transactionsService)
        {
            _transactionsServices = transactionsService;
        }

        public async Task<List<TransactionVirement>> Handle(FiltrerTransactionsVirementQuery request, CancellationToken cancellationToken)
        {
            TransactionVirementFiltre dto = request.Filtre;

            List<TransactionVirement> liste = await _transactionsServices
                .FilterTransactionsAsync<TransactionVirement, TransactionVirementFiltre>(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
