using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Rib;

public class FiltrerTransactionsRibQuery : IRequest<List<TransactionRib>>
{
    public required TransactionRibFiltre Filtre { get; set; }

    private class Handler : IRequestHandler<FiltrerTransactionsRibQuery, List<TransactionRib>>
    {
        public readonly ITransactionsRibService _transactionsRibServices;

        public Handler(ITransactionsRibService transactionsRibService, IHokenDbContext context)
        {
            _transactionsRibServices = transactionsRibService;
        }

        public async Task<List<TransactionRib>> Handle(FiltrerTransactionsRibQuery request, CancellationToken cancellationToken)
        {
            TransactionRibFiltre dto = request.Filtre;

            List<TransactionRib> liste = await _transactionsRibServices
                .FilterTransactionsRibsAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}