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
        private readonly ISystempayService _systempayServices;

        public Handler(ITransactionsService transactionsService, ISystempayService systempayServices)
        {
            _transactionsServices = transactionsService;
            _systempayServices = systempayServices;

        }

        public async Task<List<Transaction>> Handle(FiltrerTransactionsQuery request, CancellationToken cancellationToken)
        {
            TransactionFiltre dto = request.Filtre;

            List<Transaction> liste = await _transactionsServices
                .FilterTransactionsAsync(
                    dto,
                    cancellationToken);

            //Transaction transaction = await _systempayServices.GetOrder("myOrderId-163116");

            //liste = [transaction];

            return liste;
        }
    }
}
